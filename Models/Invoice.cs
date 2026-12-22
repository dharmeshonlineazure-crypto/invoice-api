namespace InvoiceApi.Models;

public class Invoice
{
    public int InvoiceID { get; set; }
    public string? CustomerName { get; set; }
    public ICollection<InvoiceItem> Items { get; set; } = new List<InvoiceItem>();
}
