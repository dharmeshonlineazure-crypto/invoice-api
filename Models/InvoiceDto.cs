namespace InvoiceApi.Models;

public class InvoiceDto
{
    public int InvoiceId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public List<InvoiceItemDto> Items { get; set; } = new();
    public decimal Total { get; set; }
}

public class InvoiceSummaryDto
{
    public int InvoiceId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public int ItemCount { get; set; }
    public decimal Total { get; set; }
}

public class InvoiceItemDto
{
    public int ItemId { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
}
