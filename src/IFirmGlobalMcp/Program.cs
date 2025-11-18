using System.Configuration;
using System.Text;
using IFirmGlobalMcp;
using IFirmGlobalMcp.Configuration;
using IFirmGlobalMcp.Utils;
using Refit;

var builder = WebApplication.CreateBuilder(args);

builder.Logging.AddConsole(consoleLogOptions =>
{
    // Configure all logs to go to stderr
    consoleLogOptions.LogToStandardErrorThreshold = LogLevel.Trace;
});


builder.Services.AddSingleton<IFirmApiSettings>(provider => 
    builder.Configuration.GetSection(IFirmApiSettings.SectionName).Get<IFirmApiSettings>() ?? 
    throw new ConfigurationErrorsException($"{IFirmApiSettings.SectionName} is missing."));

builder.Services.AddSingleton<IIFirmApi>(opt =>
{
    var iFirmApiSettings = opt.GetRequiredService<IFirmApiSettings>();
    
    return RestService.For<IIFirmApi>(iFirmApiSettings.BaseUrl);
});

builder.Logging.AddApplicationInsights(
    configureTelemetryConfiguration: (config) =>
    {
        config.ConnectionString = builder.Configuration["ApplicationInsights:ConnectionString"];
    },
    configureApplicationInsightsLoggerOptions: (options) =>
    {
        options.IncludeScopes = true;
        options.TrackExceptionsAsExceptionTelemetry = true;
    });


builder.Services.AddMcpServer()
    .WithToolsFromAssembly(typeof(IFirmApiTools).Assembly) // auto-discover tools
    .WithHttpTransport(options =>
    {
        options.IdleTimeout = TimeSpan.FromHours(2); // optional
        options.MaxIdleSessionCount = 10000;
        options.PerSessionExecutionContext = true;
    })
    .AddCallToolFilter(next => async (context, ct) =>
    {
        try
        {
            return await next(context, ct);
        }
        catch (ArgumentNullException ex)
        {
            return McpResponseHelpers.CreateTextContentBlock(
                $"MCP Tool Invocation Failed:\n" +
                $"Reason: Invalid arguments.\n" +
                $"Details: The required parameter '{ex.ParamName ?? "<unknown>"}' was not provided.\n" +
                $"Action: Ensure all mandatory parameters are included in the request before retrying.");
        }
        catch (ArgumentOutOfRangeException ex)
        {
            return McpResponseHelpers.CreateTextContentBlock(
                $"MCP Tool Invocation Failed:\n" +
                $"Reason: Invalid value for parameter '{ex.ParamName ?? "<unknown>"}'\n." +
                $"Details: Expected a value within the allowed range{(ex.ActualValue is null ? "" : $", but received: {ex.ActualValue}")}.\n" +
                $"Action: Verify that the provided value meets the required constraints and retry the request.");
        }
        catch (ArgumentException ex)
        {
            return McpResponseHelpers.CreateTextContentBlock(
                $"MCP Tool Invocation Failed:\n" +
                $"Reason: Invalid argument detected.\n" +
                $"Details: {ex.Message}\n" +
                $"Action: Review the parameter values, correct any invalid arguments, and retry the request.");
        }
        catch (OperationCanceledException ex)
        {
            return McpResponseHelpers.CreateTextContentBlock(
                $"MCP Tool Invocation Cancelled:\n" +
                $"Reason: The operation was cancelled by the caller.\n" +
                $"Action: If the operation is still required, you may retry the request.");
        }
        catch (HttpRequestException ex)
        {
            var correlationId = Guid.NewGuid().ToString("n");
            return McpResponseHelpers.CreateTextContentBlock(
                $"MCP Tool Invocation Failed:\n" +
                $"Reason: Underlying iFirm API call returned an unsuccessful response.\n" +
                $"Details:\n" +
                $"- Correlation ID: {correlationId}\n" +
                $"- Exception Message: {ex.Message}\n" +
                $"Action: Verify the API endpoint, request parameters, and retry. If the issue persists, contact support with the correlation ID."
            );
        }
        catch (Exception ex)
        {
            var correlationId = Guid.NewGuid().ToString("n");
            return McpResponseHelpers.CreateTextContentBlock(
                $"MCP Tool Invocation Failed:\n" +
                $"Reason: An unexpected error occurred.\n" +
                $"Details:\n" +
                $"- Correlation ID: {correlationId}\n" +
                $"- Exception Type: {ex.GetType().Name}\n" +
                $"- Exception Message: {ex.Message}\n" +
                $"Action: Please retry the request or contact support with the correlation ID for further investigation.");
        }
    });

var app = builder.Build();

app.Use(async (context, next) =>
{
    if (context.Request.Path.StartsWithSegments("/mcp") && context.Request.Method == "POST")
    {
        var configuration = context.RequestServices.GetRequiredService<IConfiguration>();
        var logger = context.RequestServices.GetRequiredService<ILoggerFactory>().CreateLogger("McpLogger");
        
        var localMcpApiKey = configuration["McpApiKey"];
        var isMcpApiKeyProvided = context.Request.Headers.TryGetValue("x-mcp-api-key", out var extractedApiKey);

        if(!isMcpApiKeyProvided)
        {
            var correlationId = Guid.NewGuid().ToString("n");
            var errorMessage = $"MCP Tool Invocation Failed:\n" +
                               $"Correlation ID: {correlationId}\n" +
                               $"Reason: Unauthorized – Missing required header 'x-mcp-api-key'.\n" +
                               $"Action: Provide a valid MCP API key in the request header and retry.";
            var textContentBlock = McpResponseHelpers.CreateTextContentBlock(errorMessage);
            
            logger.LogInformation(errorMessage);
            
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            await context.Response.WriteAsync(System.Text.Json.JsonSerializer.Serialize(textContentBlock));
            return;
        }
        
        if(extractedApiKey != localMcpApiKey)
        {
            var correlationId = Guid.NewGuid().ToString("n");
            var errorMessage = $"MCP Tool Invocation Failed:\n" +
                               $"Correlation ID: {correlationId}\n" +
                               $"Reason: Unauthorized – Wrong required header 'x-mcp-api-key'.\n" +
                               $"Action: Provide a valid MCP API key in the request header and retry.";
            
            var textContentBlock = McpResponseHelpers.CreateTextContentBlock(errorMessage);
            
            logger.LogInformation(errorMessage);
            
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            await context.Response.WriteAsync(System.Text.Json.JsonSerializer.Serialize(textContentBlock));
            return;
        }
        
        context.Request.EnableBuffering(); // allows reading the body multiple times
        using var reader = new StreamReader(context.Request.Body, encoding: Encoding.UTF8, leaveOpen: true);
        var body = await reader.ReadToEndAsync();
        context.Request.Body.Position = 0; // reset stream position for next middleware
        
        logger.LogInformation("MCP Payload: {Payload}", body);
    }

    await next();
});

app.MapMcp("/mcp"); // 10MB // exposes POST, GET, DELETE at /mcp

app.Run();