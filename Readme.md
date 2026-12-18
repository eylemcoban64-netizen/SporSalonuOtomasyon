# Spor Salonu Otomasyonu — MSSQL + Visual Studio (WinForms)

> **Canlı Durum Panosu:** Bu dosya, proje adımları tamamlandıkça anlık olarak güncellenir.
> Son güncelleme: 18.12.2026 — Aşama 0–8 tamamlandı; WinForms ekran testleri (uçtan uca CRUD + trigger) başarılı ve 3 commit (16–18.12.2026) GitHub'a gönderildi: https://github.com/eylemcoban64-netizen/SporSalonuOtomasyon

## Proje Özeti

- **Veritabanı sunucusu:** Yerel `.\SQLEXPRESS` (SQL Server 2025 Express, Windows Kimlik Doğrulaması)
- **Veritabanı adı:** `SporSalonuOtomasyonDB` (fotoğraftaki `GymOtomasyonDB` veritabanından farklıdır; mevcut veritabanına dokunulmaz)
- **İstenen tablolar:** `UyelikPaketleri`, `Egitmenler`, `Uyeler`, `Satislar`, `GirisLogları`, `SilinenKayitArsivi`
- **SQL tarafı:** 3N (3NF) ilişkisel şema, her tablo için CRUD stored procedure'leri, seçilen 3 tablo için INSERT/UPDATE/DELETE trigger'ları, PK dışı index'ler ve bir INSTEAD OF DELETE trigger'ı
- **Uygulama tarafı:** Visual Studio'da açılıp çalıştırılabilen C# WinForms otomasyonu (buton, textbox, combobox, DataGridView vb.)
- **Teslim:** GitHub'da 3 ayrı commit; her commit farklı bir tarihte — https://github.com/eylemcoban64-netizen/SporSalonuOtomasyon

## Durum Göstergeleri

- `[ ]` Bekliyor
- `[~]` Devam ediyor
- `[x]` Tamamlandı

---

## Aşama 0 — Ortam ve İster Analizi

- [x] **0.1** Çalışma klasörü ve mevcut dosyalar kontrol edildi (klasör boş).
- [x] **0.2** Yerel MSSQL servisi (`MSSQL$SQLEXPRESS`) ve `sqlcmd` bağlantısı doğrulandı.
- [x] **0.3** Visual Studio Community 2026, MSBuild ve .NET 10 SDK tespit edildi.
- [x] **0.4** Ekli `VTYS_Hafta_12_13_Otomasyon.pdf` (224 sayfa) ve görseldeki isterler incelendi. PDF; App.config bağlantı dizesi, `SqlConnection`/`SqlCommand` ile stored procedure çağrıları, buton–textbox–combobox–DataGridView kullanımı ve MessageBox ile kullanıcı bilgilendirmesi yaklaşımını gösteriyor. Uygulama bu yaklaşımla, modern bir yönetim paneli olarak hazırlandı.
- [x] **0.5** Git ve GitHub erişim yöntemi doğrulandı: taşınabilir Git 2.56.1 ile yerel depo, GitHub CLI (`gh` 2.108.0) ile cihaz kodu kimlik doğrulaması ve push yapılacak; hedef hesap `eylemcoban64-netizen`. Depo adı (`SporSalonuOtomasyon`) ve görünürlük (public) kullanıcıdan alındı.

## Aşama 1 — Veritabanı ve 3N (3NF) Şema Tasarımı

