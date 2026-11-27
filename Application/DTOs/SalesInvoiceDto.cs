namespace Api.Application.DTOs;
public class SalesInvoiceCreateDto { public int? CustomerId { get; set; } public DateTime? InvoiceDate { get; set; } public List<SalesInvoiceItemCreateDto> Items { get; set; } = []; }
public class SalesInvoiceItemCreateDto { public int InspectionFormId { get; set; } public decimal Rate { get; set; } }
