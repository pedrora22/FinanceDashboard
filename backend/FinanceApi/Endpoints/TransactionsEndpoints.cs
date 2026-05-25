using FinanceApi.Data;
using FinanceApi.Importers;
using FinanceApi.Models;
using FinanceApi.Models.Dtos;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FinanceApi.Endpoints;

public static class TransactionsEndpoints
{
    public static IEndpointRouteBuilder MapTransactionsEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/transactions").WithTags("Transactions");

        group.MapPost("/import", ImportAsync)
             .DisableAntiforgery()
             .WithName("ImportTransactions");

        group.MapGet("/", ListAsync).WithName("ListTransactions");
        group.MapGet("/summary", SummaryAsync).WithName("TransactionsSummary");

        return app;
    }

    private static async Task<Results<Ok<ImportResult>, BadRequest<string>>> ImportAsync(
        [FromQuery] string source,
        IFormFile file,
        IEnumerable<ICsvImporter> importers,
        AppDbContext db,
        CancellationToken ct)
    {
        if (file is null || file.Length == 0)
            return TypedResults.BadRequest("Arquivo CSV vazio ou não enviado.");

        var importer = importers.FirstOrDefault(i =>
            string.Equals(i.Source, source, StringComparison.OrdinalIgnoreCase));

        if (importer is null)
            return TypedResults.BadRequest($"Fonte '{source}' não suportada.");

        await using var stream = file.OpenReadStream();
        var parsed = await importer.ParseAsync(stream, ct);

        db.Transactions.AddRange(parsed);
        var saved = await db.SaveChangesAsync(ct);

        return TypedResults.Ok(new ImportResult(importer.Source, parsed.Count, saved));
    }

    private static async Task<Ok<IReadOnlyList<TransactionDto>>> ListAsync(
        AppDbContext db,
        CancellationToken ct,
        [FromQuery] DateOnly? from = null,
        [FromQuery] DateOnly? to = null,
        [FromQuery] string? source = null)
    {
        var query = FilteredQuery(db, from, to, source);

        var items = await query
            .OrderByDescending(t => t.Date)
            .ThenByDescending(t => t.Id)
            .Select(t => new TransactionDto(t.Id, t.Date, t.Description, t.Amount, t.Category, t.Source))
            .ToListAsync(ct);

        return TypedResults.Ok<IReadOnlyList<TransactionDto>>(items);
    }

    private static async Task<Ok<SummaryResponse>> SummaryAsync(
        AppDbContext db,
        CancellationToken ct,
        [FromQuery] DateOnly? from = null,
        [FromQuery] DateOnly? to = null,
        [FromQuery] string? source = null)
    {
        var query = FilteredQuery(db, from, to, source);

        var rows = await query
            .Select(t => new { t.Date, t.Amount, t.Category })
            .ToListAsync(ct);

        var totalIncome = rows.Where(r => r.Amount > 0).Sum(r => r.Amount);
        var totalExpense = rows.Where(r => r.Amount < 0).Sum(r => r.Amount);

        var byMonth = rows
            .GroupBy(r => new { r.Date.Year, r.Date.Month })
            .OrderBy(g => g.Key.Year).ThenBy(g => g.Key.Month)
            .Select(g => new MonthlyTotal(
                Month: $"{g.Key.Year:D4}-{g.Key.Month:D2}",
                Income: g.Where(r => r.Amount > 0).Sum(r => r.Amount),
                Expense: g.Where(r => r.Amount < 0).Sum(r => r.Amount),
                Net: g.Sum(r => r.Amount)))
            .ToList();

        var byCategory = rows
            .GroupBy(r => r.Category)
            .Select(g => new CategoryTotal(g.Key ?? "Sem categoria", g.Sum(r => r.Amount)))
            .OrderBy(c => c.Total)
            .ToList();

        var response = new SummaryResponse(
            From: from,
            To: to,
            TotalIncome: totalIncome,
            TotalExpense: totalExpense,
            Net: totalIncome + totalExpense,
            ByMonth: byMonth,
            ByCategory: byCategory);

        return TypedResults.Ok(response);
    }

    private static IQueryable<Transaction> FilteredQuery(
        AppDbContext db,
        DateOnly? from,
        DateOnly? to,
        string? source)
    {
        IQueryable<Transaction> q = db.Transactions.AsNoTracking();

        if (from.HasValue) q = q.Where(t => t.Date >= from.Value);
        if (to.HasValue) q = q.Where(t => t.Date <= to.Value);
        if (!string.IsNullOrWhiteSpace(source))
            q = q.Where(t => t.Source == source);

        return q;
    }
}
