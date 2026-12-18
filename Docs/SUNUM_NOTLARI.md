# Sunum Notları ve Demo Akışı

Bu belge, **Spor Salonu Otomasyonu** projesinin sunumu sırasında izlenecek akışı, konuşma notlarını ve olası sorulara kısa yanıtları içerir. Tahmini süre: **8–10 dakika**.

---

## 1. Açılış (30 sn)

> "Bu proje, yerel SQL Server üzerinde 3N kurallarına uygun bir spor salonu otomasyon veritabanı ve bu veritabanını stored procedure'ler üzerinden kullanan bir C# WinForms uygulamasıdır. Veritabanı tarafında tüm iş kuralları stored procedure ve trigger'larla güvence altına alınmıştır; uygulama tarafında ise yönetim paneli üzerinden ekleme, listeleme, güncelleme, silme, arama ve arşivleme işlemleri yapılabilmektedir."

- Veritabanı: `SporSalonuOtomasyonDB` (`.\SQLEXPRESS`, SQL Server 2025 Express, Windows Kimlik Doğrulaması)
- 6 tablo, 24 stored procedure, 10 trigger, 5 index
- Uygulama: .NET 10 WinForms, `Microsoft.Data.SqlClient`, `App.config` bağlantı dizesi

## 2. Veritabanı Tasarımı (2 dk)

### Tablolar ve 3N (3NF) gerekçesi

| Tablo | Rolü | Önemli noktalar |
|---|---|---|
| `UyelikPaketleri` | Paket tanımları | Paket adı tekil; `SureAy`, `Fiyat`, `Aktif` |
| `Egitmenler` | Eğitmen kayıtları | T.C. ve e-posta tekil; `UzmanlikAlani` |
| `Uyeler` | Üye kayıtları | `UyelikPaketID` ve `EgitmenID` yabancı anahtarları; paket/eğitmen bilgisi tekrar edilmez |
| `Satislar` | Satış işlemleri | `BirimFiyat` satış anındaki fiyatı (tarihsel işlem gerçeği) saklar; `ToplamTutar` kalıcı hesaplanan (`PERSISTED`) sütundur |
| `GirisLogları` | Giriş/çıkış hareketleri | Üye ile FK; `KalisDakika` hesaplanır |
| `SilinenKayitArsivi` | Silme arşivi | `KayitVerisi` JSON, `ISJSON` CHECK kısıtıyla doğrulanır |

### Konuşma notları

- Her tablo yalnızca kendi varlığına ait alanları tutar; paket adı, eğitmen adı, üye adı gibi bilgiler ilişkili tablolardan **ID (FK)** ile gelir → **tekrar veri yok**.
- `Satislar`'da ürün fiyatı ve süresi tekrar edilmez; yalnızca satış anındaki **birim fiyat** işlem gerçeği olarak saklanır. Toplam tutar sütundan hesaplanır.
- Kısıt sayıları: **2 PK, 6 FK, 1 UNIQUE (PK dışı), 24 CHECK, 20 DEFAULT**; 2 tekil filtered index (`UX_Egitmenler_Eposta`, `UX_Uyeler_Eposta`).
- Kalıcı hesaplanan sütun için `SET QUOTED_IDENTIFIER ON` gerekir (`sqlcmd -I`).

### PK dışı index'ler

| Index | Tablo | Amaç |
|---|---|---|
| `IX_Uyeler_AdSoyad` | `Uyeler` (Soyad, Ad + INCLUDE) | Ad/soyad aramaları |
| `IX_Satislar_SatisTarihi` | `Satislar` (SatisTarihi DESC + INCLUDE) | Tarihe göre güncel satış sorguları |
| `IX_GirisLoglari_Uye_GirisZamani` | `GirisLogları` (UyeID, GirisZamani DESC + INCLUDE) | Üye bazlı giriş geçmişi |

## 3. Stored Procedure'ler (1 dk)

