using Api.Application.DTOs;
using Api.Domain.Entities;
using Api.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Api.API.EndPoints.Inventory;
public static class SalesInvoiceEndpoints
{
    public static void MapSalesInvoiceEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/sales-invoice").RequireAuthorization();
        group.MapGet("/available-rolls", async (AppDbContext db) =>
            Results.Ok(await db.InspectionForms.AsNoTracking().Where(x => x.LaminationFormId.HasValue && !db.SalesInvoiceItems.Any(i => i.InspectionFormId == x.Id)).Select(x => new { x.Id, x.RollNo, x.Mtr, x.RollType, Grade = x.Grade == null ? "" : x.Grade.Name, Product = x.FinalProduct == null ? "" : x.FinalProduct.Final_Product }).OrderBy(x => x.Product).ThenBy(x => x.RollNo).ToListAsync()));
        group.MapPost("/", async (SalesInvoiceCreateDto dto, AppDbContext db) =>
        {
            if (dto.Items.Count == 0) return Results.BadRequest("Add at least one inspected roll.");
            var ids = dto.Items.Select(x => x.InspectionFormId).Distinct().ToList();
            var rolls = await db.InspectionForms.Where(x => ids.Contains(x.Id) && !db.SalesInvoiceItems.Any(i => i.InspectionFormId == x.Id)).ToListAsync();
            if (rolls.Count != ids.Count) return Results.BadRequest("One or more rolls are already invoiced or unavailable.");
            var invoice = new SalesInvoice { InvoiceNo = $"INV-{DateTime.Now:ddMMyyyy}-{(await db.SalesInvoices.CountAsync() + 1):D5}", CustomerId = dto.CustomerId, InvoiceDate = dto.InvoiceDate ?? DateTime.UtcNow };
            invoice.Items = rolls.Select(r => { var rate = dto.Items.First(x => x.InspectionFormId == r.Id).Rate; return new SalesInvoiceItem { InspectionFormId = r.Id, Mtr = r.Mtr, Rate = rate, Amount = r.Mtr * rate }; }).ToList();
            invoice.TotalAmount = invoice.Items.Sum(x => x.Amount); db.SalesInvoices.Add(invoice); await db.SaveChangesAsync();
            return Results.Created($"/api/sales-invoice/{invoice.Id}", new { invoice.Id, invoice.InvoiceNo, invoice.TotalAmount });
        });
        group.MapGet("/", async (AppDbContext db) =>
        {
            var invoices = await db.SalesInvoices.AsNoTracking().Include(x => x.Customer).Include(x => x.Items).ThenInclude(x => x.InspectionForm).ThenInclude(x => x.FinalProduct).Include(x => x.Items).ThenInclude(x => x.InspectionForm).ThenInclude(x => x.Grade).OrderByDescending(x => x.Id).ToListAsync();
            return Results.Ok(invoices.Select(x => new { x.Id, x.InvoiceNo, x.InvoiceDate, x.TotalAmount, Customer = x.Customer?.Name ?? "", Items = x.Items.Select(i => new { i.InspectionFormId, i.Mtr, i.Rate, i.Amount, RollNo = i.InspectionForm?.RollNo ?? "", Product = i.InspectionForm?.FinalProduct?.Final_Product ?? "", Grade = i.InspectionForm?.Grade?.Name ?? "" }) }));
        });
    }
}
