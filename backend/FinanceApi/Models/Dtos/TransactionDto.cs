namespace FinanceApi.Models.Dtos;

public record TransactionDto(
    int Id,
    DateOnly Date,
    string Description,
    decimal Amount,
    string? Category,
    string Source);
