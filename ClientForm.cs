using System.Drawing;
using System.Windows.Forms;

namespace YMH219_ChatApp;

/// <summary>
/// İstemci penceresi. Sunucuya bağlanır, mesaj gönderir/alır ve bağlantı
/// durumunu gösterir. Bağlantı hataları uygulamayı kapatmadan bildirilir.
/// </summary>
public partial class ClientForm : Form
{
    private readonly ChatClient _client = new();
    private readonly string _host;
    private readonly int _port;
    private readonly string _username;

    public ClientForm(string host, int port, string username)
    {
        InitializeComponent();
        _host = host;
        _port = port;
        _username = username;

        Text = $"YMH219 · Chat - İstemci ({username})";

        _client.MessageReceived += OnMessageReceived;
        _client.Status += OnStatus;
        _client.Disconnected += OnDisconnected;

        FormClosing += (_, _) => _client.Disconnect();
        UpdateUi();
    }

    private async void btnConnect_Click(object sender, EventArgs e)
    {
        btnConnect.Enabled = false;
        AppendSystem($"{_host}:{_port} adresine bağlanılıyor...");
        try
        {
            await _client.ConnectAsync(_host, _port, _username);
        }
        catch (Exception ex)
        {
            // Bağlantı kurulamazsa uygulama kapanmamalı; kullanıcı bilgilendirilmeli.
            AppendSystem($"Bağlanılamadı: {ex.Message}");
            MessageBox.Show(this,
                $"Sunucuya bağlanılamadı:\n{ex.Message}",
                "Bağlantı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        UpdateUi();
    }

    private void btnDisconnect_Click(object sender, EventArgs e)
    {
        _client.Disconnect();
        UpdateUi();
    }

    private void btnSend_Click(object sender, EventArgs e)
    {
        string text = txtMessage.Text.Trim();
        if (!_client.IsConnected || text.Length == 0)
        {
            return;
        }

        _client.Send(text);
        txtMessage.Clear();
    }

    // --- ChatClient olayları ---

    private void OnMessageReceived(string line) => Ui(() =>
        messagesBox.AppendText(line + Environment.NewLine));

    private void OnStatus(string message) => Ui(() => AppendSystem(message));

    private void OnDisconnected() => Ui(() =>
    {
        AppendSystem("Bağlantı kapandı.");
        UpdateUi();
    });

    // --- Yardımcılar ---

    private void AppendSystem(string message) =>
        messagesBox.AppendText($"* {message}{Environment.NewLine}");

    private void UpdateUi()
    {
        bool connected = _client.IsConnected;
        btnConnect.Enabled = !connected;
        btnDisconnect.Enabled = connected;
        btnSend.Enabled = connected;
        txtMessage.Enabled = connected;

        lblStatus.Text = connected
            ? $"Durum: Bağlı · {_host}:{_port} · {_username}"
            : "Durum: Bağlı değil";
        lblStatus.BackColor = connected ? Color.FromArgb(46, 125, 50) : Color.FromArgb(198, 40, 40);
        lblStatus.ForeColor = Color.White;
    }

    private void Ui(Action action)
    {
        if (IsDisposed || Disposing)
        {
            return;
        }
        if (InvokeRequired)
        {
            BeginInvoke(action);
        }
        else
        {
            action();
        }
    }
}
