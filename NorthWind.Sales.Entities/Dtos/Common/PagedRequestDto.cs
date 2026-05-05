namespace NorthWind.Sales.Entities.Dtos.Common;

public class PagedRequestDto
{
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public string? Search { get; set; }
    public string? Field { get; set; }
    public string? Value { get; set; }
}