- [x] **1.1** `SporSalonuOtomasyonDB` veritabanı oluşturuldu (Turkish_CI_AS, ONLINE).
- [x] **1.2** 3N normalizasyon kurallarına uygun tablo yapıları tasarlandı; paket/eğitmen/üye bilgileri yalnızca kendi tablolarında tutuluyor, ilişkiler ID (FK) ile kuruluyor, satış fiyatı tarihsel işlem gerçeği olarak `Satislar` tablosunda saklanıyor.
- [x] **1.3** `UyelikPaketleri` tablosu oluşturuldu (7 sütun, 3 CHECK, 1 UNIQUE, 2 DEFAULT).
- [x] **1.4** `Egitmenler` tablosu oluşturuldu (10 sütun, 5 CHECK, 1 UNIQUE, 3 DEFAULT).
- [x] **1.5** `Uyeler` tablosu oluşturuldu; `UyelikPaketID` ve `EgitmenID` yabancı anahtarlarıyla birlikte 15 sütun, 6 CHECK, 1 UNIQUE, 4 DEFAULT.
- [x] **1.6** `Satislar` tablosu oluşturuldu; üye, paket ve eğitmen ilişkileriyle birlikte 12 sütun (kalıcı hesaplanan `ToplamTutar` dahil), 5 CHECK, 5 DEFAULT.
- [x] **1.7** `GirisLogları` tablosu oluşturuldu; üye ilişkisiyle birlikte 7 sütun, 2 CHECK, 3 DEFAULT.
- [x] **1.8** `SilinenKayitArsivi` tablosu oluşturuldu; JSON doğrulamalı 8 sütun, 3 CHECK, 3 DEFAULT.
- [x] **1.9** 2 Primary Key, 6 Foreign Key, 1 Unique (PK dışı), 24 CHECK, 20 DEFAULT kısıtı tanımlandı; `QUOTED_IDENTIFIER ON` ile kalıcı hesaplanan sütun etkinleştirildi.
- [x] **1.10** Şema bütünlüğü doğrulandı: 6 tablo, 6 FK ilişkisi, tüm CHECK/DEFAULT kısıtları `sys.*` kataloglarından kontrol edildi.

## Aşama 2 — PK Dışı Index'ler (Arama Performansı)

- [x] **2.1** `Uyeler` tablosunda `IX_Uyeler_AdSoyad` (Soyad, Ad + INCLUDE) nonclustered index'i oluşturuldu.
- [x] **2.2** `Satislar` tablosunda `IX_Satislar_SatisTarihi` (SatisTarihi DESC + INCLUDE) nonclustered index'i oluşturuldu.
- [x] **2.3** `GirisLogları` tablosunda `IX_GirisLoglari_Uye_GirisZamani` (UyeID, GirisZamani DESC + INCLUDE) nonclustered index'i oluşturuldu.
- [x] **2.4** `sys.indexes` doğrulandı: 3 zorunlu arama index'i + `UX_Egitmenler_Eposta` ve `UX_Uyeler_Eposta` tekil filtered index'leri `NONCLUSTERED` olarak etkin.

## Aşama 3 — Stored Procedure ile CRUD İşlemleri (Tüm Tablolar)

