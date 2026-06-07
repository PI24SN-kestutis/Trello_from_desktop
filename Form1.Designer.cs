namespace TrelloDesktop;

partial class Form1
{
    private System.ComponentModel.IContainer components = null;

    private System.Windows.Forms.Panel panelTopBar;
    private System.Windows.Forms.Panel panelLogo;
    private System.Windows.Forms.Label lblAppTitle;
    private System.Windows.Forms.Button btnLoadBoards;
    private System.Windows.Forms.Button btnExportBoardJson;
    private System.Windows.Forms.Button btnImportBoardJson;
    private System.Windows.Forms.Button btnSettings;
    private System.Windows.Forms.Button btnInstructions;
    private System.Windows.Forms.Button btnDeleteBoard;

    private System.Windows.Forms.GroupBox groupBoards;
    private System.Windows.Forms.CheckBox chkIncludeArchivedBoards;
    private System.Windows.Forms.Button btnCreateBoard;
    private System.Windows.Forms.Button btnEditBoard;
    private System.Windows.Forms.Button btnDeleteBoardInline;
    private System.Windows.Forms.ListBox listBoxBoards;

    private System.Windows.Forms.GroupBox groupLists;
    private System.Windows.Forms.CheckBox chkIncludeArchivedLists;
    private System.Windows.Forms.Button btnCreateList;
    private System.Windows.Forms.Button btnEditList;
    private System.Windows.Forms.Button btnDeleteList;
    private System.Windows.Forms.ListBox listBoxLists;

    private System.Windows.Forms.GroupBox groupCards;
    private System.Windows.Forms.CheckBox chkIncludeArchivedCards;
    private System.Windows.Forms.Button btnCreateCardQuick;
    private System.Windows.Forms.Button btnEditCard;
    private System.Windows.Forms.Button btnDeleteCard;
    private System.Windows.Forms.ListBox listBoxCards;

    private System.Windows.Forms.GroupBox groupCardDetails;
    private System.Windows.Forms.TextBox txtCardName;
    private System.Windows.Forms.TextBox txtCardDue;
    private System.Windows.Forms.TextBox txtCardDesc;
    private System.Windows.Forms.Label lblCardName;
    private System.Windows.Forms.Label lblCardDue;
    private System.Windows.Forms.Label lblCardDesc;

    private System.Windows.Forms.GroupBox groupCardActions;
    private System.Windows.Forms.TextBox txtNewCardName;
    private System.Windows.Forms.Label lblNewCardName;
    private System.Windows.Forms.Button btnCreateCard;
    private System.Windows.Forms.ComboBox comboMoveTargetList;
    private System.Windows.Forms.Label lblMoveTarget;
    private System.Windows.Forms.Label lblMoveTargetHint;
    private System.Windows.Forms.Button btnMoveCard;
    private System.Windows.Forms.Button btnArchiveCard;

