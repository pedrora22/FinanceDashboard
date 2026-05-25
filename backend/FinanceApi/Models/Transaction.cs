namespace FinanceApi.Models;

public class Transaction
{
    public int Id { get; set; }
    public DateOnly Date { get; set; }
    public string Description { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string? Category { get; set; }
    public string Source { get; set; } = string.Empty;
    public string? ExternalId { get; set; }
}
