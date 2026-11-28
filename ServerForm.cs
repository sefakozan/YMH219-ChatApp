using System.Drawing;
using System.Windows.Forms;

namespace YMH219_ChatApp;

/// <summary>
/// Sunucu penceresi. Dinlemeyi başlatır/durdurur, günlüğü ve bağlı istemci
/// listesini gösterir ve sunucudan da mesaj yayınlayabilir.
/// </summary>
public partial class ServerForm : Form
{
    private readonly ChatServer _server = new();
    private readonly int _port;

    public ServerForm(int port)
    {
        InitializeComponent();
        _port = port;

        _server.Log += OnLog;
        _server.ClientsChanged += OnClientsChanged;

        FormClosing += (_, _) => _server.Stop();
        UpdateUi();
    }

    private void btnStart_Click(object sender, EventArgs e)
    {
        try
        {
            _server.Start(_port);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this,
                $"Sunucu başlatılamadı (port {_port}):\n{ex.Message}",
                "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        UpdateUi();
    }

    private void btnStop_Click(object sender, EventArgs e)
    {
        _server.Stop();
        UpdateUi();
    }

    private void btnSend_Click(object sender, EventArgs e)
    {
        string text = txtMessage.Text.Trim();
        if (!_server.IsRunning || text.Length == 0)
        {
            return;
        }

        string line = ChatServer.Format("Sunucu", text);
        _server.Broadcast(line);
        AppendLog(line); // sunucu da kendi mesajını görsün
        txtMessage.Clear();
    }

    // --- ChatServer olayları (arka plandan gelir, UI'a aktarılır) ---

    private void OnLog(string message) => Ui(() => AppendLog(message));

    private void OnClientsChanged() => Ui(() =>
    {
        IReadOnlyList<string> infos = _server.GetClientInfos();
        lstClients.BeginUpdate();
        lstClients.Items.Clear();
        foreach (string info in infos)
        {
            lstClients.Items.Add(info);
        }
        lstClients.EndUpdate();
        lblClients.Text = $"Bağlı İstemciler ({infos.Count})";
    });

    // --- Yardımcılar ---

    private void AppendLog(string line) =>
        logBox.AppendText(line + Environment.NewLine);

    private void UpdateUi()
    {
        bool running = _server.IsRunning;
        btnStart.Enabled = !running;
        btnStop.Enabled = running;
        btnSend.Enabled = running;

        lblStatus.Text = running
            ? $"Durum: Çalışıyor · Port {_port}"
            : "Durum: Durduruldu";
        lblStatus.BackColor = running ? Color.FromArgb(46, 125, 50) : Color.FromArgb(198, 40, 40);
        lblStatus.ForeColor = Color.White;
    }

    /// <summary>Verilen işi güvenli şekilde UI iş parçacığında çalıştırır.</summary>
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
