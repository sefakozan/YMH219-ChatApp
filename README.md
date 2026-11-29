# ChatApp — TCP İstemci-Sunucu Sohbet Uygulaması

**YMH219 Nesne Tabanlı Programlama  ·  3. Ödev  ·  C# / .NET 8  ·  Windows Forms**

Nesne Tabanlı Programlama (YMH 219) dersi ek uygulama ödevi (3. Ödev) kapsamında
geliştirilmiş, TCP/IP tabanlı bir istemci-sunucu sohbet uygulamasıdır. Tek bir
uygulama hem **sunucu** hem de **istemci** olarak çalışabilir; sunucu birden fazla
istemciyi kabul edip gelen mesajları tüm katılımcılara yayınlar.

## Kullanılan Teknolojiler ve NuGet Paketleri

- C# / .NET 8 (`net8.0-windows`)
- Windows Forms
- `System.Net.Sockets` (`TcpListener`, `TcpClient`, `NetworkStream`)
- `StreamReader` / `StreamWriter` ile satır tabanlı protokol
- Asenkron işlemler (`async` / `await`)
- Ek NuGet paketi kullanılmamıştır.

## Kurulum ve Çalıştırma

1. `YMH219-ChatApp.csproj` dosyasını Visual Studio 2022 ile açın (.NET 8 SDK gerekir).
2. `F5` ile çalıştırın. Açılan başlangıç ekranında port (varsayılan **5000**),
   sunucu adresi ve kullanıcı adı alanları bulunur.
3. **Sunucu olarak başlatmak için:** Bir pencerede "Sunucu Olarak Başlat" deyin,
   ardından "Sunucuyu Başlat" butonuna basın.
4. **İstemci olarak bağlanmak için:** Uygulamanın ikinci bir kopyasını (veya başka
   makinede) çalıştırın, kullanıcı adını girip "İstemci Olarak Bağlan" deyin,
   sonra "Bağlan" butonuna basın.
5. Aynı makinede test için sunucu adresi `127.0.0.1` kullanılır. Farklı
   makinelerde sunucunun yerel IP adresi girilmelidir (güvenlik duvarı izni gerekebilir).

```bash
dotnet run --project YMH219-ChatApp.csproj
```

## Temel Özellikler

- Aynı bilgisayarda veya yerel ağda çalışabilen bir **sunucu** ve en az bir
  **istemci** bulunur. Birden fazla istemci aynı anda sohbete katılabilir.
- İstemci bir **kullanıcı adı** ile bağlanır.
- Gönderilen ve alınan tüm mesajlar arayüzde **zaman bilgisiyle**
  (`[HH:mm:ss] kullanıcı: mesaj`) gösterilir.
- **Bağlan**, **Mesaj Gönder** ve **Bağlantıyı Kes** işlevleri bulunur.
- Bağlantı hataları (ör. sunucu kapalı) uygulamayı kapatmadan kullanıcıya bildirilir.
- Sunucu tarafında bağlanan istemcilerin kullanıcı adı, uç noktası ve bağlanma
  zamanı listelenir.

### İsteğe Bağlı Geliştirmeler

- Birden fazla istemci aynı odaya katılabilir (çoklu yayın / broadcast).
- Sunucu da sohbete mesaj gönderebilir.
- Katılma/ayrılma sistem mesajları olarak yayınlanır.
- **Özel mesaj:** `/pm kullanıcı mesaj` komutu ile mesaj yalnızca hedef kullanıcıya
  (ve gönderene) iletilir. Kullanıcı bulunamazsa gönderene sistem mesajı döner.
- **Mesaj geçmişinin kaydedilmesi:** İstemci penceresindeki "Geçmişi Kaydet (.txt)"
  butonu ile sohbet geçmişi bir metin dosyasına yazılır.

## Sınıf ve Mimari Tasarımı

| Tür | Sorumluluk |
|-----|------------|
| `ChatServer` | TCP dinleme, istemci kabulü, yayın ve istemci yönetimi |
| `ClientConnection` | Sunucu tarafında tek bir istemci bağlantısı |
| `ChatClient` | İstemci tarafı bağlantı ve asenkron mesaj alma |
| `StartForm` | Sunucu/istemci modu seçimi |
| `ServerForm` | Sunucu arayüzü, günlük ve bağlı istemci listesi |
| `ClientForm` | İstemci arayüzü, mesajlaşma ve durum gösterimi |

> Ağ olayları arka plan iş parçacıklarından geldiği için arayüz güncellemeleri
> `BeginInvoke` ile UI iş parçacığına güvenli şekilde aktarılır.

## Ekran Görüntüleri

| Sunucu penceresi | İstemci penceresi |
|---|---|
| ![Sunucu penceresi](screenshots/sunucu.png) | ![İstemci penceresi](screenshots/istemci.png) |

## Bilinen Sınırlamalar ve Geliştirme Notları

- Mesajlar şifrelenmeden düz metin olarak iletilir (ders kapsamı gereği).
- Özel mesaj komutunda kullanıcı adı tek kelime olmalıdır (boşluk içeren adlar
  `/pm` ile hedeflenemez).
- Farklı makineler arasında kullanımda güvenlik duvarında ilgili portun açık olması gerekir.

## Öğrenci Bilgileri

- **Ad Soyad:** Muhammet Sefa Kozan
- **Öğrenci No:** 250541057
