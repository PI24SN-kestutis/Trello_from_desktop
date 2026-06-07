using System.Reflection;
using System.Text.Json;

namespace TrelloDesktop;

public sealed class BoardExportService
{
    private readonly TrelloClient _trello;

    public BoardExportService(TrelloClient trello)
    {
        _trello = trello;
    }

    public async Task<BackupFileDto> ExportBoardAsync(string boardId)
    {
        var boardJson = await _trello.GetBoardAsync(boardId);
        var listsJson = await _trello.GetListsAsync(boardId, includeArchived: true);

        var backup = new BackupFileDto
        {
            ExportedAtUtc = DateTime.UtcNow,
            Source = new BackupSourceDto
            {
                App = "TrelloDesktop",
                AppVersion = Assembly.GetExecutingAssembly().GetName().Version?.ToString()
            },
            Board = new BoardBackupDto
            {
                Name = GetString(boardJson, "name") ?? string.Empty,
                Desc = GetString(boardJson, "desc"),
                IsArchived = GetBoolean(boardJson, "closed")
            }
        };

        foreach (var listJson in listsJson.EnumerateArray())
        {
            var listId = GetString(listJson, "id");
            var listBackup = new ListBackupDto
            {
                Name = GetString(listJson, "name") ?? string.Empty,
                IsArchived = GetBoolean(listJson, "closed"),
                Pos = GetDouble(listJson, "pos")
            };

            if (!string.IsNullOrWhiteSpace(listId))
            {
                var cardsJson = await _trello.GetCardsAsync(listId, includeArchived: true);
                foreach (var cardJson in cardsJson.EnumerateArray())
                {
                    var cardBackup = new CardBackupDto
                    {
                        Name = GetString(cardJson, "name") ?? string.Empty,
                        Desc = GetString(cardJson, "desc"),
                        Due = GetDateTimeOffset(cardJson, "due"),
                        IsArchived = GetBoolean(cardJson, "closed"),
                        Pos = GetDouble(cardJson, "pos")
                    };

                    if (cardJson.TryGetProperty("labels", out var labelsJson) && labelsJson.ValueKind == JsonValueKind.Array)
                    {
                        foreach (var labelJson in labelsJson.EnumerateArray())
                        {
                            cardBackup.Labels.Add(new LabelBackupDto
                            {
                                Name = GetString(labelJson, "name"),
                                Color = GetString(labelJson, "color")
                            });
                        }
                    }

                    listBackup.Cards.Add(cardBackup);
                }
            }

            backup.Board.Lists.Add(listBackup);
        }

        return backup;
    }

    private static string? GetString(JsonElement json, string propertyName)
    {
        if (!json.TryGetProperty(propertyName, out var value))
        {
            return null;
        }

        return value.ValueKind == JsonValueKind.String ? value.GetString() : null;
    }

    private static bool GetBoolean(JsonElement json, string propertyName)
    {
        if (!json.TryGetProperty(propertyName, out var value))
        {
            return false;
        }

        return value.ValueKind switch
        {
            JsonValueKind.True => true,
            JsonValueKind.False => false,
            _ => false
        };
    }

    private static double? GetDouble(JsonElement json, string propertyName)
    {
        if (!json.TryGetProperty(propertyName, out var value))
        {
            return null;
        }

        return value.ValueKind == JsonValueKind.Number && value.TryGetDouble(out var number) ? number : null;
    }

    private static DateTimeOffset? GetDateTimeOffset(JsonElement json, string propertyName)
    {
        if (!json.TryGetProperty(propertyName, out var value) || value.ValueKind == JsonValueKind.Null)
        {
            return null;
        }

        if (value.ValueKind == JsonValueKind.String && DateTimeOffset.TryParse(value.GetString(), out var parsed))
        {
            return parsed;
        }

        return null;
    }
}
