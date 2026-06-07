namespace TrelloDesktop;

public partial class Form1 : Form
{
    private readonly CredentialsStore _credentialsStore;
    private readonly BackupJsonService _backupJson;
    private readonly ContextMenuStrip _boardsMenu = new();
    private readonly ContextMenuStrip _listsMenu = new();
    private readonly ContextMenuStrip _cardsMenu = new();

    private TrelloClient? _trello;
    private BoardExportService? _boardExport;
    private BoardImportService? _boardImport;

    public Form1()
    {
        InitializeComponent();
        ApplyModernUi();
        panelTopBar.Resize += (_, _) => FitAndLayoutTopButtons();

        _credentialsStore = new CredentialsStore();
        _backupJson = new BackupJsonService();

        listBoxBoards.SelectedIndexChanged += listBoxBoards_SelectedIndexChanged;
        listBoxLists.SelectedIndexChanged += listBoxLists_SelectedIndexChanged;
        listBoxCards.SelectedIndexChanged += listBoxCards_SelectedIndexChanged;
        InitializeContextMenus();
        InitializeDragDrop();

        TryLoadSavedCredentials();
        ApplyAvailabilityState(isBusy: false);
    }

    private void ApplyModernUi()
    {
        ModernUi.StyleForm(this);
        ModernUi.TryEnableRoundedWindow(this);

        panelTopBar.BackColor = Color.FromArgb(245, 249, 255);

        ModernUi.StylePrimaryButton(btnLoadBoards);
        ModernUi.StyleSecondaryButton(btnExportBoardJson);
        ModernUi.StyleSecondaryButton(btnImportBoardJson);
        ModernUi.StyleSecondaryButton(btnSettings);
        ModernUi.StyleDangerButton(btnDeleteBoard);
        ModernUi.StyleSecondaryButton(btnInstructions);

        ModernUi.StylePrimaryButton(btnCreateBoard);
        ModernUi.StyleSecondaryButton(btnEditBoard);
        ModernUi.StyleDangerButton(btnDeleteBoardInline);
        ModernUi.StylePrimaryButton(btnCreateList);
        ModernUi.StyleSecondaryButton(btnEditList);
        ModernUi.StyleDangerButton(btnDeleteList);
        ModernUi.StylePrimaryButton(btnCreateCardQuick);
        ModernUi.StyleSecondaryButton(btnEditCard);
        ModernUi.StyleDangerButton(btnDeleteCard);

        ModernUi.StylePrimaryButton(btnCreateCard);
        ModernUi.StyleSecondaryButton(btnMoveCard);
        ModernUi.StyleDangerButton(btnArchiveCard);

        ModernUi.StyleCheckBox(chkIncludeArchivedBoards);
        ModernUi.StyleCheckBox(chkIncludeArchivedLists);
        ModernUi.StyleCheckBox(chkIncludeArchivedCards);

        ModernUi.StyleListBox(listBoxBoards);
        ModernUi.StyleListBox(listBoxLists);
        ModernUi.StyleListBox(listBoxCards);

        ModernUi.StyleTextBox(txtCardName);
        ModernUi.StyleTextBox(txtCardDue);
        ModernUi.StyleTextBox(txtCardDesc, multiline: true);
        ModernUi.StyleTextBox(txtNewCardName);
        ModernUi.StyleComboBox(comboMoveTargetList);

        ModernUi.StyleGroupBox(groupBoards);
        ModernUi.StyleGroupBox(groupLists);
        ModernUi.StyleGroupBox(groupCards);
        ModernUi.StyleGroupBox(groupCardDetails);
        ModernUi.StyleGroupBox(groupCardActions);
        ModernUi.StyleStatusStrip(statusStripMain, toolStripStatusLabelMain);
        toolStripStatusLabelMain.Spring = true;
        toolStripStatusLabelMain.TextAlign = ContentAlignment.MiddleLeft;

        lblAppTitle.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Regular, GraphicsUnit.Point);
        lblAppTitle.ForeColor = ModernUi.TextPrimary;

        lblCardName.ForeColor = ModernUi.TextMuted;
        lblCardDue.ForeColor = ModernUi.TextMuted;
        lblCardDesc.ForeColor = ModernUi.TextMuted;
        lblMoveTarget.ForeColor = ModernUi.TextMuted;
        lblMoveTargetHint.ForeColor = ModernUi.TextMuted;
        lblMoveTargetHint.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
        lblNewCardName.ForeColor = ModernUi.TextMuted;

        FitAndLayoutTopButtons();
        FitButtonRow(btnCreateBoard, btnEditBoard, btnDeleteBoardInline);
        FitButtonRow(btnCreateList, btnEditList, btnDeleteList);
        FitButtonRow(btnCreateCardQuick, btnEditCard, btnDeleteCard);
        FitButtonWidths(btnCreateCard, btnMoveCard, btnArchiveCard, btnInstructions, btnDeleteBoard);

