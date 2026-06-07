using System.Text.Json;

namespace TrelloDesktop;

public sealed class BackupJsonService
{
    private const string SupportedVersion = "1.0";

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = null,
        WriteIndented = true
    };

    public string Serialize(BackupFileDto backup)
    {
        return JsonSerializer.Serialize(backup, JsonOptions);
    }

    public (BackupFileDto? Backup, ImportReportDto Report) DeserializeAndValidate(string json)
    {
        var report = new ImportReportDto();
        BackupFileDto? backup;

        try
        {
            backup = JsonSerializer.Deserialize<BackupFileDto>(json, JsonOptions);
        }
        catch (JsonException ex)
        {
            report.Issues.Add(new ImportIssueDto
            {
                Code = ImportErrorCode.InvalidJson,
                Message = ex.Message,
                Path = ex.Path
            });
            return (null, report);
        }

        if (backup is null)
        {
            report.Issues.Add(new ImportIssueDto
            {
                Code = ImportErrorCode.InvalidJson,
                Message = "Kopijos turinys yra tuščias."
            });
            return (null, report);
        }

        Validate(backup, report);
        return (backup, report);
    }

    private static void Validate(BackupFileDto backup, ImportReportDto report)
    {
        if (!string.Equals(backup.FormatVersion, SupportedVersion, StringComparison.Ordinal))
        {
            report.Issues.Add(new ImportIssueDto
            {
                Code = ImportErrorCode.UnsupportedVersion,
                Message = $"Nepalaikoma formatVersion „{backup.FormatVersion}“. Tikimasi „{SupportedVersion}“.",
                Path = "$.formatVersion"
            });
        }

        if (string.IsNullOrWhiteSpace(backup.Board.Name))
        {
            report.Issues.Add(new ImportIssueDto
            {
                Code = ImportErrorCode.ValidationError,
                Message = "Lentos pavadinimas yra privalomas.",
                Path = "$.board.name"
            });
        }

        for (var listIndex = 0; listIndex < backup.Board.Lists.Count; listIndex++)
        {
            var list = backup.Board.Lists[listIndex];
            if (string.IsNullOrWhiteSpace(list.Name))
            {
                report.Issues.Add(new ImportIssueDto
                {
                    Code = ImportErrorCode.ValidationError,
                    Message = "Sąrašo pavadinimas yra privalomas.",
                    Path = $"$.board.lists[{listIndex}].name"
                });
            }

            for (var cardIndex = 0; cardIndex < list.Cards.Count; cardIndex++)
            {
                var card = list.Cards[cardIndex];
                if (string.IsNullOrWhiteSpace(card.Name))
                {
                    report.Issues.Add(new ImportIssueDto
                    {
                        Code = ImportErrorCode.ValidationError,
                        Message = "Kortelės pavadinimas yra privalomas.",
                        Path = $"$.board.lists[{listIndex}].cards[{cardIndex}].name"
                    });
                }
            }
        }
    }
}
