using System.Net.Sockets;
using System.Text;

namespace YMH219_ChatApp;

/// <summary>
/// Sunucuya bağlanan sohbet istemcisi. Bağlantı ve mesaj alma işlemleri
/// asenkron yürütülür; olaylar arayüze iletilir.
/// </summary>
public sealed class ChatClient
{
    private TcpClient? _tcp;
    private StreamReader? _reader;
    private StreamWriter? _writer;
    private CancellationTokenSource? _cts;

    public bool IsConnected { get; private set; }

    /// <summary>Sunucudan tam bir satır alındığında tetiklenir.</summary>
    public event Action<string>? MessageReceived;

    /// <summary>Bağlantı durumu / hata bilgisi.</summary>
    public event Action<string>? Status;

    /// <summary>Bağlantı koptuğunda tetiklenir.</summary>
    public event Action? Disconnected;

    /// <summary>
    /// Sunucuya bağlanır ve kullanıcı adını gönderir.
    /// Başarısızlık durumunda <see cref="SocketException"/> vb. fırlatır;
    /// çağıran taraf bunu yakalayıp kullanıcıya bildirmelidir.
    /// </summary>
    public async Task ConnectAsync(string host, int port, string username)
    {
        _tcp = new TcpClient();
        await _tcp.ConnectAsync(host, port);

        NetworkStream stream = _tcp.GetStream();
        _reader = new StreamReader(stream, Encoding.UTF8);
        _writer = new StreamWriter(stream, Encoding.UTF8) { AutoFlush = true };

        await _writer.WriteLineAsync(username);

        IsConnected = true;
        _cts = new CancellationTokenSource();
        Status?.Invoke($"{host}:{port} adresine bağlanıldı.");
        _ = ReceiveLoopAsync(_cts.Token);
    }

    private async Task ReceiveLoopAsync(CancellationToken token)
    {
        try
        {
            string? line;
            while ((line = await _reader!.ReadLineAsync(token)) != null)
            {
                MessageReceived?.Invoke(line);
            }
        }
        catch (OperationCanceledException)
        {
            // Kullanıcı bağlantıyı kesti.
        }
        catch (Exception ex)
        {
            Status?.Invoke($"Bağlantı hatası: {ex.Message}");
        }
        finally
        {
            IsConnected = false;
            Disconnected?.Invoke();
        }
    }

    /// <summary>Sunucuya bir mesaj gönderir.</summary>
    public void Send(string text)
    {
        if (!IsConnected || _writer is null)
        {
            return;
        }
        _writer.WriteLine(text);
    }

    /// <summary>Bağlantıyı kapatır.</summary>
    public void Disconnect()
    {
        if (!IsConnected && _tcp is null)
        {
            return;
        }

        IsConnected = false;
        _cts?.Cancel();
        try { _writer?.Dispose(); } catch { }
        try { _reader?.Dispose(); } catch { }
        try { _tcp?.Close(); } catch { }
        _tcp = null;
    }
}
