using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace TrelloDesktop;

public class TrelloClient
{
    private readonly string _apiKey;
    private readonly string _token;
    private readonly HttpClient _http;

    public TrelloClient(string apiKey, string token)
    {
        _apiKey = apiKey;
        _token = token;
        _http = new HttpClient();
    }

    private string BuildUrl(string path)
    {
        var separator = path.Contains('?') ? "&" : "?";
        return $"https://api.trello.com/1/{path}{separator}key={_apiKey}&token={_token}";
    }

    public async Task<JsonElement> GetBoardsAsync(bool includeArchived = false)
    {
        var filter = includeArchived ? "all" : "open";
        var url = BuildUrl($"members/me/boards?filter={filter}&fields=id,name,closed");
        var response = await _http.GetAsync(url);

        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync();
        using var document = JsonDocument.Parse(json);
        return document.RootElement.Clone();
    }

    public async Task<JsonElement> GetBoardAsync(string boardId)
    {
        var url = BuildUrl($"boards/{boardId}?fields=name,desc,closed");
        var response = await _http.GetAsync(url);

        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync();
        using var document = JsonDocument.Parse(json);
        return document.RootElement.Clone();
    }

    public async Task<JsonElement> GetListsAsync(string boardId, bool includeArchived = false)
    {
        var filter = includeArchived ? "all" : "open";
        var url = BuildUrl($"boards/{boardId}/lists?filter={filter}&fields=id,name,closed,pos");
        var response = await _http.GetAsync(url);

        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync();
        using var document = JsonDocument.Parse(json);
        return document.RootElement.Clone();
    }

    public async Task<JsonElement> GetCardsAsync(string listId, bool includeArchived = false)
    {
        var filter = includeArchived ? "all" : "open";
        var url = BuildUrl($"lists/{listId}/cards?filter={filter}&fields=id,name,desc,due,closed,pos,labels");
        var response = await _http.GetAsync(url);

        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync();
        using var document = JsonDocument.Parse(json);
        return document.RootElement.Clone();
    }

    public async Task<string> CreateBoardAsync(string name, string? desc)
    {
        var path = $"boards?name={Uri.EscapeDataString(name)}";
        if (!string.IsNullOrWhiteSpace(desc))
        {
            path += $"&desc={Uri.EscapeDataString(desc)}";
        }

        var response = await _http.PostAsync(BuildUrl(path), content: null);
        response.EnsureSuccessStatusCode();
        var created = await ParseResponseAsync(response);
        return created.GetProperty("id").GetString() ?? string.Empty;
    }

    public async Task UpdateBoardNameAsync(string boardId, string newName)
    {
        var path = $"boards/{Uri.EscapeDataString(boardId)}?name={Uri.EscapeDataString(newName)}";
        var response = await _http.PutAsync(BuildUrl(path), content: null);
        response.EnsureSuccessStatusCode();
    }

    public async Task<string> CreateListAsync(string boardId, string name, double? pos)
    {
        var path = $"lists?idBoard={Uri.EscapeDataString(boardId)}&name={Uri.EscapeDataString(name)}";
        if (pos.HasValue)
        {
            path += $"&pos={pos.Value.ToString(System.Globalization.CultureInfo.InvariantCulture)}";
        }

        var response = await _http.PostAsync(BuildUrl(path), content: null);
        response.EnsureSuccessStatusCode();
        var created = await ParseResponseAsync(response);
        return created.GetProperty("id").GetString() ?? string.Empty;
    }

    public async Task UpdateListNameAsync(string listId, string newName)
    {
        var path = $"lists/{Uri.EscapeDataString(listId)}?name={Uri.EscapeDataString(newName)}";
        var response = await _http.PutAsync(BuildUrl(path), content: null);
        response.EnsureSuccessStatusCode();
    }

    public async Task DeleteListAsync(string listId)
    {
        var response = await _http.DeleteAsync(BuildUrl($"lists/{Uri.EscapeDataString(listId)}"));
        response.EnsureSuccessStatusCode();
    }

