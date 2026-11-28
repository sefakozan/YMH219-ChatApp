namespace YMH219_ChatApp;

partial class ClientForm
{
    private System.ComponentModel.IContainer components = null;

    private System.Windows.Forms.Label lblStatus;
    private System.Windows.Forms.Button btnConnect;
    private System.Windows.Forms.Button btnDisconnect;
    private System.Windows.Forms.RichTextBox messagesBox;
    private System.Windows.Forms.TextBox txtMessage;
    private System.Windows.Forms.Button btnSend;
    private System.Windows.Forms.Button btnSaveHistory;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        this.lblStatus = new System.Windows.Forms.Label();
        this.btnConnect = new System.Windows.Forms.Button();
        this.btnDisconnect = new System.Windows.Forms.Button();
        this.messagesBox = new System.Windows.Forms.RichTextBox();
        this.txtMessage = new System.Windows.Forms.TextBox();
        this.btnSend = new System.Windows.Forms.Button();
        this.btnSaveHistory = new System.Windows.Forms.Button();
        this.SuspendLayout();
        //
        // lblStatus
        //
        this.lblStatus.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        this.lblStatus.Location = new System.Drawing.Point(12, 10);
        this.lblStatus.Name = "lblStatus";
        this.lblStatus.Size = new System.Drawing.Size(536, 28);
        this.lblStatus.TabIndex = 0;
        this.lblStatus.Text = "Durum: Bağlı değil";
        this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        //
        // btnConnect
        //
        this.btnConnect.Location = new System.Drawing.Point(12, 46);
        this.btnConnect.Name = "btnConnect";
        this.btnConnect.Size = new System.Drawing.Size(120, 30);
        this.btnConnect.TabIndex = 1;
        this.btnConnect.Text = "Bağlan";
        this.btnConnect.UseVisualStyleBackColor = true;
        this.btnConnect.Click += new System.EventHandler(this.btnConnect_Click);
        //
        // btnDisconnect
        //
        this.btnDisconnect.Enabled = false;
        this.btnDisconnect.Location = new System.Drawing.Point(140, 46);
        this.btnDisconnect.Name = "btnDisconnect";
        this.btnDisconnect.Size = new System.Drawing.Size(120, 30);
        this.btnDisconnect.TabIndex = 2;
        this.btnDisconnect.Text = "Bağlantıyı Kes";
        this.btnDisconnect.UseVisualStyleBackColor = true;
        this.btnDisconnect.Click += new System.EventHandler(this.btnDisconnect_Click);
        //
        // messagesBox
        //
        this.messagesBox.Font = new System.Drawing.Font("Consolas", 9.5F);
        this.messagesBox.Location = new System.Drawing.Point(12, 86);
        this.messagesBox.Name = "messagesBox";
        this.messagesBox.ReadOnly = true;
        this.messagesBox.Size = new System.Drawing.Size(536, 320);
        this.messagesBox.TabIndex = 3;
        this.messagesBox.TabStop = false;
        this.messagesBox.Text = "";
        //
        // txtMessage
        //
        this.txtMessage.Enabled = false;
        this.txtMessage.Location = new System.Drawing.Point(12, 416);
        this.txtMessage.Name = "txtMessage";
        this.txtMessage.PlaceholderText = "Mesaj yazın · Özel mesaj: /pm kullanıcı mesaj";
        this.txtMessage.Size = new System.Drawing.Size(440, 23);
        this.txtMessage.TabIndex = 4;
        //
        // btnSend
        //
        this.btnSend.Enabled = false;
        this.btnSend.Location = new System.Drawing.Point(460, 415);
        this.btnSend.Name = "btnSend";
        this.btnSend.Size = new System.Drawing.Size(88, 26);
        this.btnSend.TabIndex = 5;
        this.btnSend.Text = "Gönder";
        this.btnSend.UseVisualStyleBackColor = true;
        this.btnSend.Click += new System.EventHandler(this.btnSend_Click);
        //
        // btnSaveHistory
        //
        this.btnSaveHistory.Location = new System.Drawing.Point(408, 46);
        this.btnSaveHistory.Name = "btnSaveHistory";
        this.btnSaveHistory.Size = new System.Drawing.Size(140, 30);
        this.btnSaveHistory.TabIndex = 6;
        this.btnSaveHistory.Text = "Geçmişi Kaydet (.txt)";
        this.btnSaveHistory.UseVisualStyleBackColor = true;
        this.btnSaveHistory.Click += new System.EventHandler(this.btnSaveHistory_Click);
        //
        // ClientForm
        //
        this.AcceptButton = this.btnSend;
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(560, 452);
        this.Controls.Add(this.btnSaveHistory);
        this.Controls.Add(this.btnSend);
        this.Controls.Add(this.txtMessage);
        this.Controls.Add(this.messagesBox);
        this.Controls.Add(this.btnDisconnect);
        this.Controls.Add(this.btnConnect);
        this.Controls.Add(this.lblStatus);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
        this.MaximizeBox = false;
        this.Name = "ClientForm";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "YMH219 · Chat - İstemci";
        this.ResumeLayout(false);
        this.PerformLayout();
    }
}
