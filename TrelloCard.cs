namespace TrelloDesktop;

public class TrelloCard
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Desc { get; set; } = string.Empty;
    public DateTimeOffset? Due { get; set; }
    public bool IsArchived { get; set; }

    public override string ToString() => IsArchived ? $"{Name} (Archyvuota)" : Name;
}