    private System.Windows.Forms.StatusStrip statusStripMain;
    private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabelMain;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }

        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        this.panelTopBar = new System.Windows.Forms.Panel();
        this.panelLogo = new System.Windows.Forms.Panel();
        this.lblAppTitle = new System.Windows.Forms.Label();
        this.btnLoadBoards = new System.Windows.Forms.Button();
        this.btnExportBoardJson = new System.Windows.Forms.Button();
        this.btnImportBoardJson = new System.Windows.Forms.Button();
        this.btnSettings = new System.Windows.Forms.Button();
        this.btnInstructions = new System.Windows.Forms.Button();
        this.btnDeleteBoard = new System.Windows.Forms.Button();
        this.groupBoards = new System.Windows.Forms.GroupBox();
        this.chkIncludeArchivedBoards = new System.Windows.Forms.CheckBox();
        this.btnCreateBoard = new System.Windows.Forms.Button();
        this.btnEditBoard = new System.Windows.Forms.Button();
        this.btnDeleteBoardInline = new System.Windows.Forms.Button();
        this.listBoxBoards = new System.Windows.Forms.ListBox();
        this.groupLists = new System.Windows.Forms.GroupBox();
        this.chkIncludeArchivedLists = new System.Windows.Forms.CheckBox();
        this.btnCreateList = new System.Windows.Forms.Button();
        this.btnEditList = new System.Windows.Forms.Button();
        this.btnDeleteList = new System.Windows.Forms.Button();
        this.listBoxLists = new System.Windows.Forms.ListBox();
        this.groupCards = new System.Windows.Forms.GroupBox();
        this.chkIncludeArchivedCards = new System.Windows.Forms.CheckBox();
        this.btnCreateCardQuick = new System.Windows.Forms.Button();
        this.btnEditCard = new System.Windows.Forms.Button();
        this.btnDeleteCard = new System.Windows.Forms.Button();
        this.listBoxCards = new System.Windows.Forms.ListBox();
        this.groupCardDetails = new System.Windows.Forms.GroupBox();
        this.lblCardName = new System.Windows.Forms.Label();
        this.txtCardName = new System.Windows.Forms.TextBox();
        this.lblCardDue = new System.Windows.Forms.Label();
        this.txtCardDue = new System.Windows.Forms.TextBox();
        this.lblCardDesc = new System.Windows.Forms.Label();
        this.txtCardDesc = new System.Windows.Forms.TextBox();
        this.groupCardActions = new System.Windows.Forms.GroupBox();
        this.lblNewCardName = new System.Windows.Forms.Label();
        this.txtNewCardName = new System.Windows.Forms.TextBox();
        this.btnCreateCard = new System.Windows.Forms.Button();
        this.lblMoveTarget = new System.Windows.Forms.Label();
        this.comboMoveTargetList = new System.Windows.Forms.ComboBox();
        this.lblMoveTargetHint = new System.Windows.Forms.Label();
        this.btnMoveCard = new System.Windows.Forms.Button();
        this.btnArchiveCard = new System.Windows.Forms.Button();
        this.statusStripMain = new System.Windows.Forms.StatusStrip();
        this.toolStripStatusLabelMain = new System.Windows.Forms.ToolStripStatusLabel();
        this.panelTopBar.SuspendLayout();
        this.groupBoards.SuspendLayout();
        this.groupLists.SuspendLayout();
        this.groupCards.SuspendLayout();
        this.groupCardDetails.SuspendLayout();
        this.groupCardActions.SuspendLayout();
        this.statusStripMain.SuspendLayout();
        this.SuspendLayout();
        // 
        // panelTopBar
        // 
        this.panelTopBar.Controls.Add(this.panelLogo);
        this.panelTopBar.Controls.Add(this.lblAppTitle);
        this.panelTopBar.Controls.Add(this.btnLoadBoards);
        this.panelTopBar.Controls.Add(this.btnExportBoardJson);
        this.panelTopBar.Controls.Add(this.btnImportBoardJson);
        this.panelTopBar.Controls.Add(this.btnSettings);
        this.panelTopBar.Controls.Add(this.btnInstructions);
        this.panelTopBar.Controls.Add(this.btnDeleteBoard);
        this.panelTopBar.Dock = System.Windows.Forms.DockStyle.Top;
        this.panelTopBar.Location = new System.Drawing.Point(0, 0);
        this.panelTopBar.Name = "panelTopBar";
        this.panelTopBar.Size = new System.Drawing.Size(1520, 78);
        this.panelTopBar.TabIndex = 0;
        // 
        // panelLogo
        // 
        this.panelLogo.Location = new System.Drawing.Point(14, 14);
        this.panelLogo.Name = "panelLogo";
        this.panelLogo.Size = new System.Drawing.Size(42, 42);
        this.panelLogo.TabIndex = 0;
        this.panelLogo.Paint += new System.Windows.Forms.PaintEventHandler(this.panelLogo_Paint);
        // 
        // lblAppTitle
        // 
        this.lblAppTitle.AutoSize = true;
        this.lblAppTitle.Location = new System.Drawing.Point(64, 24);
        this.lblAppTitle.Name = "lblAppTitle";
        this.lblAppTitle.Size = new System.Drawing.Size(184, 20);
        this.lblAppTitle.TabIndex = 1;
        this.lblAppTitle.Text = "Trello Desktop - Jaunatviskai";
        // 
        // btnLoadBoards
        // 
        this.btnLoadBoards.Location = new System.Drawing.Point(274, 20);
        this.btnLoadBoards.Name = "btnLoadBoards";
        this.btnLoadBoards.Size = new System.Drawing.Size(126, 36);
        this.btnLoadBoards.TabIndex = 2;
        this.btnLoadBoards.Text = "Ikelti lentas";
        this.btnLoadBoards.UseVisualStyleBackColor = true;
        this.btnLoadBoards.Click += new System.EventHandler(this.btnLoadBoards_Click);
        // 
        // btnExportBoardJson
        // 
        this.btnExportBoardJson.Location = new System.Drawing.Point(406, 20);
        this.btnExportBoardJson.Name = "btnExportBoardJson";
        this.btnExportBoardJson.Size = new System.Drawing.Size(126, 36);
        this.btnExportBoardJson.TabIndex = 3;
        this.btnExportBoardJson.Text = "Eksportas";
        this.btnExportBoardJson.UseVisualStyleBackColor = true;
        this.btnExportBoardJson.Click += new System.EventHandler(this.btnExportBoardJson_Click);
        // 
        // btnImportBoardJson
        // 
        this.btnImportBoardJson.Location = new System.Drawing.Point(538, 20);
        this.btnImportBoardJson.Name = "btnImportBoardJson";
        this.btnImportBoardJson.Size = new System.Drawing.Size(126, 36);
        this.btnImportBoardJson.TabIndex = 4;
        this.btnImportBoardJson.Text = "Importas";
        this.btnImportBoardJson.UseVisualStyleBackColor = true;
        this.btnImportBoardJson.Click += new System.EventHandler(this.btnImportBoardJson_Click);
        // 
        // btnSettings
        // 
        this.btnSettings.Location = new System.Drawing.Point(670, 20);
        this.btnSettings.Name = "btnSettings";
        this.btnSettings.Size = new System.Drawing.Size(108, 36);
        this.btnSettings.TabIndex = 5;
        this.btnSettings.Text = "Raktai";
        this.btnSettings.UseVisualStyleBackColor = true;
        this.btnSettings.Click += new System.EventHandler(this.btnSettings_Click);
        // 
        // btnInstructions
        // 
        this.btnInstructions.Location = new System.Drawing.Point(784, 20);
        this.btnInstructions.Name = "btnInstructions";
        this.btnInstructions.Size = new System.Drawing.Size(120, 36);
        this.btnInstructions.TabIndex = 6;
        this.btnInstructions.Text = "VADOVAS";
        this.btnInstructions.UseVisualStyleBackColor = true;
        this.btnInstructions.Click += new System.EventHandler(this.btnInstructions_Click);
        // 
        // btnDeleteBoard
        // 
        this.btnDeleteBoard.Location = new System.Drawing.Point(910, 20);
        this.btnDeleteBoard.Name = "btnDeleteBoard";
        this.btnDeleteBoard.Size = new System.Drawing.Size(140, 36);
        this.btnDeleteBoard.TabIndex = 7;
        this.btnDeleteBoard.Text = "Istrinti lenta";
        this.btnDeleteBoard.UseVisualStyleBackColor = true;
        this.btnDeleteBoard.Click += new System.EventHandler(this.btnDeleteBoard_Click);
        // 
        // groupBoards
        // 
        this.groupBoards.Controls.Add(this.chkIncludeArchivedBoards);
        this.groupBoards.Controls.Add(this.btnCreateBoard);
        this.groupBoards.Controls.Add(this.btnEditBoard);
        this.groupBoards.Controls.Add(this.btnDeleteBoardInline);
        this.groupBoards.Controls.Add(this.listBoxBoards);
        this.groupBoards.Location = new System.Drawing.Point(12, 84);
        this.groupBoards.Name = "groupBoards";
        this.groupBoards.Size = new System.Drawing.Size(360, 590);
        this.groupBoards.TabIndex = 1;
        this.groupBoards.TabStop = false;
        this.groupBoards.Text = "Lentos";
        // 
        // chkIncludeArchivedBoards
        // 
        this.chkIncludeArchivedBoards.AutoSize = true;
        this.chkIncludeArchivedBoards.Location = new System.Drawing.Point(12, 30);
        this.chkIncludeArchivedBoards.Name = "chkIncludeArchivedBoards";
        this.chkIncludeArchivedBoards.Size = new System.Drawing.Size(162, 24);
        this.chkIncludeArchivedBoards.TabIndex = 0;
        this.chkIncludeArchivedBoards.Text = "Rodyti archyvuotas";
        this.chkIncludeArchivedBoards.UseVisualStyleBackColor = true;
        this.chkIncludeArchivedBoards.CheckedChanged += new System.EventHandler(this.chkIncludeArchivedBoards_CheckedChanged);
        // 
        // btnCreateBoard
        // 
        this.btnCreateBoard.Location = new System.Drawing.Point(12, 60);
        this.btnCreateBoard.Name = "btnCreateBoard";
        this.btnCreateBoard.Size = new System.Drawing.Size(90, 34);
        this.btnCreateBoard.TabIndex = 1;
        this.btnCreateBoard.Text = "Kurti";
        this.btnCreateBoard.UseVisualStyleBackColor = true;
        this.btnCreateBoard.Click += new System.EventHandler(this.btnCreateBoard_Click);
        // 
        // btnEditBoard
        // 
        this.btnEditBoard.Location = new System.Drawing.Point(108, 60);
        this.btnEditBoard.Name = "btnEditBoard";
        this.btnEditBoard.Size = new System.Drawing.Size(98, 34);
        this.btnEditBoard.TabIndex = 2;
        this.btnEditBoard.Text = "Redaguoti";
        this.btnEditBoard.UseVisualStyleBackColor = true;
        this.btnEditBoard.Click += new System.EventHandler(this.btnEditBoard_Click);
        // 
        // btnDeleteBoardInline
        // 
        this.btnDeleteBoardInline.Location = new System.Drawing.Point(212, 60);
        this.btnDeleteBoardInline.Name = "btnDeleteBoardInline";
        this.btnDeleteBoardInline.Size = new System.Drawing.Size(90, 34);
        this.btnDeleteBoardInline.TabIndex = 3;
        this.btnDeleteBoardInline.Text = "Trinti";
        this.btnDeleteBoardInline.UseVisualStyleBackColor = true;
        this.btnDeleteBoardInline.Click += new System.EventHandler(this.btnDeleteBoard_Click);
        // 
        // listBoxBoards
        // 
        this.listBoxBoards.FormattingEnabled = true;
        this.listBoxBoards.ItemHeight = 20;
        this.listBoxBoards.Location = new System.Drawing.Point(12, 102);
        this.listBoxBoards.Name = "listBoxBoards";
        this.listBoxBoards.Size = new System.Drawing.Size(336, 464);
        this.listBoxBoards.TabIndex = 4;
        // 
        // groupLists
        // 
        this.groupLists.Controls.Add(this.chkIncludeArchivedLists);
        this.groupLists.Controls.Add(this.btnCreateList);
        this.groupLists.Controls.Add(this.btnEditList);
        this.groupLists.Controls.Add(this.btnDeleteList);
        this.groupLists.Controls.Add(this.listBoxLists);
        this.groupLists.Location = new System.Drawing.Point(378, 84);
        this.groupLists.Name = "groupLists";
        this.groupLists.Size = new System.Drawing.Size(360, 590);
        this.groupLists.TabIndex = 2;
        this.groupLists.TabStop = false;
        this.groupLists.Text = "Sarasai";
        // 
        // chkIncludeArchivedLists
        // 
        this.chkIncludeArchivedLists.AutoSize = true;
        this.chkIncludeArchivedLists.Location = new System.Drawing.Point(12, 30);
        this.chkIncludeArchivedLists.Name = "chkIncludeArchivedLists";
        this.chkIncludeArchivedLists.Size = new System.Drawing.Size(162, 24);
        this.chkIncludeArchivedLists.TabIndex = 0;
        this.chkIncludeArchivedLists.Text = "Rodyti archyvuotus";
        this.chkIncludeArchivedLists.UseVisualStyleBackColor = true;
        this.chkIncludeArchivedLists.CheckedChanged += new System.EventHandler(this.chkIncludeArchivedLists_CheckedChanged);
        // 
        // btnCreateList
        // 
        this.btnCreateList.Location = new System.Drawing.Point(12, 60);
        this.btnCreateList.Name = "btnCreateList";
        this.btnCreateList.Size = new System.Drawing.Size(90, 34);
        this.btnCreateList.TabIndex = 1;
        this.btnCreateList.Text = "Kurti";
        this.btnCreateList.UseVisualStyleBackColor = true;
        this.btnCreateList.Click += new System.EventHandler(this.btnCreateList_Click);
        // 
        // btnEditList
        // 
        this.btnEditList.Location = new System.Drawing.Point(108, 60);
        this.btnEditList.Name = "btnEditList";
        this.btnEditList.Size = new System.Drawing.Size(98, 34);
        this.btnEditList.TabIndex = 2;
        this.btnEditList.Text = "Redaguoti";
        this.btnEditList.UseVisualStyleBackColor = true;
        this.btnEditList.Click += new System.EventHandler(this.btnEditList_Click);
        // 
        // btnDeleteList
        // 
        this.btnDeleteList.Location = new System.Drawing.Point(212, 60);
        this.btnDeleteList.Name = "btnDeleteList";
        this.btnDeleteList.Size = new System.Drawing.Size(90, 34);
        this.btnDeleteList.TabIndex = 3;
        this.btnDeleteList.Text = "Trinti";
        this.btnDeleteList.UseVisualStyleBackColor = true;
        this.btnDeleteList.Click += new System.EventHandler(this.btnDeleteList_Click);
        // 
        // listBoxLists
        // 
        this.listBoxLists.FormattingEnabled = true;
        this.listBoxLists.ItemHeight = 20;
        this.listBoxLists.Location = new System.Drawing.Point(12, 102);
        this.listBoxLists.Name = "listBoxLists";
        this.listBoxLists.Size = new System.Drawing.Size(336, 464);
        this.listBoxLists.TabIndex = 4;
        // 
        // groupCards
        // 
        this.groupCards.Controls.Add(this.chkIncludeArchivedCards);
        this.groupCards.Controls.Add(this.btnCreateCardQuick);
        this.groupCards.Controls.Add(this.btnEditCard);
        this.groupCards.Controls.Add(this.btnDeleteCard);
        this.groupCards.Controls.Add(this.listBoxCards);
        this.groupCards.Location = new System.Drawing.Point(744, 84);
        this.groupCards.Name = "groupCards";
        this.groupCards.Size = new System.Drawing.Size(360, 590);
        this.groupCards.TabIndex = 3;
        this.groupCards.TabStop = false;
        this.groupCards.Text = "Korteles";
        // 
        // chkIncludeArchivedCards
        // 
        this.chkIncludeArchivedCards.AutoSize = true;
        this.chkIncludeArchivedCards.Location = new System.Drawing.Point(12, 30);
        this.chkIncludeArchivedCards.Name = "chkIncludeArchivedCards";
        this.chkIncludeArchivedCards.Size = new System.Drawing.Size(162, 24);
        this.chkIncludeArchivedCards.TabIndex = 0;
        this.chkIncludeArchivedCards.Text = "Rodyti archyvuotas";
        this.chkIncludeArchivedCards.UseVisualStyleBackColor = true;
        this.chkIncludeArchivedCards.CheckedChanged += new System.EventHandler(this.chkIncludeArchivedCards_CheckedChanged);
        // 
        // btnCreateCardQuick
        // 
        this.btnCreateCardQuick.Location = new System.Drawing.Point(12, 60);
        this.btnCreateCardQuick.Name = "btnCreateCardQuick";
        this.btnCreateCardQuick.Size = new System.Drawing.Size(90, 34);
        this.btnCreateCardQuick.TabIndex = 1;
        this.btnCreateCardQuick.Text = "Kurti";
        this.btnCreateCardQuick.UseVisualStyleBackColor = true;
        this.btnCreateCardQuick.Click += new System.EventHandler(this.btnCreateCardQuick_Click);
        // 
        // btnEditCard
        // 
        this.btnEditCard.Location = new System.Drawing.Point(108, 60);
        this.btnEditCard.Name = "btnEditCard";
        this.btnEditCard.Size = new System.Drawing.Size(98, 34);
        this.btnEditCard.TabIndex = 2;
        this.btnEditCard.Text = "Redaguoti";
        this.btnEditCard.UseVisualStyleBackColor = true;
        this.btnEditCard.Click += new System.EventHandler(this.btnEditCard_Click);
        // 
        // btnDeleteCard
        // 
        this.btnDeleteCard.Location = new System.Drawing.Point(212, 60);
        this.btnDeleteCard.Name = "btnDeleteCard";
        this.btnDeleteCard.Size = new System.Drawing.Size(90, 34);
        this.btnDeleteCard.TabIndex = 3;
        this.btnDeleteCard.Text = "Trinti";
        this.btnDeleteCard.UseVisualStyleBackColor = true;
        this.btnDeleteCard.Click += new System.EventHandler(this.btnDeleteCard_Click);
        // 
        // listBoxCards
        // 
        this.listBoxCards.FormattingEnabled = true;
        this.listBoxCards.ItemHeight = 20;
        this.listBoxCards.Location = new System.Drawing.Point(12, 102);
        this.listBoxCards.Name = "listBoxCards";
        this.listBoxCards.Size = new System.Drawing.Size(336, 464);
        this.listBoxCards.TabIndex = 4;
        // 
        // groupCardDetails
        // 
        this.groupCardDetails.Controls.Add(this.lblCardName);
        this.groupCardDetails.Controls.Add(this.txtCardName);
        this.groupCardDetails.Controls.Add(this.lblCardDue);
        this.groupCardDetails.Controls.Add(this.txtCardDue);
        this.groupCardDetails.Controls.Add(this.lblCardDesc);
        this.groupCardDetails.Controls.Add(this.txtCardDesc);
        this.groupCardDetails.Location = new System.Drawing.Point(1110, 84);
        this.groupCardDetails.Name = "groupCardDetails";
        this.groupCardDetails.Size = new System.Drawing.Size(398, 590);
        this.groupCardDetails.TabIndex = 4;
        this.groupCardDetails.TabStop = false;
        this.groupCardDetails.Text = "Korteles detales";
        // 
        // lblCardName
        // 
        this.lblCardName.AutoSize = true;
        this.lblCardName.Location = new System.Drawing.Point(14, 38);
        this.lblCardName.Name = "lblCardName";
        this.lblCardName.Size = new System.Drawing.Size(93, 20);
        this.lblCardName.TabIndex = 0;
        this.lblCardName.Text = "Pavadinimas";
        // 
        // txtCardName
        // 
        this.txtCardName.Location = new System.Drawing.Point(14, 64);
        this.txtCardName.Name = "txtCardName";
        this.txtCardName.ReadOnly = true;
        this.txtCardName.Size = new System.Drawing.Size(368, 27);
        this.txtCardName.TabIndex = 1;
        // 
        // lblCardDue
        // 
        this.lblCardDue.AutoSize = true;
        this.lblCardDue.Location = new System.Drawing.Point(14, 112);
        this.lblCardDue.Name = "lblCardDue";
        this.lblCardDue.Size = new System.Drawing.Size(66, 20);
        this.lblCardDue.TabIndex = 2;
        this.lblCardDue.Text = "Terminas";
        // 
        // txtCardDue
        // 
        this.txtCardDue.Location = new System.Drawing.Point(14, 138);
        this.txtCardDue.Name = "txtCardDue";
        this.txtCardDue.ReadOnly = true;
        this.txtCardDue.Size = new System.Drawing.Size(368, 27);
        this.txtCardDue.TabIndex = 3;
        // 
        // lblCardDesc
        // 
        this.lblCardDesc.AutoSize = true;
        this.lblCardDesc.Location = new System.Drawing.Point(14, 186);
        this.lblCardDesc.Name = "lblCardDesc";
        this.lblCardDesc.Size = new System.Drawing.Size(75, 20);
        this.lblCardDesc.TabIndex = 4;
        this.lblCardDesc.Text = "Aprasymas";
        // 
        // txtCardDesc
        // 
        this.txtCardDesc.Location = new System.Drawing.Point(14, 212);
        this.txtCardDesc.Multiline = true;
        this.txtCardDesc.Name = "txtCardDesc";
        this.txtCardDesc.ReadOnly = true;
        this.txtCardDesc.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
        this.txtCardDesc.Size = new System.Drawing.Size(368, 354);
        this.txtCardDesc.TabIndex = 5;
        // 
        // groupCardActions
        // 
        this.groupCardActions.Controls.Add(this.lblNewCardName);
        this.groupCardActions.Controls.Add(this.txtNewCardName);
        this.groupCardActions.Controls.Add(this.btnCreateCard);
        this.groupCardActions.Controls.Add(this.lblMoveTarget);
        this.groupCardActions.Controls.Add(this.comboMoveTargetList);
        this.groupCardActions.Controls.Add(this.lblMoveTargetHint);
        this.groupCardActions.Controls.Add(this.btnMoveCard);
        this.groupCardActions.Controls.Add(this.btnArchiveCard);
        this.groupCardActions.Location = new System.Drawing.Point(12, 680);
        this.groupCardActions.Name = "groupCardActions";
        this.groupCardActions.Size = new System.Drawing.Size(1496, 118);
        this.groupCardActions.TabIndex = 5;
        this.groupCardActions.TabStop = false;
        this.groupCardActions.Text = "Korteles veiksmai";
        // 
        // lblNewCardName
        // 
        this.lblNewCardName.AutoSize = true;
        this.lblNewCardName.Location = new System.Drawing.Point(12, 30);
        this.lblNewCardName.Name = "lblNewCardName";
        this.lblNewCardName.Size = new System.Drawing.Size(195, 20);
        this.lblNewCardName.TabIndex = 0;
        this.lblNewCardName.Text = "Naujos korteles pavadinimas";
        // 
        // txtNewCardName
        // 
        this.txtNewCardName.Location = new System.Drawing.Point(12, 56);
        this.txtNewCardName.Name = "txtNewCardName";
        this.txtNewCardName.Size = new System.Drawing.Size(380, 27);
        this.txtNewCardName.TabIndex = 1;
        // 
        // btnCreateCard
        // 
        this.btnCreateCard.Location = new System.Drawing.Point(398, 54);
        this.btnCreateCard.Name = "btnCreateCard";
        this.btnCreateCard.Size = new System.Drawing.Size(130, 34);
        this.btnCreateCard.TabIndex = 2;
        this.btnCreateCard.Text = "Kurti kortele";
        this.btnCreateCard.UseVisualStyleBackColor = true;
        this.btnCreateCard.Click += new System.EventHandler(this.btnCreateCard_Click);
        // 
        // lblMoveTarget
        // 
        this.lblMoveTarget.AutoSize = true;
        this.lblMoveTarget.Location = new System.Drawing.Point(552, 30);
        this.lblMoveTarget.Name = "lblMoveTarget";
        this.lblMoveTarget.Size = new System.Drawing.Size(183, 20);
        this.lblMoveTarget.TabIndex = 3;
        this.lblMoveTarget.Text = "Perkelimo tikslinis sarasas";
        // 
        // comboMoveTargetList
        // 
        this.comboMoveTargetList.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.comboMoveTargetList.FormattingEnabled = true;
        this.comboMoveTargetList.Location = new System.Drawing.Point(552, 56);
        this.comboMoveTargetList.Name = "comboMoveTargetList";
        this.comboMoveTargetList.Size = new System.Drawing.Size(360, 28);
        this.comboMoveTargetList.TabIndex = 4;
        // 
        // lblMoveTargetHint
        // 
        this.lblMoveTargetHint.AutoSize = true;
        this.lblMoveTargetHint.Location = new System.Drawing.Point(552, 88);
        this.lblMoveTargetHint.Name = "lblMoveTargetHint";
        this.lblMoveTargetHint.Size = new System.Drawing.Size(382, 20);
        this.lblMoveTargetHint.TabIndex = 5;
        this.lblMoveTargetHint.Text = "Pasirinkite tikslini sarasa ir spauskite Perkelti kortele.";
        // 
        // btnMoveCard
        // 
        this.btnMoveCard.Location = new System.Drawing.Point(928, 54);
        this.btnMoveCard.Name = "btnMoveCard";
        this.btnMoveCard.Size = new System.Drawing.Size(140, 34);
        this.btnMoveCard.TabIndex = 6;
        this.btnMoveCard.Text = "Perkelti kortele";
        this.btnMoveCard.UseVisualStyleBackColor = true;
        this.btnMoveCard.Click += new System.EventHandler(this.btnMoveCard_Click);
        // 
        // btnArchiveCard
        // 
        this.btnArchiveCard.Location = new System.Drawing.Point(1074, 54);
        this.btnArchiveCard.Name = "btnArchiveCard";
        this.btnArchiveCard.Size = new System.Drawing.Size(160, 34);
        this.btnArchiveCard.TabIndex = 7;
        this.btnArchiveCard.Text = "Archyvuoti kortele";
        this.btnArchiveCard.UseVisualStyleBackColor = true;
        this.btnArchiveCard.Click += new System.EventHandler(this.btnArchiveCard_Click);
        // 
        // statusStripMain
        // 
        this.statusStripMain.ImageScalingSize = new System.Drawing.Size(20, 20);
        this.statusStripMain.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripStatusLabelMain});
        this.statusStripMain.Location = new System.Drawing.Point(0, 809);
        this.statusStripMain.Name = "statusStripMain";
        this.statusStripMain.Size = new System.Drawing.Size(1520, 26);
        this.statusStripMain.TabIndex = 6;
        // 
        // toolStripStatusLabelMain
        // 
        this.toolStripStatusLabelMain.Name = "toolStripStatusLabelMain";
        this.toolStripStatusLabelMain.Size = new System.Drawing.Size(122, 20);
        this.toolStripStatusLabelMain.Text = "Pasirengta darbui.";
        // 
        // Form1
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(1520, 835);
        this.Controls.Add(this.statusStripMain);
        this.Controls.Add(this.groupCardActions);
        this.Controls.Add(this.groupCardDetails);
        this.Controls.Add(this.groupCards);
        this.Controls.Add(this.groupLists);
        this.Controls.Add(this.groupBoards);
        this.Controls.Add(this.panelTopBar);
        this.MinimumSize = new System.Drawing.Size(1380, 760);
        this.Name = "Form1";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "Trello Desktop";
        this.panelTopBar.ResumeLayout(false);
        this.panelTopBar.PerformLayout();
        this.groupBoards.ResumeLayout(false);
        this.groupBoards.PerformLayout();
        this.groupLists.ResumeLayout(false);
        this.groupLists.PerformLayout();
        this.groupCards.ResumeLayout(false);
        this.groupCards.PerformLayout();
        this.groupCardDetails.ResumeLayout(false);
        this.groupCardDetails.PerformLayout();
        this.groupCardActions.ResumeLayout(false);
        this.groupCardActions.PerformLayout();
        this.statusStripMain.ResumeLayout(false);
        this.statusStripMain.PerformLayout();
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    #endregion
}
