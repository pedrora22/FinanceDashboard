using System.Globalization;
using CsvHelper;
using CsvHelper.Configuration;
using FinanceApi.Models;

namespace FinanceApi.Importers;

public class NubankCsvImporter : ICsvImporter
{
    public string Source => "nubank";

    public async Task<IReadOnlyList<Transaction>> ParseAsync(Stream csv, CancellationToken ct = default)
    {
        using var reader = new StreamReader(csv);
        var content = await reader.ReadToEndAsync(ct);

        var headerLine = content.Split('\n').FirstOrDefault()?.Trim() ?? string.Empty;
        var format = DetectFormat(headerLine);

        var config = new CsvConfiguration(CultureInfo.InvariantCulture)
        {
            HasHeaderRecord = true,
            TrimOptions = TrimOptions.Trim,
        };

        return format switch
        {
            NubankFormat.Account => await ParseAccountAsync(content, config, ct),
            NubankFormat.Card => await ParseCardAsync(content, config, ct),
            _ => throw new InvalidOperationException(
                $"CSV do Nubank em formato desconhecido. Headers: '{headerLine}'."),
        };
    }

    private static NubankFormat DetectFormat(string headerLine)
    {
        var headers = headerLine.Split(',').Select(h => h.Trim()).ToHashSet(StringComparer.OrdinalIgnoreCase);

        if (headers.Contains("Identificador") || headers.Contains("Valor"))
            return NubankFormat.Account;

        if (headers.Contains("title") && headers.Contains("amount"))
            return NubankFormat.Card;

        return NubankFormat.Unknown;
    }

    private async Task<List<Transaction>> ParseAccountAsync(string content, CsvConfiguration config, CancellationToken ct)
    {
        using var stringReader = new StringReader(content);
        using var csvReader = new CsvReader(stringReader, config);
        csvReader.Context.RegisterClassMap<AccountRowMap>();

        var transactions = new List<Transaction>();
        await foreach (var row in csvReader.GetRecordsAsync<AccountRow>(ct))
        {
            transactions.Add(new Transaction
            {
                Date = DateOnly.FromDateTime(row.Date),
                Description = row.Description,
                Amount = row.Amount,
                ExternalId = row.Identificador,
                Source = Source,
            });
        }
        return transactions;
    }

    private async Task<List<Transaction>> ParseCardAsync(string content, CsvConfiguration config, CancellationToken ct)
    {
        using var stringReader = new StringReader(content);
        using var csvReader = new CsvReader(stringReader, config);
        csvReader.Context.RegisterClassMap<CardRowMap>();

        var transactions = new List<Transaction>();
        await foreach (var row in csvReader.GetRecordsAsync<CardRow>(ct))
        {
            transactions.Add(new Transaction
            {
                Date = DateOnly.FromDateTime(row.Date),
                Description = row.Title,
                Amount = -row.Amount,
                ExternalId = null,
                Source = Source,
                Category = row.Category,
            });
        }
        return transactions;
    }

    private enum NubankFormat { Unknown, Account, Card }

    private sealed class AccountRow
    {
        public DateTime Date { get; set; }
        public decimal Amount { get; set; }
        public string Identificador { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
    }

    private sealed class AccountRowMap : ClassMap<AccountRow>
    {
        public AccountRowMap()
        {
            Map(r => r.Date).Name("Data");
            Map(r => r.Amount).Name("Valor");
            Map(r => r.Identificador).Name("Identificador");
            Map(r => r.Description).Name("Descrição", "Descricao");
        }
    }

    private sealed class CardRow
    {
        public DateTime Date { get; set; }
        public decimal Amount { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Category { get; set; }
    }

    private sealed class CardRowMap : ClassMap<CardRow>
    {
        public CardRowMap()
        {
            Map(r => r.Date).Name("date");
            Map(r => r.Amount).Name("amount");
            Map(r => r.Title).Name("title");
            Map(r => r.Category).Name("category").Optional();
        }
    }
}
