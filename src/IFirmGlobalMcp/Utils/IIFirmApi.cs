using Refit;

namespace IFirmGlobalMcp.Utils;

public interface IIFirmApi
{
    [Post("/data/fe/api/contact/search")]
    public Task<string> ContactsSearchAsync(
        [Header("x-csrf-token")] string xCsrfToken, 
        [Header("cookie")] string cookie, 
        [Query("$select")] string? select,
        [Query("$filter")] string? filter,
        [Query("$page")] int? page,
        [Query("$userid")] int? userId,
        [Query("userIdentifier")] string? userIdentifier);
}