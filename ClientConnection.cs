using System.Net;
using System.Net.Sockets;
using System.Text;

namespace YMH219_ChatApp;

/// <summary>
/// Sunucu tarafında bağlı tek bir istemciyi temsil eder.
/// Okuma asenkron, yazma ise kilit altında eşzamanlı yapılır
/// (birden fazla yayından gelen eşzamanlı yazmaları güvenli kılmak için).
/// </summary>
public sealed class ClientConnection : IDisposable
{
    private readonly TcpClient _tcp;
    private readonly object _writeLock = new();

    public StreamReader Reader { get; }
    public StreamWriter Writer { get; }

    /// <summary>İstemcinin seçtiği kullanıcı adı (ilk satırda alınır).</summary>
    public string Username { get; set; } = "(bilinmiyor)";

    public DateTime ConnectedAt { get; } = DateTime.Now;

    public EndPoint? RemoteEndPoint => _tcp.Client.RemoteEndPoint;

    public ClientConnection(TcpClient tcp)
    {
        _tcp = tcp;
        NetworkStream stream = tcp.GetStream();
        Reader = new StreamReader(stream, Encoding.UTF8);
        Writer = new StreamWriter(stream, Encoding.UTF8) { AutoFlush = true };
    }

    /// <summary>Bu istemciye tek satırlık bir mesaj gönderir (iş parçacığı güvenli).</summary>
    public void Send(string line)
    {
        lock (_writeLock)
        {
            Writer.WriteLine(line);
        }
    }

    public void Dispose()
    {
        try { _tcp.Close(); } catch { /* bağlantı zaten kapalı olabilir */ }
    }
}