Her tablo için 4 prosedür — toplam **24**:

`sp_<Tablo>_Ekle`, `sp_<Tablo>_Listele`, `sp_<Tablo>_Guncelle`, `sp_<Tablo>_Sil`

- Tümü `CREATE OR ALTER` ile tekrar çalıştırılabilir, parametreli (`NVARCHAR`, `INT`, `DECIMAL`, `BIT`, `DATETIME2`).
- `Listele` prosedürleri tabloları ilişkili adlarla (`PaketAdi`, `EgitmenAdSoyad`, `KalisDakika` vb.) döndürür; isteğe bağlı `@Arama` parametresi alır.
- İş kuralları ve doğrulamalar prosedür içinde `THROW` ile anlamlı Türkçe mesajlarla yapılır (ör. `50241`: bağlı kaydı olan üye silinemez).
- `Ekle` prosedürleri yeni kayıt kimliğini (`SCOPE_IDENTITY`) döndürür.

## 4. Trigger'lar (2 dk)

| Tablo | Trigger'lar | Görev |
|---|---|---|
| `Uyeler` | `TR_Uyeler_Ekle`, `TR_Uyeler_Guncelle`, `TR_Uyeler_Sil` | Pasif paket/eğitmenle üye eklemeyi engeller (51001); pasife geçişi engeller (51002), üye pasife alınınca açık girişi otomatik kapatır; silmede JSON arşivler |
| `Satislar` | `TR_Satislar_Ekle`, `TR_Satislar_Guncelle`, `TR_Satislar_Sil` | Yalnızca aktif üye/paket/eğitmenle satış (51101); pasife geçişi engeller (51102); silmede JSON arşivler |
| `GirisLogları` | `TR_GirisLogları_Ekle`, `TR_GirisLogları_Guncelle`, `TR_GirisLogları_Sil` | Aktif üye + üyelik tarih aralığı (51201/51211); ikinci açık girişi engeller (51202/51212); silmede JSON arşivler |
| `Egitmenler` | `TR_Egitmenler_InsteadOfSilme` (**INSTEAD OF DELETE**) | Kaydı fiziksel silmez; `Aktif = 0` yapar ve `INSTEAD_OF_DELETE` türüyle arşivler |

### Konuşma notları

- **9 AFTER trigger** (3 tablo × INSERT/UPDATE/DELETE) + **1 INSTEAD OF DELETE** = **10 trigger**.
- Silme trigger'ları kaydın tamamını `FOR JSON PATH` ile `SilinenKayitArsivi.KayitVerisi` alanına yazar; `KayitOzeti` ve `SilenKullanici` (`SUSER_SNAME()`) otomatik doldurulur.
- Eğitmen neden fiziksel silinmiyor? Eğitmenin geçmiş satış/üye kayıtları korunur; böylece tarihsel veri bozulmaz.
- Trigger'lar uygulama dışından (ör. SSMS'ten elle yapılan işlemlerde de) kuralları zorunlu kılar.

## 5. SQL Testleri (1 dk)

- `Database/07_TestScenarios.sql` → **32 test / 32 başarılı / 0 başarısız** (`Docs/test-output.txt`)
- Pozitif testler tek transaction + `ROLLBACK` ile çalışır, veritabanında değişiklik bırakmaz.
- Negatif testler beklenen hata kodlarını doğrular:

| Kod | Anlamı |
|---|---|
| `50021` / `50241` | Bağlı kaydı olan paket / üye silinemez (FK koruması) |
| `50504` | Geçersiz JSON ile arşiv kaydı eklenemez |
| `50105` / `50206` | Tekrarlanan T.C. kimlik numarası |
| `51001` / `51101` / `51201` | Pasif paket/eğitmen/üye veya tarih aralığı dışı engeli |
| `51202` | Aynı üyenin ikinci açık girişi engeli |