    public async Task<string> CreateCardAsync(string listId, CardBackupDto card)
    {
        var path = $"cards?idList={Uri.EscapeDataString(listId)}&name={Uri.EscapeDataString(card.Name)}";
        if (!string.IsNullOrWhiteSpace(card.Desc))
        {
            path += $"&desc={Uri.EscapeDataString(card.Desc)}";
        }

        if (card.Due.HasValue)
        {
            path += $"&due={Uri.EscapeDataString(card.Due.Value.UtcDateTime.ToString("O"))}";
        }

        if (card.Pos.HasValue)
        {
            path += $"&pos={card.Pos.Value.ToString(System.Globalization.CultureInfo.InvariantCulture)}";
        }

        var response = await _http.PostAsync(BuildUrl(path), content: null);
        response.EnsureSuccessStatusCode();
        var created = await ParseResponseAsync(response);
        return created.GetProperty("id").GetString() ?? string.Empty;
    }

    public async Task UpdateCardNameAsync(string cardId, string newName)
    {
        var path = $"cards/{Uri.EscapeDataString(cardId)}?name={Uri.EscapeDataString(newName)}";
        var response = await _http.PutAsync(BuildUrl(path), content: null);
        response.EnsureSuccessStatusCode();
    }

    public async Task DeleteCardAsync(string cardId)
    {
        var response = await _http.DeleteAsync(BuildUrl($"cards/{Uri.EscapeDataString(cardId)}"));
        response.EnsureSuccessStatusCode();
    }

    public async Task ArchiveCardAsync(string cardId)
    {
        var response = await _http.PutAsync(BuildUrl($"cards/{Uri.EscapeDataString(cardId)}/closed?value=true"), content: null);
        response.EnsureSuccessStatusCode();
    }

    public async Task ArchiveListAsync(string listId)
    {
        var response = await _http.PutAsync(BuildUrl($"lists/{Uri.EscapeDataString(listId)}/closed?value=true"), content: null);
        response.EnsureSuccessStatusCode();
    }

    public async Task ArchiveBoardAsync(string boardId)
    {
        var response = await _http.PutAsync(BuildUrl($"boards/{Uri.EscapeDataString(boardId)}/closed?value=true"), content: null);
        response.EnsureSuccessStatusCode();
    }

    public async Task<JsonElement> GetLabelsAsync(string boardId)
    {
        var url = BuildUrl($"boards/{Uri.EscapeDataString(boardId)}/labels?fields=id,name,color");
        var response = await _http.GetAsync(url);
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync();
        using var document = JsonDocument.Parse(json);
        return document.RootElement.Clone();
    }

    public async Task<string> CreateLabelAsync(string boardId, string? name, string? color)
    {
        var safeColor = string.IsNullOrWhiteSpace(color) ? "null" : color.Trim().ToLowerInvariant();
        var safeName = name?.Trim() ?? string.Empty;
        var path = $"labels?idBoard={Uri.EscapeDataString(boardId)}&name={Uri.EscapeDataString(safeName)}&color={Uri.EscapeDataString(safeColor)}";

        var response = await _http.PostAsync(BuildUrl(path), content: null);
        response.EnsureSuccessStatusCode();
        var created = await ParseResponseAsync(response);
        return created.GetProperty("id").GetString() ?? string.Empty;
    }

    public async Task AddLabelToCardAsync(string cardId, string labelId)
    {
        var path = $"cards/{Uri.EscapeDataString(cardId)}/idLabels?value={Uri.EscapeDataString(labelId)}";
        var response = await _http.PostAsync(BuildUrl(path), content: null);
        response.EnsureSuccessStatusCode();
    }

    public async Task MoveCardToListAsync(string cardId, string targetListId)
    {
        var path = $"cards/{Uri.EscapeDataString(cardId)}?idList={Uri.EscapeDataString(targetListId)}";
        var response = await _http.PutAsync(BuildUrl(path), content: null);
        response.EnsureSuccessStatusCode();
    }

    public async Task DeleteBoardAsync(string boardId)
    {
        var response = await _http.DeleteAsync(BuildUrl($"boards/{Uri.EscapeDataString(boardId)}"));
        response.EnsureSuccessStatusCode();
    }

    private static async Task<JsonElement> ParseResponseAsync(HttpResponseMessage response)
    {
        var json = await response.Content.ReadAsStringAsync();
        using var document = JsonDocument.Parse(json);
        return document.RootElement.Clone();
    }
}
