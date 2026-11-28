using System.Net;
using System.Net.Sockets;

namespace YMH219_ChatApp;

/// <summary>
/// Basit bir TCP sohbet sunucusu. Birden fazla istemciyi kabul eder,
/// gelen mesajları tüm istemcilere yayınlar (broadcast) ve bağlı istemci
/// listesini yönetir. Arayüzle olay (event) üzerinden haberleşir.
/// </summary>
public sealed class ChatServer
{
    private TcpListener? _listener;
    private CancellationTokenSource? _cts;
    private readonly List<ClientConnection> _clients = new();
    private readonly object _clientsLock = new();

    /// <summary>Özel mesaj komutu: <c>/pm kullanıcı mesaj</c></summary>
    public const string PrivateMessageCommand = "/pm ";

    public bool IsRunning { get; private set; }

    /// <summary>Sunucu günlüğüne (log) yazılacak bilgi mesajları.</summary>
    public event Action<string>? Log;

    /// <summary>Bağlı istemci listesi değiştiğinde tetiklenir.</summary>
    public event Action? ClientsChanged;

    /// <summary>Bağlı istemcilerin kullanıcı adı + uç nokta bilgisini verir.</summary>
    public IReadOnlyList<string> GetClientInfos()
    {
        lock (_clientsLock)
        {
            return _clients
                .Select(c => $"{c.Username}  [{c.RemoteEndPoint}]  ({c.ConnectedAt:HH:mm:ss})")
                .ToList();
        }
    }

    /// <summary>Sunucuyu belirtilen portta dinlemeye başlatır.</summary>
    public void Start(int port)
    {
        _listener = new TcpListener(IPAddress.Any, port);
        _listener.Start();
        IsRunning = true;
        _cts = new CancellationTokenSource();
        Log?.Invoke($"Sunucu başlatıldı. {port} portunda dinlemede.");
        _ = AcceptLoopAsync(_cts.Token);
    }

    /// <summary>Sunucuyu durdurur ve tüm bağlantıları kapatır.</summary>
    public void Stop()
    {
        if (!IsRunning)
        {
            return;
        }

        IsRunning = false;
        _cts?.Cancel();
        try { _listener?.Stop(); } catch { /* yoksay */ }

        lock (_clientsLock)
        {
            foreach (ClientConnection c in _clients)
            {
                c.Dispose();
            }
            _clients.Clear();
        }

        ClientsChanged?.Invoke();
        Log?.Invoke("Sunucu durduruldu.");
    }

    private async Task AcceptLoopAsync(CancellationToken token)
    {
        while (!token.IsCancellationRequested)
        {
            TcpClient tcp;
            try
            {
                tcp = await _listener!.AcceptTcpClientAsync(token);
            }
            catch (OperationCanceledException)
            {
                break; // Stop çağrıldı.
            }
            catch (Exception)
            {
                break; // Dinleyici kapandı.
            }

            _ = HandleClientAsync(tcp, token);
        }
    }

    private async Task HandleClientAsync(TcpClient tcp, CancellationToken token)
    {
        var conn = new ClientConnection(tcp);
        try
        {
            // İlk satır kullanıcı adıdır.
            string? username = await conn.Reader.ReadLineAsync(token);
            if (string.IsNullOrWhiteSpace(username))
            {
                conn.Dispose();
                return;
            }

            conn.Username = username.Trim();
            lock (_clientsLock)
            {
                _clients.Add(conn);
            }
            ClientsChanged?.Invoke();
            Log?.Invoke($"{conn.Username} bağlandı ({conn.RemoteEndPoint}).");
            Broadcast(Format("Sistem", $"{conn.Username} sohbete katıldı."));

            // Sonraki her satır bir sohbet mesajı veya "/pm" komutudur.
            string? line;
            while ((line = await conn.Reader.ReadLineAsync(token)) != null)
            {
                if (line.StartsWith(PrivateMessageCommand, StringComparison.OrdinalIgnoreCase))
                {
                    SendPrivateMessage(conn, line);
                }
                else
                {
                    Broadcast(Format(conn.Username, line));
                }
            }
        }
        catch (OperationCanceledException)
        {
            // Sunucu durduruluyor.
        }
        catch (Exception ex)
        {
            Log?.Invoke($"İstemci bağlantı hatası ({conn.Username}): {ex.Message}");
        }
        finally
        {
            lock (_clientsLock)
            {
                _clients.Remove(conn);
            }
            conn.Dispose();
            ClientsChanged?.Invoke();
            Log?.Invoke($"{conn.Username} ayrıldı.");
            Broadcast(Format("Sistem", $"{conn.Username} sohbetten ayrıldı."));
        }
    }

    /// <summary>Bir satırı bağlı tüm istemcilere gönderir.</summary>
    public void Broadcast(string line)
    {
        List<ClientConnection> snapshot;
        lock (_clientsLock)
        {
            snapshot = _clients.ToList();
        }

        foreach (ClientConnection c in snapshot)
        {
            try
            {
                c.Send(line);
            }
            catch
            {
                // Yazılamayan istemci okuma döngüsünde zaten temizlenecek.
            }
        }
    }

    /// <summary>
    /// "/pm kullanıcı mesaj" komutunu işler. Mesaj yalnızca hedef kullanıcıya ve
    /// gönderene iletilir (isteğe bağlı geliştirme: özel mesaj).
    /// </summary>
    private void SendPrivateMessage(ClientConnection sender, string line)
    {
        string[] parts = line.Split(' ', 3, StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length < 3)
        {
            TrySend(sender, Format("Sistem", "Kullanım: /pm <kullanıcı> <mesaj>"));
            return;
        }

        string targetName = parts[1];
        ClientConnection? target;
        lock (_clientsLock)
        {
            target = _clients.FirstOrDefault(c =>
                string.Equals(c.Username, targetName, StringComparison.OrdinalIgnoreCase));
        }

        if (target is null)
        {
            TrySend(sender, Format("Sistem", $"'{targetName}' adlı kullanıcı bulunamadı."));
            return;
        }

        string text = Format($"{sender.Username} → {target.Username} (özel)", parts[2]);
        TrySend(target, text);
        if (!ReferenceEquals(target, sender))
        {
            TrySend(sender, text); // gönderen de kendi özel mesajını görsün
        }
        Log?.Invoke($"Özel mesaj: {sender.Username} → {target.Username}");
    }

    private static void TrySend(ClientConnection connection, string line)
    {
        try
        {
            connection.Send(line);
        }
        catch
        {
            // Yazılamayan istemci okuma döngüsünde zaten temizlenecek.
        }
    }

    /// <summary>Mesajları zaman damgasıyla standart biçime getirir.</summary>
    public static string Format(string sender, string text) =>
        $"[{DateTime.Now:HH:mm:ss}] {sender}: {text}";
}
