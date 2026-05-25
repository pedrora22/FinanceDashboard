using FinanceApi.Models;

namespace FinanceApi.Importers;

public interface ICsvImporter
{
    string Source { get; }

    Task<IReadOnlyList<Transaction>> ParseAsync(Stream csv, CancellationToken ct = default);
}
