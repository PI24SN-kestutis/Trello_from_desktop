using System.Net;
using System.Diagnostics;

namespace TrelloDesktop;

public partial class SettingsForm : Form
{
    private bool _isTesting;
    private bool _connectionVerified;

    public string ApiKey => txtApiKey.Text.Trim();
    public string Token => txtToken.Text.Trim();
    public bool ClearRequested { get; private set; }

    public SettingsForm(AppCredentials? existingCredentials)
    {
        InitializeComponent();
        ApplyModernUi();

        txtApiKey.Text = existingCredentials?.ApiKey ?? string.Empty;
        txtToken.Text = existingCredentials?.Token ?? string.Empty;

        txtApiKey.TextChanged += CredentialsChanged;
        txtToken.TextChanged += CredentialsChanged;

        _connectionVerified = false;
        btnSave.Enabled = false;
        lblConnectionStatus.Text = "Prieš išsaugodami patikrinkite ryšį.";
    }

    private void ApplyModernUi()
    {
        ModernUi.StyleForm(this);
        BackColor = ModernUi.SurfaceBackground;

        ModernUi.StyleTextBox(txtApiKey);
        ModernUi.StyleTextBox(txtToken);
        ModernUi.StyleSecondaryButton(btnClearSaved);
        ModernUi.StylePrimaryButton(btnTestConnection);
        ModernUi.StyleSecondaryButton(btnOpenTokenPage);
        ModernUi.StylePrimaryButton(btnSave);
        ModernUi.StyleSecondaryButton(btnCancel);

        lblApiKey.ForeColor = ModernUi.TextMuted;
        lblToken.ForeColor = ModernUi.TextMuted;
        lblConnectionStatus.ForeColor = ModernUi.TextMuted;
    }

    private void btnSave_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(ApiKey) || string.IsNullOrWhiteSpace(Token))
        {
            MessageBox.Show("API raktas ir žetonas yra privalomi.", "Nustatymai", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (!_connectionVerified)
        {
            MessageBox.Show("Prieš išsaugodami sėkmingai įvykdykite „Tikrinti ryšį“.", "Nustatymai", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        DialogResult = DialogResult.OK;
        Close();
    }

    private async void btnTestConnection_Click(object? sender, EventArgs e)
    {
        if (_isTesting)
        {
            return;
        }

        if (string.IsNullOrWhiteSpace(ApiKey) || string.IsNullOrWhiteSpace(Token))
        {
            MessageBox.Show("Pirmiausia įveskite API raktą ir žetoną.", "Nustatymai", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        try
        {
            _isTesting = true;
            btnTestConnection.Enabled = false;
            btnSave.Enabled = false;
            lblConnectionStatus.Text = "Tikrinamas ryšys...";

            var trello = new TrelloClient(ApiKey, Token);
            await trello.GetBoardsAsync();

            _connectionVerified = true;
            btnSave.Enabled = true;
            lblConnectionStatus.Text = "Ryšys sėkmingas.";
        }
        catch (Exception ex)
        {
            _connectionVerified = false;
            btnSave.Enabled = false;
            lblConnectionStatus.Text = "Ryšio patikrinti nepavyko.";
            var details = BuildConnectionFailureDetails(ex);
            MessageBox.Show(details, "Ryšio tikrinimas", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            _isTesting = false;
            btnTestConnection.Enabled = true;
            btnSave.Enabled = _connectionVerified;
        }
    }

    private void btnClearSaved_Click(object? sender, EventArgs e)
    {
        var confirm = MessageBox.Show("Ar pašalinti šiame kompiuteryje išsaugotus prisijungimo duomenis?", "Nustatymai", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (confirm != DialogResult.Yes)
        {
            return;
        }

        ClearRequested = true;
        DialogResult = DialogResult.OK;
        Close();
    }

    private void CredentialsChanged(object? sender, EventArgs e)
    {
        if (_isTesting)
        {
            return;
        }

        _connectionVerified = false;
        btnSave.Enabled = false;
        lblConnectionStatus.Text = "Duomenys pakeisti. Patikrinkite ryšį iš naujo.";
    }

    private void btnOpenTokenPage_Click(object? sender, EventArgs e)
    {
        try
        {
            var url = BuildTokenPageUrl(ApiKey);
            Process.Start(new ProcessStartInfo
            {
                FileName = url,
                UseShellExecute = true
            });
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Nepavyko atidaryti naršyklės.\n{ex.Message}", "Raktai", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private static string BuildTokenPageUrl(string apiKey)
    {
        if (!string.IsNullOrWhiteSpace(apiKey))
        {
            var encodedKey = Uri.EscapeDataString(apiKey.Trim());
            return $"https://trello.com/1/authorize?expiration=never&scope=read,write&response_type=token&name=TrelloDesktop&key={encodedKey}";
        }

        return "https://developer.atlassian.com/cloud/trello/guides/rest-api/authorization/";
    }

    private static string BuildConnectionFailureDetails(Exception ex)
    {
        var baseMessage = "Nepavyko prisijungti prie Trello API.";

        if (ex is HttpRequestException httpEx)
        {
            if (httpEx.StatusCode is HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden)
            {
                return baseMessage + "\n\n" +
                       "Gauta 401/403 klaida.\n" +
                       "Dažniausia priežastis: API raktas ir tokenas nėra tos pačios poros.\n\n" +
                       "Ką daryti:\n" +
                       "1. Prisijunkite su norimu Trello vartotoju.\n" +
                       "2. Sugeneruokite naują tokeną būtent tam pačiam API raktui.\n" +
                       "3. Įsitikinkite, kad tokenas turi bent 'read' teises (geriausia 'read,write').\n" +
                       "4. Įklijuokite abu duomenis iš naujo ir pakartokite tikrinimą.\n\n" +
                       $"Techninė žinutė: {httpEx.Message}";
            }

            if (httpEx.StatusCode == HttpStatusCode.TooManyRequests)
            {
                return baseMessage + "\n\n" +
                       "Gauta 429 klaida (per daug užklausų).\n" +
                       "Palaukite 30-60 sek. ir bandykite dar kartą.";
            }

            if (httpEx.StatusCode == HttpStatusCode.BadRequest)
            {
                return baseMessage + "\n\n" +
                       "Gauta 400 klaida.\n" +
                       "Patikrinkite, ar API raktas ir tokenas įvesti pilnai, be papildomų simbolių.";
            }
        }

        return baseMessage + "\n\n" +
               "Jei naudojate kito vartotojo paskyrą, tai yra normalu: reikia naujo tokeno tam vartotojui.\n" +
               "Programos lokalus šifravimas (DPAPI) netrukdo tikrinimui – tikrinimas vyksta su šiuo metu įvestais duomenimis.\n\n" +
               $"Techninė žinutė: {ex.Message}";
    }
}