- Demo veriler: `06_SeedData.sql` (6 paket, 4 eğitmen, 8 üye, 7 satış, 7 giriş logu, 1 örnek arşiv).

## 6. Uygulama Demo Akışı (3–4 dk)

Uygulama açıkken sırayla:

1. **Giriş ekranı** (`Docs/screenshots/01_giris_ekrani.png`): `App.config`'ten okunan sunucu/veritabanı bağlantı bilgisi gösterilir. **Bağlan ve Devam Et** → "Yönetim Paneli" açılır.
2. **Genel Bakış** (`02_genel_bakis.png`): 8 özet kart (toplam üye, aktif üye/eğitmen/paket, toplam satış tutarı, bugünkü giriş, açık giriş, arşiv kaydı) + son satışlar ve son giriş hareketleri. Veriler stored procedure'lerden gelir.
3. **Üyelik Paketleri** (`03_uyelik_paketleri.png`): Listeyi gösterin. Yeni paket ekleyin:
   - **+ Yeni Kayıt** → Paket Adı: `Demo Paket`, Süre: `2`, Fiyat: `1500`, Açıklama: kısa metin → **Kaydet** → "Yeni üyelik paketi eklendi (PaketID = …)" (`09_ekleme_basarili.png`).
   - Yeni satır otomatik seçilir ve form **Düzenleme — Paket #…** moduna geçer. Bir alanı değiştirip **Kaydet** → güncelleme mesajı.
   - **Sil** → onay penceresi (`11_silme_onayi.png`) → **Evet** → silindi mesajı.
4. **Eğitmenler** (`04_egitmenler.png`): "Sil" dendiğinde fiziksel silme olmadığını, `INSTEAD OF DELETE` trigger'ının eğitmeni pasife alıp arşivlediğini anlatın.
5. **Üyeler** (`05_uyeler.png`) — **trigger hata örneği**:
   - **+ Yeni Kayıt** → T.C.: `10000000009`, Ad: `Test`, Soyad: `Kullanici`, Telefon: `0555 123 45 67`.
   - Üyelik Paketi olarak `Eski Kampanya (Pasif)` seçin → **Kaydet** → **Veritabanı Hatası: "Pasif bir üyelik paketi veya pasif bir eğitmen ile yeni üye kaydı yapılamaz."** (`12_tetikleyici_hata_51001.png`).
   - Paketi `Aylık Fitness` yapıp **Kaydet** → "Yeni üye kaydedildi (UyeID = …). Üyelik bitiş tarihi, paket süresine göre veritabanında otomatik hesaplandı." (`13_uye_eklendi.png`).
   - **Sil** → onay penceresinde trigger'ın kaydı JSON olarak arşivleyeceği yazar (`14_uye_silme_onayi.png`) → **Evet** → silindi mesajı.
6. **Silinen Kayıtlar** (`15_arsiv_trigger_kaydi.png`): Az önce silinen üyenin arşiv kaydı (`Tablo = Uyeler`, `Kayit No = UyeID`, `İşlem Türü = SİLME`, `Silen Kullanıcı = EYLEM\eylem`) görünür. JSON içeriği formda düzenlenebilir; `JSON'u Doğrula ve Biçimlendir` düğmesi vardır.
7. **Satışlar** (`06_satislar.png`) ve **Giriş Logları** (`07_giris_loglari.png`): `Toplam Tutar` ve `Süre` alanlarının veritabanında hesaplandığını, `Açıklama`/`Notlar` alanlarının yer aldığını gösterin.
8. **Arama**: Herhangi bir ekranda arama kutusuna örn. `pilates` yazıp **Ara** → ilgili `Listele` prosedürüne `@Arama` parametresi gider; **Temizle** listeyi yeniler.

