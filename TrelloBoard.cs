namespace TrelloDesktop;

public class TrelloBoard
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public bool IsArchived { get; set; }

    public override string ToString() => IsArchived ? $"{Name} (Archyvuota)" : Name;
}