        groupBoards.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
        groupLists.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
        groupCards.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
        groupCardDetails.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        groupCardActions.Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;

        listBoxBoards.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        listBoxLists.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        listBoxCards.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
    }

    private void FitAndLayoutTopButtons()
    {
        var workButtons = new[] { btnLoadBoards, btnExportBoardJson, btnImportBoardJson };
        var supportButtons = new[] { btnSettings, btnInstructions };
        var allButtons = workButtons.Concat(supportButtons).Append(btnDeleteBoard).ToArray();
        FitButtonWidths(allButtons);

        foreach (var button in allButtons)
        {
            button.Height = 36;
            button.Top = 20;
        }

        var x = Math.Max(274, lblAppTitle.Right + 24);

        const int tightSpacing = 8;
        const int groupSpacing = 18;

        foreach (var button in workButtons)
        {
            button.Left = x;
            x += button.Width + tightSpacing;
        }

        x += groupSpacing;

        foreach (var button in supportButtons)
        {
            button.Left = x;
            x += button.Width + tightSpacing;
        }

        var rightMargin = 16;
        btnDeleteBoard.Left = panelTopBar.ClientSize.Width - btnDeleteBoard.Width - rightMargin;
        if (btnDeleteBoard.Left <= x + groupSpacing)
        {
            btnDeleteBoard.Left = x + groupSpacing;
        }
    }

    private void FitButtonRow(Button first, Button second, Button third)
    {
        FitButtonWidths(first, second, third);
        var x = first.Left;
        const int spacing = 6;

        first.Left = x;
        second.Left = first.Right + spacing;
        third.Left = second.Right + spacing;
    }

    private static void FitButtonWidths(params Button[] buttons)
    {
        foreach (var button in buttons)
        {
            var measured = TextRenderer.MeasureText(button.Text, button.Font);
            var targetWidth = Math.Max(button.MinimumSize.Width, measured.Width + 26);
            button.Width = targetWidth;
        }
    }

    private void panelLogo_Paint(object? sender, PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        var rect = new Rectangle(0, 0, panelLogo.Width - 1, panelLogo.Height - 1);
        using var brush = new System.Drawing.Drawing2D.LinearGradientBrush(
            rect,
            Color.FromArgb(0, 120, 212),
            Color.FromArgb(26, 167, 236),
            45f);
        e.Graphics.FillEllipse(brush, rect);
        using var font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold, GraphicsUnit.Point);
        TextRenderer.DrawText(e.Graphics, "TD", font, rect, Color.White, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
    }

    private void InitializeContextMenus()
    {
        _boardsMenu.Items.Add("Nauja lenta", null, async (_, _) => await CreateBoardAsync());
        _boardsMenu.Items.Add("Pervadinti lenta", null, async (_, _) => await RenameBoardAsync());
        _boardsMenu.Items.Add("Istrinti lenta", null, async (_, _) => await btnDeleteBoardActionAsync());
        listBoxBoards.ContextMenuStrip = _boardsMenu;

        _listsMenu.Items.Add("Naujas sarasas", null, async (_, _) => await CreateListAsync());
        _listsMenu.Items.Add("Pervadinti sarasa", null, async (_, _) => await RenameListAsync());
        _listsMenu.Items.Add("Istrinti sarasa", null, async (_, _) => await DeleteListAsync());
        listBoxLists.ContextMenuStrip = _listsMenu;

        _cardsMenu.Items.Add("Pervadinti kortele", null, async (_, _) => await RenameCardAsync());
        _cardsMenu.Items.Add("Istrinti kortele", null, async (_, _) => await DeleteCardAsync());
        _cardsMenu.Items.Add("Archyvuoti kortele", null, async (_, _) => await ArchiveSelectedCardAsync());
        listBoxCards.ContextMenuStrip = _cardsMenu;
    }

    private void InitializeDragDrop()
    {
        listBoxCards.MouseDown += listBoxCards_MouseDown;
        listBoxLists.AllowDrop = true;
        listBoxLists.DragEnter += listBoxLists_DragEnter;
        listBoxLists.DragOver += listBoxLists_DragOver;
        listBoxLists.DragDrop += listBoxLists_DragDrop;
    }

    private void btnSettings_Click(object? sender, EventArgs e)
    {
        _credentialsStore.TryLoad(out var existingCredentials);
        using var form = new SettingsForm(existingCredentials);
        if (form.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        if (form.ClearRequested)
        {
            _credentialsStore.Clear();
            ClearClientConfiguration();
            SetStatus("Išsaugoti prisijungimo duomenys pašalinti.");
            ApplyAvailabilityState(isBusy: false);
            return;
        }

        var credentials = new AppCredentials
        {
            ApiKey = form.ApiKey,
            Token = form.Token
        };

        _credentialsStore.Save(credentials);
        ConfigureClient(credentials);
        SetStatus("Prisijungimo duomenys išsaugoti saugiai.");
        ApplyAvailabilityState(isBusy: false);
    }

    private async void btnLoadBoards_Click(object? sender, EventArgs e)
    {
        if (!EnsureConfigured())
        {
            return;
        }

        await ExecuteUiActionAsync(LoadBoardsAsync, "Lentos įkeltos.");
    }

    private async void listBoxBoards_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (listBoxBoards.SelectedItem is not TrelloBoard selectedBoard || string.IsNullOrWhiteSpace(selectedBoard.Id))
        {
            return;
        }

        if (!EnsureConfigured())
        {
            return;
        }

        await ExecuteUiActionAsync(async () =>
        {
            await LoadListsAsync(selectedBoard.Id);
            SetStatus($"Pasirinkta lenta: {selectedBoard.Name}");
        });
    }

    private async void listBoxLists_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (listBoxLists.SelectedItem is not TrelloList selectedList || string.IsNullOrWhiteSpace(selectedList.Id))
        {
            return;
        }

        if (!EnsureConfigured())
        {
            return;
        }

        await ExecuteUiActionAsync(async () =>
        {
            await LoadCardsAsync(selectedList.Id);
            SetStatus($"Pasirinktas sąrašas: {selectedList.Name}");
        });
    }

    private void listBoxCards_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (listBoxCards.SelectedItem is not TrelloCard card)
        {
            ClearCardDetails();
            return;
        }

        txtCardName.Text = card.Name;
        txtCardDue.Text = card.Due?.LocalDateTime.ToString("yyyy-MM-dd HH:mm") ?? "-";
        txtCardDesc.Text = string.IsNullOrWhiteSpace(card.Desc) ? "(Aprašymo nėra)" : card.Desc;
    }

    private async void chkIncludeArchivedBoards_CheckedChanged(object? sender, EventArgs e)
    {
        if (!EnsureConfigured())
        {
            return;
        }

        await ExecuteUiActionAsync(LoadBoardsAsync);
    }

    private async void chkIncludeArchivedLists_CheckedChanged(object? sender, EventArgs e)
    {
        if (listBoxBoards.SelectedItem is not TrelloBoard board || string.IsNullOrWhiteSpace(board.Id) || !EnsureConfigured())
        {
            return;
        }

        await ExecuteUiActionAsync(() => LoadListsAsync(board.Id));
    }

    private async void chkIncludeArchivedCards_CheckedChanged(object? sender, EventArgs e)
    {
        if (listBoxLists.SelectedItem is not TrelloList list || string.IsNullOrWhiteSpace(list.Id) || !EnsureConfigured())
        {
            return;
        }

        await ExecuteUiActionAsync(() => LoadCardsAsync(list.Id));
    }

    private async void btnCreateCard_Click(object? sender, EventArgs e)
    {
        if (!EnsureConfigured())
        {
            return;
        }

        if (listBoxLists.SelectedItem is not TrelloList selectedList || string.IsNullOrWhiteSpace(selectedList.Id))
        {
            MessageBox.Show("Pirmiausia pasirinkite sąrašą.", "Kurti kortelę", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var cardName = txtNewCardName.Text.Trim();
        if (string.IsNullOrWhiteSpace(cardName))
        {
            MessageBox.Show("Įveskite kortelės pavadinimą.", "Kurti kortelę", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        await ExecuteUiActionAsync(async () =>
        {
            await _trello!.CreateCardAsync(selectedList.Id, new CardBackupDto { Name = cardName });
            txtNewCardName.Clear();
            await LoadCardsAsync(selectedList.Id);
            SetStatus($"Kortelė sukurta: {cardName}");
        });
    }

    private async void btnMoveCard_Click(object? sender, EventArgs e)
    {
        if (!EnsureConfigured())
        {
            return;
        }

        if (listBoxCards.SelectedItem is not TrelloCard selectedCard || string.IsNullOrWhiteSpace(selectedCard.Id))
        {
            MessageBox.Show("Pirmiausia pasirinkite kortelę.", "Perkelti kortelę", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        if (comboMoveTargetList.SelectedItem is not TrelloList targetList || string.IsNullOrWhiteSpace(targetList.Id))
        {
            MessageBox.Show("Pasirinkite tikslinį sąrašą.", "Perkelti kortelę", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        if (listBoxLists.SelectedItem is TrelloList currentList && currentList.Id == targetList.Id)
        {
            MessageBox.Show("Kortelė jau yra šiame sąraše.", "Perkelti kortelę", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        await ExecuteUiActionAsync(async () =>
        {
            await _trello!.MoveCardToListAsync(selectedCard.Id, targetList.Id);

            if (listBoxLists.SelectedItem is TrelloList activeList)
            {
                await LoadCardsAsync(activeList.Id);
            }

            SetStatus($"Kortelė perkelta į: {targetList.Name}");
        });
    }

    private async void btnArchiveCard_Click(object? sender, EventArgs e)
    {
        if (!EnsureConfigured())
        {
            return;
        }

        if (listBoxCards.SelectedItem is not TrelloCard selectedCard || string.IsNullOrWhiteSpace(selectedCard.Id))
        {
            MessageBox.Show("Pirmiausia pasirinkite kortelę.", "Archyvuoti kortelę", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        if (MessageBox.Show($"Ar tikrai archyvuoti kortele „{selectedCard.Name}“?", "Patvirtinimas", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
        {
            return;
        }

        await ExecuteUiActionAsync(async () =>
        {
            await _trello!.ArchiveCardAsync(selectedCard.Id);
            if (listBoxLists.SelectedItem is TrelloList selectedList)
            {
                await LoadCardsAsync(selectedList.Id);
            }

            SetStatus($"Kortelė archyvuota: {selectedCard.Name}");
        });
    }

    private async void btnExportBoardJson_Click(object? sender, EventArgs e)
    {
        if (!EnsureConfigured())
        {
            return;
        }

        if (listBoxBoards.SelectedItem is not TrelloBoard selectedBoard || string.IsNullOrWhiteSpace(selectedBoard.Id))
        {
            MessageBox.Show("Pirmiausia pasirinkite lentą.", "Eksportas", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var saveDialog = new SaveFileDialog
        {
            Filter = "JSON files (*.json)|*.json|All files (*.*)|*.*",
            FileName = $"{SanitizeFileName(selectedBoard.Name)}.json",
            Title = "Eksportuoti lentos kopiją"
        };

        if (saveDialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        await ExecuteUiActionAsync(async () =>
        {
            var backup = await _boardExport!.ExportBoardAsync(selectedBoard.Id);
            var json = _backupJson.Serialize(backup);
            await File.WriteAllTextAsync(saveDialog.FileName, json);

            SetStatus($"Eksportuota: {saveDialog.FileName}");
            MessageBox.Show($"Lenta eksportuota į:\n{saveDialog.FileName}", "Eksportas", MessageBoxButtons.OK, MessageBoxIcon.Information);
        });
    }

    private async void btnImportBoardJson_Click(object? sender, EventArgs e)
    {
        if (!EnsureConfigured())
        {
            return;
        }

        using var openDialog = new OpenFileDialog
        {
            Filter = "JSON files (*.json)|*.json|All files (*.*)|*.*",
            Title = "Importuoti lentos kopiją"
        };

        if (openDialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        await ExecuteUiActionAsync(async () =>
        {
            var json = await File.ReadAllTextAsync(openDialog.FileName);
            var (backup, validationReport) = _backupJson.DeserializeAndValidate(json);

            if (backup is null)
            {
                MessageBox.Show(BuildIssueSummary(validationReport.Issues), "Importas", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (validationReport.Issues.Any(static issue => issue.Code is ImportErrorCode.InvalidJson or ImportErrorCode.UnsupportedVersion or ImportErrorCode.ValidationError))
            {
                MessageBox.Show(BuildIssueSummary(validationReport.Issues), "Importas", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var importReport = await _boardImport!.ImportAsNewBoardAsync(backup);
            await LoadBoardsAsync();
            SetStatus($"Importuota lenta: {backup.Board.Name}");

            var summary = $"Importuota lenta „{backup.Board.Name}“.\n" +
                          $"Sukurta sąrašų: {importReport.ListsCreated}\n" +
                          $"Sukurta kortelių: {importReport.CardsCreated}\n" +
                          $"Archyvuota sąrašų: {importReport.ListsArchived}\n" +
                          $"Archyvuota kortelių: {importReport.CardsArchived}";

            if (importReport.Issues.Count > 0)
            {
                summary += "\n\nPastabos:\n" + BuildIssueSummary(importReport.Issues);
            }

            MessageBox.Show(summary, "Importas", MessageBoxButtons.OK, MessageBoxIcon.Information);
        });
    }

    private async void btnDeleteBoard_Click(object? sender, EventArgs e)
    {
        await btnDeleteBoardActionAsync();
    }

    private async Task btnDeleteBoardActionAsync()
    {
        if (!EnsureConfigured())
        {
            return;
        }

        if (listBoxBoards.SelectedItem is not TrelloBoard selectedBoard || string.IsNullOrWhiteSpace(selectedBoard.Id))
        {
            MessageBox.Show("Pirmiausia pasirinkite lenta.", "Lentos salinimas", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var warning = $"Ar tikrai norite negriztamai istrinti lenta „{selectedBoard.Name}“?\n\n" +
                      "Bus istrinti visi sarasai ir korteles.";

        if (MessageBox.Show(warning, "Patvirtinimas", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
        {
            return;
        }

        await ExecuteUiActionAsync(async () =>
        {
            await _trello!.DeleteBoardAsync(selectedBoard.Id);
            await LoadBoardsAsync();
            SetStatus($"Lenta istrinta: {selectedBoard.Name}");
            ShowInfo("Lenta sekmingai istrinta.");
        });
    }

    private void btnInstructions_Click(object? sender, EventArgs e)
    {
        using var form = new InstructionForm();
        form.ShowDialog(this);
    }

    private async void btnCreateBoard_Click(object? sender, EventArgs e) => await CreateBoardAsync();
    private async void btnEditBoard_Click(object? sender, EventArgs e) => await RenameBoardAsync();
    private async void btnCreateList_Click(object? sender, EventArgs e) => await CreateListAsync();
    private async void btnEditList_Click(object? sender, EventArgs e) => await RenameListAsync();
    private async void btnDeleteList_Click(object? sender, EventArgs e) => await DeleteListAsync();
    private async void btnCreateCardQuick_Click(object? sender, EventArgs e) => await CreateCardFromPromptAsync();
    private async void btnEditCard_Click(object? sender, EventArgs e) => await RenameCardAsync();
    private async void btnDeleteCard_Click(object? sender, EventArgs e) => await DeleteCardAsync();

    private async Task CreateBoardAsync()
    {
        if (!EnsureConfigured())
        {
            return;
        }

        var boardName = PromptForText("Nauja lenta", "Iveskite lentos pavadinima:");
        if (string.IsNullOrWhiteSpace(boardName))
        {
            return;
        }

        await ExecuteUiActionAsync(async () =>
        {
            await _trello!.CreateBoardAsync(boardName, null);
            await LoadBoardsAsync();
            SetStatus($"Lenta sukurta: {boardName}");
            ShowInfo("Lenta sekmingai sukurta.");
        });
    }

    private async Task RenameBoardAsync()
    {
        if (!EnsureConfigured() || listBoxBoards.SelectedItem is not TrelloBoard board || string.IsNullOrWhiteSpace(board.Id))
        {
            return;
        }

        var newName = PromptForText("Pervadinti lenta", "Naujas lentos pavadinimas:", board.Name);
        if (string.IsNullOrWhiteSpace(newName) || string.Equals(newName, board.Name, StringComparison.Ordinal))
        {
            return;
        }

        await ExecuteUiActionAsync(async () =>
        {
            await _trello!.UpdateBoardNameAsync(board.Id, newName);
            await LoadBoardsAsync();
            SetStatus($"Lenta pervadinta i: {newName}");
            ShowInfo("Lenta sekmingai pervadinta.");
        });
    }

    private async Task CreateListAsync()
    {
        if (!EnsureConfigured() || listBoxBoards.SelectedItem is not TrelloBoard board || string.IsNullOrWhiteSpace(board.Id))
        {
            MessageBox.Show("Pirmiausia pasirinkite lenta.", "Naujas sarasas", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var listName = PromptForText("Naujas sarasas", "Iveskite saraso pavadinima:");
        if (string.IsNullOrWhiteSpace(listName))
        {
            return;
        }

        await ExecuteUiActionAsync(async () =>
        {
            await _trello!.CreateListAsync(board.Id, listName, null);
            await LoadListsAsync(board.Id);
            SetStatus($"Sarasas sukurtas: {listName}");
            ShowInfo("Sarasas sekmingai sukurtas.");
        });
    }

    private async Task CreateCardFromPromptAsync()
    {
        if (!EnsureConfigured())
        {
            return;
        }

        if (listBoxLists.SelectedItem is not TrelloList selectedList || string.IsNullOrWhiteSpace(selectedList.Id))
        {
            MessageBox.Show("Pirmiausia pasirinkite sarasa.", "Kurti kortele", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var cardName = PromptForText("Nauja kortele", "Iveskite korteles pavadinima:");
        if (string.IsNullOrWhiteSpace(cardName))
        {
            return;
        }

        await ExecuteUiActionAsync(async () =>
        {
            await _trello!.CreateCardAsync(selectedList.Id, new CardBackupDto { Name = cardName });
            await LoadCardsAsync(selectedList.Id);
            SetStatus($"Kortele sukurta: {cardName}");
            ShowInfo("Kortele sekmingai sukurta.");
        });
    }

    private async Task RenameListAsync()
    {
        if (!EnsureConfigured() || listBoxLists.SelectedItem is not TrelloList list || string.IsNullOrWhiteSpace(list.Id))
        {
            return;
        }

        var newName = PromptForText("Pervadinti sarasa", "Naujas saraso pavadinimas:", list.Name);
        if (string.IsNullOrWhiteSpace(newName) || string.Equals(newName, list.Name, StringComparison.Ordinal))
        {
            return;
        }

        await ExecuteUiActionAsync(async () =>
        {
            await _trello!.UpdateListNameAsync(list.Id, newName);
            if (listBoxBoards.SelectedItem is TrelloBoard board)
            {
                await LoadListsAsync(board.Id);
            }
            SetStatus($"Sarasas pervadintas i: {newName}");
            ShowInfo("Sarasas sekmingai pervadintas.");
        });
    }

    private async Task DeleteListAsync()
    {
        if (!EnsureConfigured() || listBoxLists.SelectedItem is not TrelloList list || string.IsNullOrWhiteSpace(list.Id))
        {
            return;
        }

        if (MessageBox.Show($"Ar istrinti sarasa „{list.Name}“?", "Patvirtinimas", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
        {
            return;
        }

        await ExecuteUiActionAsync(async () =>
        {
            await _trello!.DeleteListAsync(list.Id);
            if (listBoxBoards.SelectedItem is TrelloBoard board)
            {
                await LoadListsAsync(board.Id);
            }
            SetStatus($"Sarasas istrintas: {list.Name}");
            ShowInfo("Sarasas sekmingai istrintas.");
        });
    }

    private async Task RenameCardAsync()
    {
        if (!EnsureConfigured() || listBoxCards.SelectedItem is not TrelloCard card || string.IsNullOrWhiteSpace(card.Id))
        {
            return;
        }

        var newName = PromptForText("Pervadinti kortele", "Naujas korteles pavadinimas:", card.Name);
        if (string.IsNullOrWhiteSpace(newName) || string.Equals(newName, card.Name, StringComparison.Ordinal))
        {
            return;
        }

        await ExecuteUiActionAsync(async () =>
        {
            await _trello!.UpdateCardNameAsync(card.Id, newName);
            if (listBoxLists.SelectedItem is TrelloList list)
            {
                await LoadCardsAsync(list.Id);
            }
            SetStatus($"Kortele pervadinta i: {newName}");
            ShowInfo("Kortele sekmingai pervadinta.");
        });
    }

    private async Task DeleteCardAsync()
    {
        if (!EnsureConfigured() || listBoxCards.SelectedItem is not TrelloCard card || string.IsNullOrWhiteSpace(card.Id))
        {
            return;
        }

        if (MessageBox.Show($"Ar istrinti kortele „{card.Name}“?", "Patvirtinimas", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
        {
            return;
        }

        await ExecuteUiActionAsync(async () =>
        {
            await _trello!.DeleteCardAsync(card.Id);
            if (listBoxLists.SelectedItem is TrelloList list)
            {
                await LoadCardsAsync(list.Id);
            }
            SetStatus($"Kortele istrinta: {card.Name}");
            ShowInfo("Kortele sekmingai istrinta.");
        });
    }

    private async Task ArchiveSelectedCardAsync()
    {
        if (!EnsureConfigured() || listBoxCards.SelectedItem is not TrelloCard selectedCard || string.IsNullOrWhiteSpace(selectedCard.Id))
        {
            return;
        }

        if (MessageBox.Show($"Ar tikrai archyvuoti kortele „{selectedCard.Name}“?", "Patvirtinimas", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
        {
            return;
        }

        await ExecuteUiActionAsync(async () =>
        {
            await _trello!.ArchiveCardAsync(selectedCard.Id);
            if (listBoxLists.SelectedItem is TrelloList selectedList)
            {
                await LoadCardsAsync(selectedList.Id);
            }

            SetStatus($"Kortele archyvuota: {selectedCard.Name}");
            ShowInfo("Kortele sekmingai archyvuota.");
        });
    }

    private void listBoxCards_MouseDown(object? sender, MouseEventArgs e)
    {
        var index = listBoxCards.IndexFromPoint(e.Location);
        if (index == ListBox.NoMatches)
        {
            return;
        }

        if (listBoxCards.Items[index] is TrelloCard card)
        {
            listBoxCards.SelectedIndex = index;
            listBoxCards.DoDragDrop(card, DragDropEffects.Move);
        }
    }

    private void listBoxLists_DragEnter(object? sender, DragEventArgs e)
    {
        e.Effect = e.Data?.GetDataPresent(typeof(TrelloCard)) == true ? DragDropEffects.Move : DragDropEffects.None;
    }

    private void listBoxLists_DragOver(object? sender, DragEventArgs e)
    {
        if (e.Data?.GetDataPresent(typeof(TrelloCard)) != true)
        {
            e.Effect = DragDropEffects.None;
            return;
        }

        var point = listBoxLists.PointToClient(new Point(e.X, e.Y));
        var index = listBoxLists.IndexFromPoint(point);
        if (index != ListBox.NoMatches)
        {
            listBoxLists.SelectedIndex = index;
            e.Effect = DragDropEffects.Move;
        }
        else
        {
            e.Effect = DragDropEffects.None;
        }
    }

    private async void listBoxLists_DragDrop(object? sender, DragEventArgs e)
    {
        if (!EnsureConfigured() || e.Data?.GetDataPresent(typeof(TrelloCard)) != true)
        {
            return;
        }

        var card = e.Data.GetData(typeof(TrelloCard)) as TrelloCard;
        if (card is null || string.IsNullOrWhiteSpace(card.Id))
        {
            return;
        }

        var point = listBoxLists.PointToClient(new Point(e.X, e.Y));
        var index = listBoxLists.IndexFromPoint(point);
        if (index == ListBox.NoMatches || listBoxLists.Items[index] is not TrelloList targetList || string.IsNullOrWhiteSpace(targetList.Id))
        {
            return;
        }

        await ExecuteUiActionAsync(async () =>
        {
            await _trello!.MoveCardToListAsync(card.Id, targetList.Id);
            if (listBoxLists.SelectedItem is TrelloList activeList)
            {
                await LoadCardsAsync(activeList.Id);
            }
            SetStatus($"Kortele perkelta i sarasa: {targetList.Name}");
            ShowInfo("Kortele sekmingai perkelta (drag&drop).");
        });
    }

    private async Task LoadBoardsAsync()
    {
        if (_trello is null)
        {
            return;
        }

        listBoxBoards.Items.Clear();
        listBoxLists.Items.Clear();
        listBoxCards.Items.Clear();
        comboMoveTargetList.Items.Clear();
        ClearCardDetails();

        var boards = await _trello.GetBoardsAsync(chkIncludeArchivedBoards.Checked);
        foreach (var board in boards.EnumerateArray())
        {
            listBoxBoards.Items.Add(new TrelloBoard
            {
                Id = board.GetProperty("id").GetString() ?? string.Empty,
                Name = board.GetProperty("name").GetString() ?? string.Empty,
                IsArchived = board.TryGetProperty("closed", out var closed) && closed.ValueKind == System.Text.Json.JsonValueKind.True
            });
        }
    }

    private async Task LoadListsAsync(string boardId)
    {
        if (_trello is null)
        {
            return;
        }

        listBoxLists.Items.Clear();
        listBoxCards.Items.Clear();
        comboMoveTargetList.Items.Clear();
        ClearCardDetails();

        var lists = await _trello.GetListsAsync(boardId, chkIncludeArchivedLists.Checked);
        foreach (var list in lists.EnumerateArray())
        {
            var listItem = new TrelloList
            {
                Id = list.GetProperty("id").GetString() ?? string.Empty,
                Name = list.GetProperty("name").GetString() ?? string.Empty,
                IsArchived = list.TryGetProperty("closed", out var closed) && closed.ValueKind == System.Text.Json.JsonValueKind.True
            };

            listBoxLists.Items.Add(listItem);
            comboMoveTargetList.Items.Add(listItem);
        }
    }

    private async Task LoadCardsAsync(string listId)
    {
        if (_trello is null)
        {
            return;
        }

        listBoxCards.Items.Clear();
        ClearCardDetails();

        var cards = await _trello.GetCardsAsync(listId, chkIncludeArchivedCards.Checked);
        foreach (var card in cards.EnumerateArray())
        {
            listBoxCards.Items.Add(new TrelloCard
            {
                Id = card.GetProperty("id").GetString() ?? string.Empty,
                Name = card.GetProperty("name").GetString() ?? string.Empty,
                Desc = card.GetProperty("desc").GetString() ?? string.Empty,
                Due = TryGetDue(card),
                IsArchived = card.TryGetProperty("closed", out var closed) && closed.ValueKind == System.Text.Json.JsonValueKind.True
            });
        }
    }

    private async Task ExecuteUiActionAsync(Func<Task> action, string? successStatus = null)
    {
        try
        {
            ApplyAvailabilityState(isBusy: true);
            await action();
            if (!string.IsNullOrWhiteSpace(successStatus))
            {
                SetStatus(successStatus);
            }
        }
        catch (Exception ex)
        {
            SetStatus("Veiksmas nepavyko.");
            MessageBox.Show(ex.Message, "Klaida", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            ApplyAvailabilityState(isBusy: false);
        }
    }

    private void TryLoadSavedCredentials()
    {
        if (_credentialsStore.TryLoad(out var credentials) && credentials is not null)
        {
            ConfigureClient(credentials);
            SetStatus("Prisijungimo duomenys įkelti.");
            return;
        }

        SetStatus("Nustatymuose suveskite API raktą ir žetoną.");
    }

    private void ConfigureClient(AppCredentials credentials)
    {
        _trello = new TrelloClient(credentials.ApiKey, credentials.Token);
        _boardExport = new BoardExportService(_trello);
        _boardImport = new BoardImportService(_trello);
    }

    private void ClearClientConfiguration()
    {
        _trello = null;
        _boardExport = null;
        _boardImport = null;
        listBoxBoards.Items.Clear();
        listBoxLists.Items.Clear();
        listBoxCards.Items.Clear();
        comboMoveTargetList.Items.Clear();
        txtNewCardName.Clear();
        ClearCardDetails();
    }

    private bool EnsureConfigured()
    {
        if (_trello is not null && _boardExport is not null && _boardImport is not null)
        {
            return true;
        }

        MessageBox.Show("Pirmiausia atverkite nustatymus ir išsaugokite Trello API raktą bei žetoną.", "Reikalingi nustatymai", MessageBoxButtons.OK, MessageBoxIcon.Information);
        return false;
    }

    private void ApplyAvailabilityState(bool isBusy)
    {
        var configured = _trello is not null;

        btnSettings.Enabled = !isBusy;
        btnInstructions.Enabled = !isBusy;
        btnDeleteBoard.Enabled = configured && !isBusy;
        btnCreateBoard.Enabled = configured && !isBusy;
        btnEditBoard.Enabled = configured && !isBusy;
        btnDeleteBoardInline.Enabled = configured && !isBusy;
        btnCreateList.Enabled = configured && !isBusy;
        btnEditList.Enabled = configured && !isBusy;
        btnDeleteList.Enabled = configured && !isBusy;
        btnCreateCardQuick.Enabled = configured && !isBusy;
        btnEditCard.Enabled = configured && !isBusy;
        btnDeleteCard.Enabled = configured && !isBusy;
        btnLoadBoards.Enabled = configured && !isBusy;
        btnExportBoardJson.Enabled = configured && !isBusy;
        btnImportBoardJson.Enabled = configured && !isBusy;
        btnCreateCard.Enabled = configured && !isBusy;
        btnMoveCard.Enabled = configured && !isBusy;
        btnArchiveCard.Enabled = configured && !isBusy;
        chkIncludeArchivedBoards.Enabled = configured && !isBusy;
        chkIncludeArchivedLists.Enabled = configured && !isBusy;
        chkIncludeArchivedCards.Enabled = configured && !isBusy;

        Cursor = isBusy ? Cursors.WaitCursor : Cursors.Default;
    }

    private void SetStatus(string message)
    {
        toolStripStatusLabelMain.Text = message;
    }

    private void ShowInfo(string message)
    {
        MessageBox.Show(message, "Informacija", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void ClearCardDetails()
    {
        txtCardName.Clear();
        txtCardDue.Clear();
        txtCardDesc.Clear();
    }

    private static DateTimeOffset? TryGetDue(System.Text.Json.JsonElement card)
    {
        if (!card.TryGetProperty("due", out var due) || due.ValueKind is System.Text.Json.JsonValueKind.Null or not System.Text.Json.JsonValueKind.String)
        {
            return null;
        }

        return DateTimeOffset.TryParse(due.GetString(), out var parsed) ? parsed : null;
    }

    private static string BuildIssueSummary(IEnumerable<ImportIssueDto> issues)
    {
        var lines = issues.Select(issue =>
        {
            var path = string.IsNullOrWhiteSpace(issue.Path) ? string.Empty : $" ({issue.Path})";
            return $"- [{issue.Code}] {issue.Message}{path}";
        });

        return string.Join(Environment.NewLine, lines);
    }

    private static string SanitizeFileName(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return "trello-board-backup";
        }

        var invalid = Path.GetInvalidFileNameChars();
        var cleaned = new string(value.Select(ch => invalid.Contains(ch) ? '_' : ch).ToArray()).Trim();
        return string.IsNullOrWhiteSpace(cleaned) ? "trello-board-backup" : cleaned;
    }

    private string? PromptForText(string title, string label, string initialValue = "")
    {
        using var prompt = new Form
        {
            Width = 520,
            Height = 190,
            FormBorderStyle = FormBorderStyle.FixedDialog,
            StartPosition = FormStartPosition.CenterParent,
            Text = title,
            MinimizeBox = false,
            MaximizeBox = false
        };

        ModernUi.StyleForm(prompt);
        ModernUi.TryEnableRoundedWindow(prompt);

        var lbl = new Label
        {
            Left = 12,
            Top = 14,
            Width = 480,
            Text = label,
            ForeColor = ModernUi.TextMuted
        };

        var input = new TextBox
        {
            Left = 12,
            Top = 42,
            Width = 480,
            Text = initialValue
        };
        ModernUi.StyleTextBox(input);

        var ok = new Button
        {
            Text = "Gerai",
            Left = 292,
            Width = 96,
            Top = 86
        };
        ModernUi.StylePrimaryButton(ok);
        ok.DialogResult = DialogResult.OK;

        var cancel = new Button
        {
            Text = "Atsaukti",
            Left = 396,
            Width = 96,
            Top = 86
        };
        ModernUi.StyleSecondaryButton(cancel);
        cancel.DialogResult = DialogResult.Cancel;

        prompt.AcceptButton = ok;
        prompt.CancelButton = cancel;
        prompt.Controls.Add(lbl);
        prompt.Controls.Add(input);
        prompt.Controls.Add(ok);
        prompt.Controls.Add(cancel);

        if (prompt.ShowDialog(this) == DialogResult.OK)
        {
            return input.Text.Trim();
        }

        return null;
    }
}
