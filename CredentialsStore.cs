using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace TrelloDesktop;

public sealed class CredentialsStore
{
    private static readonly byte[] Entropy = Encoding.UTF8.GetBytes("TrelloDesktop.Credentials.v1");
    private readonly string _filePath;

    public CredentialsStore()
    {
        var appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
        var directory = Path.Combine(appData, "TrelloDesktop");
        _filePath = Path.Combine(directory, "credentials.bin");
    }

    public bool TryLoad(out AppCredentials? credentials)
    {
        credentials = null;
        if (!File.Exists(_filePath))
        {
            return false;
        }

        try
        {
            var encrypted = File.ReadAllBytes(_filePath);
            var decrypted = ProtectedData.Unprotect(encrypted, Entropy, DataProtectionScope.CurrentUser);
            credentials = JsonSerializer.Deserialize<AppCredentials>(decrypted);

            if (credentials is null || string.IsNullOrWhiteSpace(credentials.ApiKey) || string.IsNullOrWhiteSpace(credentials.Token))
            {
                credentials = null;
                return false;
            }

            return true;
        }
        catch
        {
            credentials = null;
            return false;
        }
    }

    public void Save(AppCredentials credentials)
    {
        ArgumentNullException.ThrowIfNull(credentials);
        if (string.IsNullOrWhiteSpace(credentials.ApiKey) || string.IsNullOrWhiteSpace(credentials.Token))
        {
            throw new InvalidOperationException("API key and token are required.");
        }

        var directory = Path.GetDirectoryName(_filePath);
        if (!string.IsNullOrWhiteSpace(directory))
        {
            Directory.CreateDirectory(directory);
        }

        var jsonBytes = JsonSerializer.SerializeToUtf8Bytes(credentials);
        var encrypted = ProtectedData.Protect(jsonBytes, Entropy, DataProtectionScope.CurrentUser);
        File.WriteAllBytes(_filePath, encrypted);
    }

    public void Clear()
    {
        if (File.Exists(_filePath))
        {
            File.Delete(_filePath);
        }
    }
}
