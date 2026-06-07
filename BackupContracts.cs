using System.Text.Json.Serialization;

namespace TrelloDesktop;

public sealed class BackupFileDto
{
    [JsonPropertyName("formatVersion")]
    public string FormatVersion { get; set; } = "1.0";

    [JsonPropertyName("exportedAtUtc")]
    public DateTime ExportedAtUtc { get; set; }

    [JsonPropertyName("source")]
    public BackupSourceDto? Source { get; set; }

    [JsonPropertyName("board")]
    public BoardBackupDto Board { get; set; } = new();
}

public sealed class BackupSourceDto
{
    [JsonPropertyName("app")]
    public string? App { get; set; }

    [JsonPropertyName("appVersion")]
    public string? AppVersion { get; set; }
}

public sealed class BoardBackupDto
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("desc")]
    public string? Desc { get; set; }

    [JsonPropertyName("isArchived")]
    public bool IsArchived { get; set; }

    [JsonPropertyName("lists")]
    public List<ListBackupDto> Lists { get; set; } = new();
}

public sealed class ListBackupDto
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("isArchived")]
    public bool IsArchived { get; set; }

    [JsonPropertyName("pos")]
    public double? Pos { get; set; }

    [JsonPropertyName("cards")]
    public List<CardBackupDto> Cards { get; set; } = new();
}

public sealed class CardBackupDto
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("desc")]
    public string? Desc { get; set; }

    [JsonPropertyName("due")]
    public DateTimeOffset? Due { get; set; }

    [JsonPropertyName("isArchived")]
    public bool IsArchived { get; set; }

    [JsonPropertyName("pos")]
    public double? Pos { get; set; }

    [JsonPropertyName("labels")]
    public List<LabelBackupDto> Labels { get; set; } = new();
}

public sealed class LabelBackupDto
{
    [JsonPropertyName("name")]
    public string? Name { get; set; }

    [JsonPropertyName("color")]
    public string? Color { get; set; }
}

public enum ImportErrorCode
{
    InvalidJson,
    UnsupportedVersion,
    ValidationError,
    PartialImport,
    ApiError
}

public sealed class ImportIssueDto
{
    public ImportErrorCode Code { get; set; }
    public string Message { get; set; } = string.Empty;
    public string? Path { get; set; }
}

public sealed class ImportReportDto
{
    public int ListsCreated { get; set; }
    public int CardsCreated { get; set; }
    public int ListsArchived { get; set; }
    public int CardsArchived { get; set; }
    public List<ImportIssueDto> Issues { get; set; } = new();

    public bool HasErrors => Issues.Count > 0;
}