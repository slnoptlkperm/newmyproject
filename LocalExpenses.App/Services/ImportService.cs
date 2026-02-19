using LocalExpenses.App.Data;
using LocalExpenses.App.Models;
using LocalExpenses.App.Parsers;
using Microsoft.EntityFrameworkCore;

namespace LocalExpenses.App.Services;

public class ImportService(AppDbContext db, IEnumerable<IStatementParser> parsers, FingerprintService fingerprintService)
{
    public async Task<(ParsedStatement statement, IStatementParser parser)> ParseAsync(Stream stream, string fileName, CancellationToken ct)
    {
        foreach (var parser in parsers)
        {
            stream.Position = 0;
            if (parser.CanParse(stream, fileName, out _))
            {
                stream.Position = 0;
                return (await parser.ParseAsync(stream, fileName, ct), parser);
            }
        }

        throw new InvalidOperationException("Не найден подходящий парсер для файла");
    }

    public async Task<ImportBatch> SaveAsync(ParsedStatement statement, string fileName, bool importIncome, CancellationToken ct)
    {
        var batch = new ImportBatch { Source = statement.Source, FileName = fileName };
        db.ImportBatches.Add(batch);

        foreach (var op in statement.Operations)
        {
            if (!importIncome && op.Amount > 0)
            {
                batch.ErrorsCount++;
                continue;
            }

            try
            {
                var tx = new Transaction
                {
                    OperationDate = op.OperationDate,
                    PostingDate = op.PostingDate,
                    Amount = op.Amount,
                    Currency = op.Currency ?? statement.Currency ?? "RUB",
                    Description = op.Description,
                    BankCategory = op.BankCategory,
                    Source = statement.Source,
                    ExternalCode = op.ExternalCode,
                    Status = op.Status,
                    Fingerprint = fingerprintService.Build(statement.Source, statement.AccountNumber, op.OperationDate, op.Amount, op.Description, op.ExternalCode)
                };
                db.Transactions.Add(tx);
                await db.SaveChangesAsync(ct);
                batch.AddedCount++;
            }
            catch (DbUpdateException)
            {
                db.ChangeTracker.Clear();
                batch.SkippedDuplicatesCount++;
            }
        }

        await db.SaveChangesAsync(ct);
        return batch;
    }
}
