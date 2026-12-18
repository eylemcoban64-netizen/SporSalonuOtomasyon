# Kurulum ve Çalıştırma Kılavuzu

Bu kılavuz, **Spor Salonu Otomasyonu** projesini temiz bir makinede kurup çalıştırmak için gereken adımları içerir.

## 1. Gereksinimler

| Bileşen | Sürüm / Not |
|---|---|
| İşletim sistemi | Windows 10 / 11 (x64) |
| SQL Server | SQL Server Express, varsayılan örnek adı `.\SQLEXPRESS` (geliştirme: SQL Server 2025 Express 17.0) |
| SQL komut satırı | `sqlcmd` (SQL Server yönetim araçlarıyla birlikte gelir) |
| Geliştirme ortamı | Visual Studio 2026 Community (`.NET masaüstü geliştirme` iş yükü) veya .NET 10 SDK |
| Kimlik doğrulama | Windows Kimlik Doğrulaması (`Integrated Security=True`) — ekstra bir SQL kullanıcısı/şifre gerekmez |

> Proje klasöründe `GymOtomasyonDB` adlı eski/başka bir veritabanı varsa ona **dokunulmaz**; tüm betikler yalnızca `SporSalonuOtomasyonDB` üzerinde çalışır.

## 2. Veritabanının Kurulması

Proje kök klasöründe (PowerShell veya Komut İstemi) aşağıdaki komutları **sırayla** çalıştırın:

```powershell
sqlcmd -S '.\SQLEXPRESS' -E -C -I -b -f 65001 -i Database\01_CreateDatabase.sql
sqlcmd -S '.\SQLEXPRESS' -E -C -I -b -f 65001 -i Database\02_Tables.sql
sqlcmd -S '.\SQLEXPRESS' -E -C -I -b -f 65001 -i Database\03_Indexes.sql
sqlcmd -S '.\SQLEXPRESS' -E -C -I -b -f 65001 -i Database\04_StoredProcedures.sql
sqlcmd -S '.\SQLEXPRESS' -E -C -I -b -f 65001 -i Database\05_Triggers.sql
sqlcmd -S '.\SQLEXPRESS' -E -C -I -b -f 65001 -i Database\06_SeedData.sql
```

| Dosya | İçerik |
|---|---|
| `01_CreateDatabase.sql` | `SporSalonuOtomasyonDB` veritabanını oluşturur (yoksa). |
| `02_Tables.sql` | 6 tablo, PK/FK, CHECK, UNIQUE, DEFAULT kısıtları ve kalıcı hesaplanan `ToplamTutar` sütunu. |
| `03_Indexes.sql` | PK dışı 3 arama index'i + 2 tekil filtered index. |
| `04_StoredProcedures.sql` | 6 tablo × 4 işlem = 24 CRUD stored procedure (`CREATE OR ALTER`). |
| `05_Triggers.sql` | `Uyeler`, `Satislar`, `GirisLogları` için 9 AFTER trigger + `Egitmenler` için 1 INSTEAD OF DELETE trigger. |
| `06_SeedData.sql` | Sunum/demo için örnek veriler (tablo boşsa eklenir): 6 paket, 4 eğitmen, 8 üye, 7 satış, 7 giriş logu, 1 örnek arşiv kaydı. |

### Testleri çalıştırma (isteğe bağlı)

```powershell
sqlcmd -S '.\SQLEXPRESS' -E -C -I -b -f 65001 -i Database\07_TestScenarios.sql
```

- Pozitif testler tek transaction içinde çalışır ve sonunda `ROLLBACK` ile geri alınır.
- Beklenen hata testleri kendi `TRY/CATCH` bloklarında doğrulanır.
- Beklenen sonuç: **32 test / 32 başarılı / 0 başarısız** (çıktı örneği: `Docs/test-output.txt`).

### `sqlcmd` parametreleri neden gerekli?

| Parametre | Açıklama |
|---|---|
| `-S '.\SQLEXPRESS'` | Yerel SQL Server Express örneği. Farklı sunucu için değiştirin. |
| `-E` | Windows Kimlik Doğrulaması. |
| `-C` | Sunucu sertifikasını güvenilir kabul eder (şifreli bağlantıda gerekir). |
| `-I` | `QUOTED_IDENTIFIER ON` — kalıcı hesaplanan (`PERSISTED`) sütunlar için zorunludur. |
| `-b` | Hata durumunda script hata koduyla sonlanır. |
| `-f 65001` | UTF-8 dosya kodlaması — Türkçe karakterlerin doğru okunmasını sağlar. |

## 3. Uygulamayı Çalıştırma

### Visual Studio ile

1. `SporSalonuOtomasyon.sln` dosyasını Visual Studio 2026 ile açın.
2. Çözümün NuGet paketlerini geri yüklemesini bekleyin (`Microsoft.Data.SqlClient`, `Microsoft.Bcl.Cryptography`, `System.Configuration.ConfigurationManager`).
3. Başlangıç projesi `src\SporSalonuOtomasyon` olarak seçili gelir; **F5** veya **Ctrl+F5** ile çalıştırın.

### Komut satırı ile

```powershell
dotnet build SporSalonuOtomasyon.sln -c Debug
dotnet run --project src\SporSalonuOtomasyon
```

