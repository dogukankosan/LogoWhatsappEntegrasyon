# Logo Raporlama Servisi

Logo ERP için sipariş bilgilendirme ve raporlama çözümü. Siparişleri Logo veritabanından okur, PDF üretir, e-posta ve WhatsApp (Twilio) üzerinden müşteriye gönderir; web tarafında sipariş onay / mutabakat sayfaları sunar.

<img width="1077" height="705" alt="wp" src="https://github.com/user-attachments/assets/83147ba8-06ae-4b31-9c03-71470acc0fc0" />

## Projeler

| Proje | Açıklama |
|---|---|
| `DKNotificationUI` | WinForms (DevExpress) yönetim arayüzü |
| `DKNotificationService` | Arka planda çalışan Windows servisi (`DKService`) |
| `DKNotificationWeb` | ASP.NET MVC sipariş onay / mutabakat sayfaları |
| `DKSetup` | Visual Studio Installer kurulum projesi |

## Gereksinimler

- Visual Studio 2019+ (.NET Framework 4.8)
- DevExpress WinForms
- MS SQL Server (Logo veritabanı)
- Microsoft Visual Studio Installer Projects eklentisi (setup için)

## Kurulum

1. Çözümü (`LogoRaporlamaServisi.sln`) açın, NuGet paketlerini geri yükleyin (Restore).
2. `DKNotificationUI/Database/SettingsDB.db` dosyası boş ayar veritabanıdır. Derleme çıktısında `Database/SettingsDB.db` olarak bulunmalıdır (setup projesi bunu otomatik kopyalar; elle çalıştırırken `bin/Debug/Database/` altına kopyalayın).
3. Uygulamayı açın ve varsayılan kullanıcıyla giriş yapın: **admin / admin**. İlk girişten sonra **Kullanıcı Ayarları** ekranından değiştirin.
4. Arayüzden sırasıyla SQL bağlantısı, firma, mail, WhatsApp ve web servis ayarlarını girin.
5. Web projesi için `DKNotificationWeb/Web.config` içindeki `DBConnection` bağlantı cümlesini kendi sunucunuza göre düzenleyin.

## Güvenlik notları

- Repoda hiçbir gerçek şifre, token veya bağlantı bilgisi bulunmaz; tüm ayarlar kurulumdan sonra arayüzden girilir.
- Ayar veritabanındaki hassas alanlar AES ile şifrelenir. Kendi kurulumunuzda `EncryptionHelper` sınıflarındaki anahtar/IV değerlerini değiştirmeniz önerilir (UI, Service ve Web projelerinde aynı olmalıdır).

## Geliştirici

Doğukan Koşan — [github.com/dogukankosan](https://github.com/dogukankosan)
