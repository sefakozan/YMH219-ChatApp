using System.Windows.Forms;

namespace YMH219_ChatApp;

/// <summary>
/// Uygulamanın başlangıç ekranı. Kullanıcı, uygulamayı sunucu veya istemci
/// olarak başlatmayı seçer. Böylece aynı uygulama hem sunucu hem istemci olabilir.
/// </summary>
public partial class StartForm : Form
{
    public StartForm()
    {
        InitializeComponent();
    }

    private void btnServer_Click(object sender, EventArgs e)
    {
        if (!TryGetPort(out int port))
        {
            return;
        }

        OpenChild(new ServerForm(port));
    }

    private void btnClient_Click(object sender, EventArgs e)
    {
        if (!TryGetPort(out int port))
        {
            return;
        }

        string host = txtHost.Text.Trim();
        string user = txtUser.Text.Trim();

        if (host.Length == 0)
        {
            Warn("Lütfen sunucu adresini girin.");
            return;
        }
        if (user.Length == 0)
        {
            Warn("Lütfen bir kullanıcı adı girin.");
            return;
        }

        OpenChild(new ClientForm(host, port, user));
    }

    /// <summary>Seçilen pencereyi açar; başlangıç ekranını gizler ve kapanınca uygulamayı sonlandırır.</summary>
    private void OpenChild(Form child)
    {
        Hide();
        using (child)
        {
            child.ShowDialog();
        }
        Close();
    }

    private bool TryGetPort(out int port)
    {
        if (int.TryParse(txtPort.Text.Trim(), out port) && port is > 0 and <= 65535)
        {
            return true;
        }
        Warn("Port 1-65535 aralığında geçerli bir sayı olmalıdır.");
        return false;
    }

    private void Warn(string message) =>
        MessageBox.Show(this, message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
}