Derlenmiş uygulama:
`src\SporSalonuOtomasyon\bin\Debug\net10.0-windows\SporSalonuOtomasyon.exe`

## 4. `App.config` ve Bağlantı Dizesi

Bağlantı bilgisi `src\SporSalonuOtomasyon\App.config` dosyasındaki `connectionStrings` bölümünden okunur:

```xml
<connectionStrings>
  <add name="SporSalonuConnectionString"
       connectionString="Data Source=.\SQLEXPRESS;Initial Catalog=SporSalonuOtomasyonDB;Integrated Security=True;TrustServerCertificate=True;Encrypt=False;"
       providerName="Microsoft.Data.SqlClient" />
</connectionStrings>
```

- Derleme sırasında bu dosya çıktı klasörüne `SporSalonuOtomasyon.dll.config` olarak kopyalanır; uygulama ayarı buradan okur.
- **Farklı sunucu/veritabanı kullanacaksanız** yalnızca `App.config` içindeki `Data Source` ve `Initial Catalog` değerlerini değiştirip yeniden derleyin.
- Uygulama tüm SQL işlemlerini `SqlConnection` + `SqlCommand` (`CommandType.StoredProcedure`) ile ve yalnızca stored procedure'ler üzerinden yapar; sorgular parametrelidir.

## 5. İlk Açılış ve Kullanım

1. **Giriş ekranı** açılır; `App.config`'ten okunan sunucu, veritabanı ve kimlik doğrulama bilgisi gösterilir.
2. **Bağlan ve Devam Et** düğmesine tıklanır. Bağlantı ve `SporSalonuOtomasyonDB` erişimi denenir; başarısızsa ekranda kırmızı uyarı çıkar ve ana ekrana geçilmez.
3. Bağlantı başarılıysa **Yönetim Paneli** açılır. Sol menüdeki sayfalar:
   - **Genel Bakış** — özet kartlar, son satışlar ve son giriş hareketleri
   - **Üyelik Paketleri**, **Eğitmenler**, **Üyeler**, **Satışlar**, **Giriş Logları**, **Silinen Kayıtlar** — liste + arama + ekle/düzenle/sil formu
4. Her ekranda ortak akış:
   - Listeden satır seçince form **Düzenleme** moduna geçer; **+ Yeni Kayıt** formu temizler.
   - **Kaydet** → ekleme veya güncelleme yapar, işlem sonucu `MessageBox` ile bildirilir.
   - **Sil** → önce onay sorar; silme işlemi trigger tarafından arşivlenir (Eğitmenler'de kayıt fiziksel silinmez, pasife alınır).
   - **Ara / Temizle** → ilgili tablodaki arama prosedürünü çağırır.
   - Veritabanı kuralı ihlalleri (ör. pasif paketle üye ekleme) kullanıcıya Türkçe hata mesajıyla gösterilir.

## 6. Sık Karşılaşılan Sorunlar

| Belirti | Çözüm |
|---|---|
| Giriş ekranında bağlantı hatası | SQL Server (`MSSQL$SQLEXPRESS`) hizmetinin çalıştığını kontrol edin: `Get-Service 'MSSQL$SQLEXPRESS'`. Sunucu adı farklıysa `App.config` içindeki `Data Source` değerini güncelleyin. |
| "App.config içinde 'SporSalonuConnectionString' adlı bağlantı dizesi bulunamadı" | Uygulamayı proje klasöründen `dotnet run` ile veya Visual Studio'dan çalıştırın; `SporSalonuOtomasyon.dll.config` dosyasının exe ile aynı klasörde olduğundan emin olun. |
| Betik çalışırken `QUOTED_IDENTIFIER` / hesaplanan sütun hatası | `sqlcmd` komutuna `-I` parametresini ekleyin (veya SSMS'te `SET QUOTED_IDENTIFIER ON`). |
| Türkçe karakterler bozuk görünüyor | `sqlcmd` komutuna `-f 65001` ekleyin; SQL dosyalarını UTF-8 olarak kaydedin. |
| "Veritabanı zaten mevcut" / nesne zaten var uyarıları | Betikler tekrar çalıştırılabilir; `01`, `03`, `04`, `05`, `06` mevcut nesneleri bozmadan günceller. |
| Temiz kurulum isteği | `DROP DATABASE SporSalonuOtomasyonDB;` (veya SSMS'ten silin) ardından 2. bölümdeki 6 betiği yeniden çalıştırın. |

## 7. Proje Klasör Yapısı

```text
├── Readme.md                      # Canlı plan / durum panosu
├── SporSalonuOtomasyon.sln
├── Database/                      # 01–07 SQL betikleri
├── Docs/
│   ├── KURULUM.md                 # Bu kılavuz
│   ├── SUNUM_NOTLARI.md           # Sunum akışı ve konuşma notları
│   ├── test-output.txt            # SQL test çıktısı (32/32)
│   └── screenshots/               # Uygulama ekran görüntüleri
└── src/SporSalonuOtomasyon/       # WinForms uygulaması (.NET 10)
    ├── App.config
    ├── Program.cs
    ├── Data/                      # Db.cs, Secenek.cs
    ├── Forms/                     # LoginForm, MainForm
    └── Controls/                  # Genel Bakış + 6 CRUD ekranı
```
