namespace TrelloDesktop;

partial class SettingsForm
{
    private System.ComponentModel.IContainer components = null;
    private System.Windows.Forms.Label lblApiKey;
    private System.Windows.Forms.TextBox txtApiKey;
    private System.Windows.Forms.Label lblToken;
    private System.Windows.Forms.TextBox txtToken;
    private System.Windows.Forms.Button btnSave;
    private System.Windows.Forms.Button btnCancel;
    private System.Windows.Forms.Button btnClearSaved;
    private System.Windows.Forms.Button btnTestConnection;
    private System.Windows.Forms.Button btnOpenTokenPage;
    private System.Windows.Forms.Label lblConnectionStatus;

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
        this.lblApiKey = new System.Windows.Forms.Label();
        this.txtApiKey = new System.Windows.Forms.TextBox();
        this.lblToken = new System.Windows.Forms.Label();
        this.txtToken = new System.Windows.Forms.TextBox();
        this.btnSave = new System.Windows.Forms.Button();
        this.btnCancel = new System.Windows.Forms.Button();
        this.btnClearSaved = new System.Windows.Forms.Button();
        this.btnTestConnection = new System.Windows.Forms.Button();
        this.btnOpenTokenPage = new System.Windows.Forms.Button();
        this.lblConnectionStatus = new System.Windows.Forms.Label();
        this.SuspendLayout();
        // 
        // lblApiKey
        // 
        this.lblApiKey.AutoSize = true;
        this.lblApiKey.Location = new System.Drawing.Point(12, 15);
        this.lblApiKey.Name = "lblApiKey";
        this.lblApiKey.Size = new System.Drawing.Size(59, 20);
        this.lblApiKey.TabIndex = 0;
        this.lblApiKey.Text = "API raktas";
        // 
        // txtApiKey
        // 
        this.txtApiKey.Location = new System.Drawing.Point(12, 38);
        this.txtApiKey.Name = "txtApiKey";
        this.txtApiKey.Size = new System.Drawing.Size(560, 27);
        this.txtApiKey.TabIndex = 1;
        // 
        // lblToken
        // 
        this.lblToken.AutoSize = true;
        this.lblToken.Location = new System.Drawing.Point(12, 78);
        this.lblToken.Name = "lblToken";
        this.lblToken.Size = new System.Drawing.Size(50, 20);
        this.lblToken.TabIndex = 2;
        this.lblToken.Text = "Žetonas";
        // 
        // txtToken
        // 
        this.txtToken.Location = new System.Drawing.Point(12, 101);
        this.txtToken.Name = "txtToken";
        this.txtToken.Size = new System.Drawing.Size(560, 27);
        this.txtToken.TabIndex = 3;
        this.txtToken.UseSystemPasswordChar = true;
        // 
        // btnSave
        // 
        this.btnSave.Location = new System.Drawing.Point(327, 150);
        this.btnSave.Name = "btnSave";
        this.btnSave.Size = new System.Drawing.Size(120, 32);
        this.btnSave.TabIndex = 4;
        this.btnSave.Text = "Išsaugoti";
        this.btnSave.UseVisualStyleBackColor = true;
        this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
        // 
        // btnCancel
        // 
        this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
        this.btnCancel.Location = new System.Drawing.Point(453, 150);
        this.btnCancel.Name = "btnCancel";
        this.btnCancel.Size = new System.Drawing.Size(120, 32);
        this.btnCancel.TabIndex = 5;
        this.btnCancel.Text = "Atšaukti";
        this.btnCancel.UseVisualStyleBackColor = true;
        // 
        // btnClearSaved
        // 
        this.btnClearSaved.Location = new System.Drawing.Point(12, 150);
        this.btnClearSaved.Name = "btnClearSaved";
        this.btnClearSaved.Size = new System.Drawing.Size(160, 32);
        this.btnClearSaved.TabIndex = 6;
        this.btnClearSaved.Text = "Išvalyti saugotus";
        this.btnClearSaved.UseVisualStyleBackColor = true;
        this.btnClearSaved.Click += new System.EventHandler(this.btnClearSaved_Click);
        // 
        // btnTestConnection
        // 
        this.btnTestConnection.Location = new System.Drawing.Point(184, 150);
        this.btnTestConnection.Name = "btnTestConnection";
        this.btnTestConnection.Size = new System.Drawing.Size(137, 32);
        this.btnTestConnection.TabIndex = 7;
        this.btnTestConnection.Text = "Tikrinti ryšį";
        this.btnTestConnection.UseVisualStyleBackColor = true;
        this.btnTestConnection.Click += new System.EventHandler(this.btnTestConnection_Click);
        // 
        // btnOpenTokenPage
        // 
        this.btnOpenTokenPage.Location = new System.Drawing.Point(12, 188);
        this.btnOpenTokenPage.Name = "btnOpenTokenPage";
        this.btnOpenTokenPage.Size = new System.Drawing.Size(256, 32);
        this.btnOpenTokenPage.TabIndex = 8;
        this.btnOpenTokenPage.Text = "Atidaryti token generavimą";
        this.btnOpenTokenPage.UseVisualStyleBackColor = true;
        this.btnOpenTokenPage.Click += new System.EventHandler(this.btnOpenTokenPage_Click);
        // 
        // lblConnectionStatus
        // 
        this.lblConnectionStatus.AutoSize = true;
        this.lblConnectionStatus.Location = new System.Drawing.Point(12, 226);
        this.lblConnectionStatus.Name = "lblConnectionStatus";
        this.lblConnectionStatus.Size = new System.Drawing.Size(0, 20);
        this.lblConnectionStatus.TabIndex = 9;
        // 
        // SettingsForm
        // 
        this.AcceptButton = this.btnSave;
        this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.CancelButton = this.btnCancel;
        this.ClientSize = new System.Drawing.Size(585, 260);
        this.Controls.Add(this.btnOpenTokenPage);
        this.Controls.Add(this.lblConnectionStatus);
        this.Controls.Add(this.btnTestConnection);
        this.Controls.Add(this.btnClearSaved);
        this.Controls.Add(this.btnCancel);
        this.Controls.Add(this.btnSave);
        this.Controls.Add(this.txtToken);
        this.Controls.Add(this.lblToken);
        this.Controls.Add(this.txtApiKey);
        this.Controls.Add(this.lblApiKey);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.Name = "SettingsForm";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        this.Text = "Trello nustatymai";
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    #endregion
}