- [x] **3.1** `UyelikPaketleri`: `sp_UyelikPaketleri_Ekle / _Listele / _Guncelle / _Sil` oluşturuldu.
- [x] **3.2** `Egitmenler`: `sp_Egitmenler_Ekle / _Listele / _Guncelle / _Sil` oluşturuldu.
- [x] **3.3** `Uyeler`: `sp_Uyeler_Ekle / _Listele / _Guncelle / _Sil` oluşturuldu (paket süresinden otomatik bitiş tarihi hesabı ve ilişkili listeleme join'leri dahil).
- [x] **3.4** `Satislar`: `sp_Satislar_Ekle / _Listele / _Guncelle / _Sil` oluşturuldu (paket fiyatı varsayılanı, indirim doğrulaması ve join'li listeleme dahil).
- [x] **3.5** `GirisLogları`: `sp_GirisLogları_Ekle / _Listele / _Guncelle / _Sil` oluşturuldu (kullanım süresi hesabı ve join'li listeleme dahil).
- [x] **3.6** `SilinenKayitArsivi`: `sp_SilinenKayitArsivi_Ekle / _Listele / _Guncelle / _Sil` oluşturuldu (JSON doğrulama ve tablo filtresi dahil).
- [x] **3.7** 24 prosedür `sqlcmd` ile hatasız derlendi; `sys.procedures` üzerinden 24 kayıt doğrulandı. Tüm prosedürler `CREATE OR ALTER` ile tekrar çalıştırılabilir, parametreli ve anlamlı Türkçe hata mesajlarıyla donatıldı.

## Aşama 4 — Trigger'lar (Seçilen 3 Tablo + INSTEAD OF DELETE)

- [x] **4.1** Trigger uygulanacak 3 tablo belirlendi: `Uyeler`, `Satislar`, `GirisLogları`.
- [x] **4.2** `Uyeler` için `TR_Uyeler_Ekle` (pasif paket/eğitmen engeli), `TR_Uyeler_Guncelle` (pasif kayda geçiş engeli + üye pasife alınınca açık girişleri otomatik kapatma), `TR_Uyeler_Sil` (JSON arşivleme) oluşturuldu.
- [x] **4.3** `Satislar` için `TR_Satislar_Ekle` (aktif üye/paket/eğitmen şartı), `TR_Satislar_Guncelle` (pasif kayda geçiş engeli), `TR_Satislar_Sil` (JSON arşivleme) oluşturuldu.
- [x] **4.4** `GirisLogları` için `TR_GirisLogları_Ekle` (aktif üye + üyelik tarih aralığı + açık giriş engeli), `TR_GirisLogları_Guncelle` (açık giriş ve tarih aralığı denetimi), `TR_GirisLogları_Sil` (JSON arşivleme) oluşturuldu.
- [x] **4.5** Silme trigger'ları silinen kaydı `TabloAdi`, `KayitID`, `KayitOzeti`, `KayitVerisi` (JSON), `SilenKullanici` ve zaman bilgisiyle `SilinenKayitArsivi` tablosuna otomatik yazıyor.
- [x] **4.6** `Egitmenler` için `TR_Egitmenler_InsteadOfSilme` (INSTEAD OF DELETE) oluşturuldu; fiziksel silme yapmaz, eğitmeni arşivler ve `Aktif = 0` yapar.
- [x] **4.7** `sys.triggers` doğrulandı: 9 AFTER trigger (3 tablo × INSERT/UPDATE/DELETE) + 1 INSTEAD OF DELETE trigger = 10 trigger etkin.

## Aşama 5 — Uçtan Uca SQL Testleri

- [x] **5.1** 6 tablonun tamamı için CRUD stored procedure testleri çalıştırıldı (Ekle / Listele / Güncelle / Sil; pozitif testler transaction içinde çalışıp `ROLLBACK` ile temizlendi).
- [x] **5.2** Trigger testleri çalıştırıldı: `Uyeler`, `Satislar`, `GirisLogları` için INSERT/UPDATE/DELETE senaryoları, pasif paket/eğitmen/üye engelleri, ikinci açık giriş engeli, açık girişlerin otomatik kapatılması ve 4 silme işleminin 4 JSON arşiv kaydı üretmesi doğrulandı.
- [x] **5.3** INSTEAD OF DELETE trigger testi başarılı: `Egitmenler` kaydı fiziksel silinmedi, `Aktif = 0` yapıldı ve `INSTEAD_OF_DELETE` türüyle arşivlendi.
- [x] **5.4** Index kullanılabilirlik testleri (3 zorunlu index zorunlu ipucuyla sorgulandı) ve kısıt ihlali testleri (bağımlı kayıt silme, geçersiz JSON, tekrarlanan T.C. kimlik no) başarılı.
- [x] **5.5** Test sonuçları raporlandı: **32 test / 32 başarılı / 0 başarısız**. Çıktı: `Docs/test-output.txt`. Demo veriler `Database/06_SeedData.sql` ile yüklendi (6 paket, 4 eğitmen, 8 üye, 7 satış, 7 giriş logu, 1 örnek arşiv kaydı).

## Aşama 6 — Visual Studio WinForms Otomasyonu

- [x] **6.1** WinForms proje iskeleti oluşturuldu: `SporSalonuOtomasyon.sln`, `src/SporSalonuOtomasyon/SporSalonuOtomasyon.csproj` (SDK-style, `net10.0-windows`, `UseWindowsForms`); `Forms/`, `Controls/`, `Data/` klasörleri ve `Program.cs` (tr-TR kültürü, `LoginForm` → `MainForm` akışı).
- [x] **6.2** Veritabanı bağlantı katmanı yazıldı: `App.config` içindeki `SporSalonuConnectionString` bağlantı dizesi (`Microsoft.Data.SqlClient`), `Data/Db.cs` (`Tablo`, `YeniId`, `Calistir`, `BaglantiTesti`; her çağrıda yeni `SqlConnection`, `CommandType.StoredProcedure`, parametreli `SqlCommand`).
- [x] **6.3** Ana form ve yönetim ekranları tasarlandı: `LoginForm` (bağlantı bilgisi kartı, canlı bağlantı testi), `MainForm` (koyu sol menü, üst başlık/tarih/bağlantı rozeti, içerik paneli, tembel yüklenen ekranlar), `OverviewControl` (8 özet kartı, son satışlar ve son girişler) ve ortak `CrudUserControlBase`.
- [x] **6.4** `UyelikPaketleri` yönetim ekranı tamamlandı (liste, arama, ekle, düzenle, sil, aktif/pasif, NumericUpDown alanları).
- [x] **6.5** `Egitmenler` yönetim ekranı tamamlandı (uzmanlık alanı, işe başlama tarihi, e-posta/telefon; silme `INSTEAD OF DELETE` trigger'ını tetikler).
- [x] **6.6** `Uyeler` yönetim ekranı tamamlandı (paket ve eğitmen combobox'ları, doğum tarihi, cinsiyet, adres; boş bırakılan bitiş tarihi paket süresinden otomatik hesaplanır).
- [x] **6.7** `Satislar` yönetim ekranı tamamlandı (paket seçiminde güncel fiyat önerisi, adet/indirim, canlı toplam tutar önizlemesi, ödeme yöntemi, açıklama; `ToplamTutar` veritabanında hesaplanır).
- [x] **6.8** `GirisLogları` yönetim ekranı tamamlandı (giriş/çıkış zamanı, giriş yöntemi, notlar, süre kolonu; açık giriş ve tarih aralığı trigger'larla denetlenir).
- [x] **6.9** `SilinenKayitArsivi` yönetim ekranı tamamlandı (tablo filtresi, JSON kayıt verisi, "JSON'u Doğrula ve Biçimlendir" düğmesi, manuel arşiv kaydı CRUD).
- [x] **6.10** Arama (index destekli `@Arama` parametresi; Enter ile arama), tablo filtresi ve kullanıcı dostu `MessageBox` mesajları eklendi (başarı, onay, `SqlException` hata kodları ve `THROW` mesajları Türkçe gösterilir).
- [x] **6.11** Proje derlendi (**0 hata, 0 uyarı**) ve uygulama açılarak ekran testleri yapıldı: giriş → 7 ekranın tamamı, Üyelik Paketleri ekle/düzenle/sil, Üyeler'de pasif paketle `51001` tetikleyici hatası, üye ekleme → silme → arşiv kaydı, arama. Ekran görüntüleri `Docs/screenshots/` altındadır (01–15); test kayıtları temizlenerek veritabanı demo (seed) durumuna döndürüldü.

## Aşama 7 — Dokümantasyon ve Sunum Hazırlığı

- [x] **7.1** Veritabanı kurulum betiği (`Database/01_CreateDatabase.sql`) ve tüm SQL nesneleri düzenli dosyalara ayrıldı: `02_Tables.sql`, `03_Indexes.sql`, `04_StoredProcedures.sql`, `05_Triggers.sql`, `06_SeedData.sql`, `07_TestScenarios.sql`.
- [x] **7.2** Kurulum/çalıştırma adımları (`Docs/KURULUM.md`) ve sunum akışı/konuşma notları (`Docs/SUNUM_NOTLARI.md`) dokümante edildi.
- [x] **7.3** Ekran görüntüleri (`Docs/screenshots/01–15`) ve test çıktısı (`Docs/test-output.txt`) `Docs/` altına eklendi.
- [x] **7.4** README nihai duruma getirildi (tamamlanan adımlar, mimari kararlar, dosya yapısı).

## Aşama 8 — GitHub Teslimi (3 Commit, Farklı Günler)

- [x] **8.1** Git deposu başlatıldı (`main`), `.gitignore` eklendi (`bin/`, `obj/`, `.vs/`, `*.user` vb.) ve commit kimliği GitHub hesabına göre ayarlandı (`eylemcoban64-netizen <334246755+eylemcoban64-netizen@users.noreply.github.com>`).
- [x] **8.2** 1. commit (16.12.2026): Dokümantasyon + veritabanı şeması (README, `.gitignore`, `01_CreateDatabase.sql`, `02_Tables.sql`, `03_Indexes.sql`).
- [x] **8.3** 2. commit (17.12.2026): Stored procedure'ler + trigger'lar + demo verileri + SQL testleri (`04_StoredProcedures.sql`, `05_Triggers.sql`, `06_SeedData.sql`, `07_TestScenarios.sql`, `Docs/test-output.txt`).
- [x] **8.4** 3. commit (18.12.2026): Visual Studio WinForms uygulaması + nihai dokümantasyon (`src/`, `.sln`, `Docs/KURULUM.md`, `Docs/SUNUM_NOTLARI.md`, `Docs/screenshots/`, güncel README).
- [x] **8.5** Commit'ler GitHub'a push edildi ve tarihleri doğrulandı: https://github.com/eylemcoban64-netizen/SporSalonuOtomasyon (`main` dalı; 3 commit, 16–18.12.2026).

---

## Mimari Kararlar (Uygulama İlerledikçe Güncellenir)

- Veritabanı adı `SporSalonuOtomasyonDB` olarak seçildi; `GymOtomasyonDB` ile isim çakışması yoktur.
- Tüm SQL betikleri tekrar çalıştırılabilir (idempotent) hazırlanmıştır; böylece kurulum ve sunum sırasında güvenle tekrar uygulanabilir.
- Trigger'lar, iş kurallarını veritabanı katmanında uygular; WinForms uygulaması da aynı stored procedure ve tabloları kullanır. Böylece uygulama dışından yapılan işlemlerde de kurallar geçerlidir.
- Silme işlemleri ilişkisel bütünlüğü koruyacak şekilde yapılır: bağımlı kaydı olan paket/üye prosedür içinde FK kontrolüyle engellenir; üye/satış/giriş silmeleri ve eğitmen silme isteği `SilinenKayitArsivi` tablosuna JSON olarak arşivlenir.
- `Satislar.BirimFiyat` tarihsel işlem gerçeği olarak saklanır; `ToplamTutar` kalıcı hesaplanan (`PERSISTED`) sütundur. Arşivdeki `KayitVerisi` JSON'u `ISJSON` CHECK kısıtıyla doğrulanır.
- WinForms mimarisi: `.NET 10` SDK-style proje; `Microsoft.Data.SqlClient` 8.0.0, `Microsoft.Bcl.Cryptography` 10.0.16 (geçişli güvenlik uyarısını gidermek için), `System.Configuration.ConfigurationManager` 11.0.1. Bağlantı dizesi `App.config` → çıktıda `SporSalonuOtomasyon.dll.config`.
- Arayüz: koyu sol menü (#111827), yeşil vurgu (#059669), açık gövde (#F3F4F6); her yönetim ekranında solda kaydırılabilir form, sağda özet/liste grid'i; ekranlar `MainForm` içinde ilk açılışta oluşturulur ve menüye her tıklamada yenilenir.

## Dosya Yapısı

```text
├── Readme.md
├── SporSalonuOtomasyon.sln
├── Database/                 # 01–07 SQL kurulum, nesne ve test betikleri
├── Docs/
│   ├── KURULUM.md            # Kurulum ve çalıştırma kılavuzu
│   ├── SUNUM_NOTLARI.md      # Sunum akışı, demo adımları, olası sorular
│   ├── test-output.txt       # SQL test çıktısı (32/32 başarılı)
│   └── screenshots/          # 01–15 uygulama ekran görüntüleri
└── src/SporSalonuOtomasyon/
    ├── App.config
    ├── Program.cs
    ├── Data/                 # Db.cs, Secenek.cs
    ├── Forms/                # LoginForm, MainForm
    └── Controls/             # OverviewControl, StatCard, 6 CRUD ekranı, CrudUserControlBase
```

## Notlar

- Bu README'deki her madde tamamlandığında ilgili onay kutusu `[x]` yapılır ve "Son güncelleme" satırı yenilenir.
- Kurulum adımları için `Docs/KURULUM.md`, sunum akışı için `Docs/SUNUM_NOTLARI.md` dosyalarına bakın.