> İpucu: Demo öncesi veritabanını `06_SeedData.sql` ile tazeleyebilir veya `07_TestScenarios.sql`'in `ROLLBACK`'li yapısını gösterebilirsiniz. Sunumdan sonra test kayıtlarını silmek isterseniz oluşturduğunuz paket/üyeleri uygulamadan silebilir, arşivdeki demo kayıtlarını **Silinen Kayıtlar** ekranından kaldırabilirsiniz.

## 7. Teknik Mimari (30 sn)

- `Program.cs` → `LoginForm` (bağlantı testi) → `MainForm` (sol menü + üst bar + içerik paneli).
- `Data/Db.cs`: `ConfigurationManager.ConnectionStrings["SporSalonuConnectionString"]`, her çağrıda yeni `SqlConnection`, `CommandType.StoredProcedure`, parametreli `SqlCommand`.
- `Controls/CrudUserControlBase.cs`: ortak liste/form davranışı, `MessageBox` ile bilgi/onay/hata gösterimi, `SqlException` mesajlarının kullanıcıya aktarılması.
- Ekranlar `MainForm` içinde tembel (lazy) oluşturulur; menüden geçişte `RefreshData()` ile güncellenir.
- Ekran görüntüleri: `Docs/screenshots/` (01–15).

## 8. Olası Sorular ve Kısa Yanıtlar

**S: Neden her işlem için stored procedure kullanıldı?**
C: SQL enjeksiyonuna karşı parametreli çağrı sağlar, iş kuralları tek yerde toplanır, yetkilendirme prosedür bazında yapılabilir ve uygulama ile veritabanı arasındaki sözleşme netleşir.

**S: `ToplamTutar` neden kalıcı hesaplanan sütun?**
C: `(Adet * BirimFiyat) - IndirimTutar` her sorguda tekrar hesaplanmasın ve tutarsızlık oluşmasın diye `PERSISTED` olarak tanımlandı; indekslenebilir ve her zaman günceldir.

**S: Pasif paketle üye eklemeyi neden uygulama değil trigger engelliyor?**
C: Kural veritabanı katmanında olduğu için uygulama dışından yapılan eklemelerde de geçerlidir; uygulama yalnızca hatayı kullanıcıya gösterir.

**S: Eğitmen silindiğinde neden kayıt kaybolmuyor?**
C: `TR_Egitmenler_InsteadOfSilme` INSTEAD OF DELETE trigger'ı devreye girer; eğitmen `Aktif = 0` yapılır ve arşivlenir. Geçmiş satış ve üye ilişkileri korunur.

**S: Silinen kayıtlar neden JSON olarak saklanıyor?**
C: Farklı tablolar farklı sütun yapılarına sahip; tek bir arşiv tablosunda esnek ve okunabilir saklama için JSON tercih edildi. `ISJSON` CHECK kısıtı ve prosedür doğrulaması geçersiz veriyi engeller.

**S: Aynı üye aynı anda iki kez salona girebilir mi?**
C: Hayır. `GirisLogları` üzerindeki `TR_GirisLogları_Ekle` / `_Guncelle` trigger'ları çıkışı yapılmamış ikinci açık girişi `51202` / `51212` hatasıyla engeller.

**S: `BirimFiyat` neden `UyelikPaketleri.Fiyat`'tan kopyalanıyor?**
C: Paket fiyatı sonradan değişse bile geçmiş satışların tutarı değişmemelidir; bu nedenle satış anındaki fiyat işlem üzerinde saklanır.

**S: Uygulama başka bir sunucuya nasıl bağlanır?**
C: `App.config` içindeki `SporSalonuConnectionString` bağlantı dizesindeki `Data Source` / `Initial Catalog` değerleri değiştirilir. Bağlantı bilgisi giriş ekranında da gösterilir.

**S: Testler veritabanını kalıcı olarak değiştiriyor mu?**
C: Hayır. Pozitif testler transaction içinde çalışıp `ROLLBACK` edilir; negatif testler hata beklediği için kayıt oluşturmaz. Demo veriler `06_SeedData.sql` ile ayrıca yüklenir.
