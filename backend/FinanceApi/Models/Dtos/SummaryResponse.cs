namespace FinanceApi.Models.Dtos;

public record MonthlyTotal(string Month, decimal Income, decimal Expense, decimal Net);

public record CategoryTotal(string Category, decimal Total);

public record SummaryResponse(
    DateOnly? From,
    DateOnly? To,
    decimal TotalIncome,
    decimal TotalExpense,
    decimal Net,
    IReadOnlyList<MonthlyTotal> ByMonth,
    IReadOnlyList<CategoryTotal> ByCategory);
