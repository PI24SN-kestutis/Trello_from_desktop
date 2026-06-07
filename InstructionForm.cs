namespace TrelloDesktop;

public sealed class InstructionForm : Form
{
    private readonly TextBox _txtInstructions;
    private readonly Button _btnClose;

    public InstructionForm()
    {
        Text = "Programos instrukcija";
        StartPosition = FormStartPosition.CenterParent;
        Size = new Size(860, 640);
        MinimumSize = new Size(760, 520);

        _txtInstructions = new TextBox
        {
            Multiline = true,
            ReadOnly = true,
            ScrollBars = ScrollBars.Vertical,
            Dock = DockStyle.Fill,
            Text = BuildInstructions()
        };

        _btnClose = new Button
        {
            Text = "Uždaryti",
            Width = 120,
            Height = 36,
            Anchor = AnchorStyles.Right | AnchorStyles.Bottom
        };
        _btnClose.Click += (_, _) => Close();

        var bottomPanel = new Panel
        {
            Dock = DockStyle.Bottom,
            Height = 56,
            Padding = new Padding(12, 8, 12, 8)
        };
        bottomPanel.Controls.Add(_btnClose);
        bottomPanel.Resize += (_, _) =>
        {
            _btnClose.Left = bottomPanel.ClientSize.Width - _btnClose.Width;
            _btnClose.Top = (bottomPanel.ClientSize.Height - _btnClose.Height) / 2;
        };

        Controls.Add(_txtInstructions);
        Controls.Add(bottomPanel);

        ApplyModernUi();
    }

    private void ApplyModernUi()
    {
        ModernUi.StyleForm(this);
        ModernUi.TryEnableRoundedWindow(this);
        BackColor = ModernUi.SurfaceBackground;

        ModernUi.StyleTextBox(_txtInstructions, multiline: true);
        ModernUi.StyleSecondaryButton(_btnClose);
    }

    private static string BuildInstructions()
    {
        return
            "TRELLO DESKTOP - TRUMPA INSTRUKCIJA PRADEDANTIESIEMS\r\n\r\n" +
            "1. Prisijungimas\r\n" +
            "- Viršuje spauskite „Raktai“.\r\n" +
            "- Įveskite Trello API raktą ir žetoną.\r\n" +
            "- Spauskite „Tikrinti ryšį“.\r\n" +
            "- Jei ryšys sėkmingas, spauskite „Išsaugoti“.\r\n\r\n" +
            "2. Lentų įkėlimas\r\n" +
            "- Spauskite „Įkelti lentas“.\r\n" +
            "- Kairėje matysite lentas.\r\n" +
            "- Pasirinkus lentą, viduryje bus rodomi jos sąrašai.\r\n" +
            "- Pasirinkus sąrašą, dešinėje bus rodomos kortelės.\r\n\r\n" +
            "3. Kortelės peržiūra\r\n" +
            "- Pasirinkite kortelę.\r\n" +
            "- Dešinėje „Kortelės detalės“ matysite pavadinimą, terminą ir aprašymą.\r\n\r\n" +
            "4. Kortelių veiksmai\r\n" +
            "- Kurti: įveskite pavadinimą lauke „Naujos kortelės pavadinimas“ ir spauskite „Kurti kortelę“.\r\n" +
            "- Perkelti: pasirinkite kortelę, pasirinkite „Perkėlimo tikslinis sąrašas“, spauskite „Perkelti kortelę“.\r\n" +
            "- Archyvuoti: pasirinkite kortelę, spauskite „Archyvuoti kortelę“.\r\n\r\n" +
            "5. Importas / Eksportas\r\n" +
            "- „Eksportas“: išsaugo pasirinktą lentą į JSON failą.\r\n" +
            "- „Importas“: įkelia lentą iš JSON failo į Trello.\r\n\r\n" +
            "Importuojamo JSON pavyzdys (fragmentas):\r\n" +
            "{\r\n" +
            "  \"formatVersion\": \"1.0\",\r\n" +
            "  \"board\": {\r\n" +
            "    \"name\": \"Mano lenta\",\r\n" +
            "    \"lists\": [\r\n" +
            "      {\r\n" +
            "        \"name\": \"To Do\",\r\n" +
            "        \"isArchived\": false,\r\n" +
            "        \"cards\": [\r\n" +
            "          {\r\n" +
            "            \"name\": \"Pirma uzduotis\",\r\n" +
            "            \"desc\": \"Trumpas aprasymas\",\r\n" +
            "            \"due\": \"2026-03-01T12:00:00Z\",\r\n" +
            "            \"isArchived\": false,\r\n" +
            "            \"labels\": [\r\n" +
            "              { \"name\": \"Svarbu\", \"color\": \"red\" }\r\n" +
            "            ]\r\n" +
            "          }\r\n" +
            "        ]\r\n" +
            "      }\r\n" +
            "    ]\r\n" +
            "  }\r\n" +
            "}\r\n\r\n" +
            "6. Archyvavimas ir trynimas\r\n" +
            "- Archyvuoti = paslėpti, bet neištrinti.\r\n" +
            "- „Ištrinti lentą“ = negrįžtamai pašalinti lentą su visais sąrašais ir kortelėmis.\r\n\r\n" +
            "7. Naudingi patarimai\r\n" +
            "- Jei kažko nematote, įjunkite „Rodyti archyvuotus“.\r\n" +
            "- Būsenos pranešimus matysite apatinėje juostoje.\r\n" +
            "- Prieš trynimą visada rekomenduojama pasidaryti „Eksportą“.";
    }
}
