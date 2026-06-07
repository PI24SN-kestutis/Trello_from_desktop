namespace TrelloDesktop;

public sealed class BoardImportService
{
    private readonly TrelloClient _trello;

    public BoardImportService(TrelloClient trello)
    {
        _trello = trello;
    }

    public async Task<ImportReportDto> ImportAsNewBoardAsync(BackupFileDto backup)
    {
        var report = new ImportReportDto();

        var boardId = await _trello.CreateBoardAsync(backup.Board.Name, backup.Board.Desc);
        var labelMap = await BuildLabelMapAsync(boardId, report);

        for (var listIndex = 0; listIndex < backup.Board.Lists.Count; listIndex++)
        {
            var list = backup.Board.Lists[listIndex];
            string? listId = null;

            try
            {
                listId = await _trello.CreateListAsync(boardId, list.Name, list.Pos);
                report.ListsCreated++;
            }
            catch (Exception ex)
            {
                    report.Issues.Add(new ImportIssueDto
                    {
                        Code = ImportErrorCode.ApiError,
                        Message = $"Nepavyko sukurti sąrašo „{list.Name}“: {ex.Message}",
                        Path = $"$.board.lists[{listIndex}]"
                    });
                continue;
            }

            for (var cardIndex = 0; cardIndex < list.Cards.Count; cardIndex++)
            {
                var card = list.Cards[cardIndex];

                try
                {
                    var cardId = await _trello.CreateCardAsync(listId, card);
                    report.CardsCreated++;

                    await RestoreLabelsAsync(boardId, cardId, card, labelMap, report, $"$.board.lists[{listIndex}].cards[{cardIndex}].labels");

                    if (card.IsArchived)
                    {
                        await _trello.ArchiveCardAsync(cardId);
                        report.CardsArchived++;
                    }
                }
                catch (Exception ex)
                {
                    report.Issues.Add(new ImportIssueDto
                    {
                        Code = ImportErrorCode.ApiError,
                        Message = $"Nepavyko sukurti kortelės „{card.Name}“: {ex.Message}",
                        Path = $"$.board.lists[{listIndex}].cards[{cardIndex}]"
                    });
                }
            }

            if (list.IsArchived)
            {
                try
                {
                    await _trello.ArchiveListAsync(listId);
                    report.ListsArchived++;
                }
                catch (Exception ex)
                {
                    report.Issues.Add(new ImportIssueDto
                    {
                        Code = ImportErrorCode.ApiError,
                        Message = $"Nepavyko archyvuoti sąrašo „{list.Name}“: {ex.Message}",
                        Path = $"$.board.lists[{listIndex}].isArchived"
                    });
                }
            }
        }

        if (backup.Board.IsArchived)
        {
            try
            {
                await _trello.ArchiveBoardAsync(boardId);
            }
            catch (Exception ex)
            {
                report.Issues.Add(new ImportIssueDto
                {
                    Code = ImportErrorCode.ApiError,
                    Message = $"Nepavyko archyvuoti importuotos lentos: {ex.Message}",
                    Path = "$.board.isArchived"
                });
            }
        }

        return report;
    }

    private async Task<Dictionary<string, string>> BuildLabelMapAsync(string boardId, ImportReportDto report)
    {
        var labelMap = new Dictionary<string, string>(StringComparer.Ordinal);

        try
        {
            var labels = await _trello.GetLabelsAsync(boardId);
            foreach (var label in labels.EnumerateArray())
            {
                var id = TryGetString(label, "id");
                if (string.IsNullOrWhiteSpace(id))
                {
                    continue;
                }

                var key = BuildLabelKey(TryGetString(label, "name"), TryGetString(label, "color"));
                if (!labelMap.ContainsKey(key))
                {
                    labelMap.Add(key, id);
                }
            }
        }
        catch (Exception ex)
        {
            report.Issues.Add(new ImportIssueDto
            {
                Code = ImportErrorCode.ApiError,
                Message = $"Nepavyko nuskaityti esamų lentos etikečių: {ex.Message}",
                Path = "$.board.labels"
            });
        }

        return labelMap;
    }

    private async Task RestoreLabelsAsync(
        string boardId,
        string cardId,
        CardBackupDto card,
        Dictionary<string, string> labelMap,
        ImportReportDto report,
        string path)
    {
        foreach (var label in card.Labels)
        {
            var key = BuildLabelKey(label.Name, label.Color);

            if (!labelMap.TryGetValue(key, out var labelId))
            {
                try
                {
                    labelId = await _trello.CreateLabelAsync(boardId, label.Name, label.Color);
                    if (!string.IsNullOrWhiteSpace(labelId))
                    {
                        labelMap[key] = labelId;
                    }
                }
                catch (Exception ex)
                {
                    report.Issues.Add(new ImportIssueDto
                    {
                        Code = ImportErrorCode.ApiError,
                        Message = $"Nepavyko sukurti etiketės „{label.Name}“ ({NormalizeColor(label.Color)}): {ex.Message}",
                        Path = path
                    });
                    continue;
                }
            }

            if (string.IsNullOrWhiteSpace(labelId))
            {
                continue;
            }

            try
            {
                await _trello.AddLabelToCardAsync(cardId, labelId);
            }
            catch (Exception ex)
            {
                report.Issues.Add(new ImportIssueDto
                {
                    Code = ImportErrorCode.ApiError,
                    Message = $"Nepavyko priskirti etiketės „{label.Name}“ kortelei „{card.Name}“: {ex.Message}",
                    Path = path
                });
            }
        }
    }

    private static string BuildLabelKey(string? name, string? color)
    {
        var normalizedName = (name ?? string.Empty).Trim();
        var normalizedColor = NormalizeColor(color);
        return $"{normalizedName}|{normalizedColor}";
    }

    private static string NormalizeColor(string? color)
    {
        return string.IsNullOrWhiteSpace(color) ? "null" : color.Trim().ToLowerInvariant();
    }

    private static string? TryGetString(System.Text.Json.JsonElement json, string propertyName)
    {
        if (!json.TryGetProperty(propertyName, out var value))
        {
            return null;
        }

        return value.ValueKind == System.Text.Json.JsonValueKind.String ? value.GetString() : null;
    }
}
