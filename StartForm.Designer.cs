namespace YMH219_ChatApp;

partial class StartForm
{
    private System.ComponentModel.IContainer components = null;

    private System.Windows.Forms.Label lblTitle;
    private System.Windows.Forms.Label lblHost;
    private System.Windows.Forms.TextBox txtHost;
    private System.Windows.Forms.Label lblPort;
    private System.Windows.Forms.TextBox txtPort;
    private System.Windows.Forms.Label lblUser;
    private System.Windows.Forms.TextBox txtUser;
    private System.Windows.Forms.Button btnServer;
    private System.Windows.Forms.Button btnClient;
    private System.Windows.Forms.Label lblHint;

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
        this.lblTitle = new System.Windows.Forms.Label();
        this.lblHost = new System.Windows.Forms.Label();
        this.txtHost = new System.Windows.Forms.TextBox();
        this.lblPort = new System.Windows.Forms.Label();
        this.txtPort = new System.Windows.Forms.TextBox();
        this.lblUser = new System.Windows.Forms.Label();
        this.txtUser = new System.Windows.Forms.TextBox();
        this.btnServer = new System.Windows.Forms.Button();
        this.btnClient = new System.Windows.Forms.Button();
        this.lblHint = new System.Windows.Forms.Label();
        this.SuspendLayout();
        //
        // lblTitle
        //
        this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
        this.lblTitle.Location = new System.Drawing.Point(20, 16);
        this.lblTitle.Name = "lblTitle";
        this.lblTitle.Size = new System.Drawing.Size(340, 32);
        this.lblTitle.TabIndex = 0;
        this.lblTitle.Text = "YMH219 · Chat Uygulaması";
        //
        // lblHost
        //
        this.lblHost.Location = new System.Drawing.Point(22, 64);
        this.lblHost.Name = "lblHost";
        this.lblHost.Size = new System.Drawing.Size(120, 23);
        this.lblHost.TabIndex = 1;
        this.lblHost.Text = "Sunucu adresi:";
        this.lblHost.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        //
        // txtHost
        //
        this.txtHost.Location = new System.Drawing.Point(148, 61);
        this.txtHost.Name = "txtHost";
        this.txtHost.Size = new System.Drawing.Size(210, 23);
        this.txtHost.TabIndex = 2;
        this.txtHost.Text = "127.0.0.1";
        //
        // lblPort
        //
        this.lblPort.Location = new System.Drawing.Point(22, 98);
        this.lblPort.Name = "lblPort";
        this.lblPort.Size = new System.Drawing.Size(120, 23);
        this.lblPort.TabIndex = 3;
        this.lblPort.Text = "Port:";
        this.lblPort.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        //
        // txtPort
        //
        this.txtPort.Location = new System.Drawing.Point(148, 95);
        this.txtPort.Name = "txtPort";
        this.txtPort.Size = new System.Drawing.Size(210, 23);
        this.txtPort.TabIndex = 4;
        this.txtPort.Text = "5000";
        //
        // lblUser
        //
        this.lblUser.Location = new System.Drawing.Point(22, 132);
        this.lblUser.Name = "lblUser";
        this.lblUser.Size = new System.Drawing.Size(120, 23);
        this.lblUser.TabIndex = 5;
        this.lblUser.Text = "Kullanıcı adı:";
        this.lblUser.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        //
        // txtUser
        //
        this.txtUser.Location = new System.Drawing.Point(148, 129);
        this.txtUser.Name = "txtUser";
        this.txtUser.Size = new System.Drawing.Size(210, 23);
        this.txtUser.TabIndex = 6;
        this.txtUser.Text = "Kullanici";
        //
        // btnServer
        //
        this.btnServer.Location = new System.Drawing.Point(24, 176);
        this.btnServer.Name = "btnServer";
        this.btnServer.Size = new System.Drawing.Size(160, 40);
        this.btnServer.TabIndex = 7;
        this.btnServer.Text = "Sunucu Olarak Başlat";
        this.btnServer.UseVisualStyleBackColor = true;
        this.btnServer.Click += new System.EventHandler(this.btnServer_Click);
        //
        // btnClient
        //
        this.btnClient.Location = new System.Drawing.Point(198, 176);
        this.btnClient.Name = "btnClient";
        this.btnClient.Size = new System.Drawing.Size(160, 40);
        this.btnClient.TabIndex = 8;
        this.btnClient.Text = "İstemci Olarak Bağlan";
        this.btnClient.UseVisualStyleBackColor = true;
        this.btnClient.Click += new System.EventHandler(this.btnClient_Click);
        //
        // lblHint
        //
        this.lblHint.ForeColor = System.Drawing.Color.DimGray;
        this.lblHint.Location = new System.Drawing.Point(24, 226);
        this.lblHint.Name = "lblHint";
        this.lblHint.Size = new System.Drawing.Size(334, 48);
        this.lblHint.TabIndex = 9;
        this.lblHint.Text = "Sunucu için adres gerekmez. İstemci, sunucunun çalıştığı " +
            "makinenin IP adresi ve portu ile bağlanır. Aynı makinede 127.0.0.1 kullanın.";
        //
        // StartForm
        //
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(384, 286);
        this.Controls.Add(this.lblHint);
        this.Controls.Add(this.btnClient);
        this.Controls.Add(this.btnServer);
        this.Controls.Add(this.txtUser);
        this.Controls.Add(this.lblUser);
        this.Controls.Add(this.txtPort);
        this.Controls.Add(this.lblPort);
        this.Controls.Add(this.txtHost);
        this.Controls.Add(this.lblHost);
        this.Controls.Add(this.lblTitle);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
        this.MaximizeBox = false;
        this.Name = "StartForm";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "YMH219 · Chat - Başlangıç";
        this.ResumeLayout(false);
        this.PerformLayout();
    }
}
