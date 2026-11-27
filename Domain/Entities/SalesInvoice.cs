namespace Api.Domain.Entities;

public class SalesInvoice
{
    public int Id { get; set; }
    public string InvoiceNo { get; set; } = string.Empty;
    public int? CustomerId { get; set; }
    public DateTime InvoiceDate { get; set; }
    public decimal TotalAmount { get; set; }
    public Customer? Customer { get; set; }
    public List<SalesInvoiceItem> Items { get; set; } = [];
}

public class SalesInvoiceItem
{
    public int Id { get; set; }
    public int SalesInvoiceId { get; set; }
    public int InspectionFormId { get; set; }
    public decimal Mtr { get; set; }
    public decimal Rate { get; set; }
    public decimal Amount { get; set; }
    public SalesInvoice? SalesInvoice { get; set; }
    public InspectionForm? InspectionForm { get; set; }
}
