namespace API.Models;

public sealed record PagingRequest(
    int PageIndex = 1, 
    int PageSize = 10);
