namespace YMH219_ChatApp;

partial class ServerForm
{
    private System.ComponentModel.IContainer components = null;

    private System.Windows.Forms.Label lblStatus;
    private System.Windows.Forms.Button btnStart;
    private System.Windows.Forms.Button btnStop;
    private System.Windows.Forms.Label lblLog;
    private System.Windows.Forms.RichTextBox logBox;
    private System.Windows.Forms.Label lblClients;
    private System.Windows.Forms.ListBox lstClients;
    private System.Windows.Forms.TextBox txtMessage;
    private System.Windows.Forms.Button btnSend;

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
        this.btnStart = new System.Windows.Forms.Button();
        this.btnStop = new System.Windows.Forms.Button();
        this.lblLog = new System.Windows.Forms.Label();
        this.logBox = new System.Windows.Forms.RichTextBox();
        this.lblClients = new System.Windows.Forms.Label();
        this.lstClients = new System.Windows.Forms.ListBox();
        this.txtMessage = new System.Windows.Forms.TextBox();
        this.btnSend = new System.Windows.Forms.Button();
        this.SuspendLayout();
        //
        // lblStatus
        //
        this.lblStatus.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        this.lblStatus.Location = new System.Drawing.Point(12, 10);
        this.lblStatus.Name = "lblStatus";
        this.lblStatus.Size = new System.Drawing.Size(696, 28);
        this.lblStatus.TabIndex = 0;
        this.lblStatus.Text = "Durum: Durduruldu";
        this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        //
        // btnStart
        //
        this.btnStart.Location = new System.Drawing.Point(12, 46);
        this.btnStart.Name = "btnStart";
        this.btnStart.Size = new System.Drawing.Size(120, 30);
        this.btnStart.TabIndex = 1;
        this.btnStart.Text = "Sunucuyu Başlat";
        this.btnStart.UseVisualStyleBackColor = true;
        this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
        //
        // btnStop
        //
        this.btnStop.Enabled = false;
        this.btnStop.Location = new System.Drawing.Point(140, 46);
        this.btnStop.Name = "btnStop";
        this.btnStop.Size = new System.Drawing.Size(120, 30);
        this.btnStop.TabIndex = 2;
        this.btnStop.Text = "Sunucuyu Durdur";
        this.btnStop.UseVisualStyleBackColor = true;
        this.btnStop.Click += new System.EventHandler(this.btnStop_Click);
        //
        // lblLog
        //
        this.lblLog.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        this.lblLog.Location = new System.Drawing.Point(12, 86);
        this.lblLog.Name = "lblLog";
        this.lblLog.Size = new System.Drawing.Size(200, 18);
        this.lblLog.TabIndex = 3;
        this.lblLog.Text = "Sunucu Günlüğü";
        //
        // logBox
        //
        this.logBox.Font = new System.Drawing.Font("Consolas", 9.5F);
        this.logBox.Location = new System.Drawing.Point(12, 108);
        this.logBox.Name = "logBox";
        this.logBox.ReadOnly = true;
        this.logBox.Size = new System.Drawing.Size(470, 330);
        this.logBox.TabIndex = 4;
        this.logBox.TabStop = false;
        this.logBox.Text = "";
        //
        // lblClients
        //
        this.lblClients.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        this.lblClients.Location = new System.Drawing.Point(496, 86);
        this.lblClients.Name = "lblClients";
        this.lblClients.Size = new System.Drawing.Size(212, 18);
        this.lblClients.TabIndex = 5;
        this.lblClients.Text = "Bağlı İstemciler (0)";
        //
        // lstClients
        //
        this.lstClients.Font = new System.Drawing.Font("Consolas", 9F);
        this.lstClients.FormattingEnabled = true;
        this.lstClients.IntegralHeight = false;
        this.lstClients.ItemHeight = 15;
        this.lstClients.Location = new System.Drawing.Point(496, 108);
        this.lstClients.Name = "lstClients";
        this.lstClients.Size = new System.Drawing.Size(212, 330);
        this.lstClients.TabIndex = 6;
        this.lstClients.TabStop = false;
        //
        // txtMessage
        //
        this.txtMessage.Location = new System.Drawing.Point(12, 450);
        this.txtMessage.Name = "txtMessage";
        this.txtMessage.Size = new System.Drawing.Size(388, 23);
        this.txtMessage.TabIndex = 7;
        //
        // btnSend
        //
        this.btnSend.Enabled = false;
        this.btnSend.Location = new System.Drawing.Point(408, 449);
        this.btnSend.Name = "btnSend";
        this.btnSend.Size = new System.Drawing.Size(74, 26);
        this.btnSend.TabIndex = 8;
        this.btnSend.Text = "Gönder";
        this.btnSend.UseVisualStyleBackColor = true;
        this.btnSend.Click += new System.EventHandler(this.btnSend_Click);
        //
        // ServerForm
        //
        this.AcceptButton = this.btnSend;
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(720, 488);
        this.Controls.Add(this.btnSend);
        this.Controls.Add(this.txtMessage);
        this.Controls.Add(this.lstClients);
        this.Controls.Add(this.lblClients);
        this.Controls.Add(this.logBox);
        this.Controls.Add(this.lblLog);
        this.Controls.Add(this.btnStop);
        this.Controls.Add(this.btnStart);
        this.Controls.Add(this.lblStatus);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
        this.MaximizeBox = false;
        this.Name = "ServerForm";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "YMH219 · Chat - Sunucu";
        this.ResumeLayout(false);
        this.PerformLayout();
    }
}
