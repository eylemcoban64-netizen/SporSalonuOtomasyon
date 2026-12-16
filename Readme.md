# Spor Salonu Otomasyonu — MSSQL + Visual Studio (WinForms)

> **Canlı Durum Panosu:** Bu dosya, proje adımları tamamlandıkça anlık olarak güncellenir.
> Son güncelleme: 16.12.2026 — Aşama 0–2 tamamlandı: ortam ve ister analizi, 3N veritabanı şeması ve PK dışı index'ler hazır. Sıradaki adım: stored procedure'ler.

## Proje Özeti

- **Veritabanı sunucusu:** Yerel `.\SQLEXPRESS` (SQL Server 2025 Express, Windows Kimlik Doğrulaması)
- **Veritabanı adı:** `SporSalonuOtomasyonDB` (fotoğraftaki `GymOtomasyonDB` veritabanından farklıdır; mevcut veritabanına dokunulmaz)
- **İstenen tablolar:** `UyelikPaketleri`, `Egitmenler`, `Uyeler`, `Satislar`, `GirisLogları`, `SilinenKayitArsivi`
- **SQL tarafı:** 3N (3NF) ilişkisel şema, her tablo için CRUD stored procedure'leri, seçilen 3 tablo için INSERT/UPDATE/DELETE trigger'ları, PK dışı index'ler ve bir INSTEAD OF DELETE trigger'ı
- **Uygulama tarafı:** Visual Studio'da açılıp çalıştırılabilen C# WinForms otomasyonu (buton, textbox, combobox, DataGridView vb.)
- **Teslim:** GitHub'da 3 ayrı commit; her commit farklı bir tarihte

## Durum Göstergeleri

- `[ ]` Bekliyor
- `[~]` Devam ediyor
- `[x]` Tamamlandı

---

## Aşama 0 — Ortam ve İster Analizi

- [x] **0.1** Çalışma klasörü ve mevcut dosyalar kontrol edildi (klasör boş).
- [x] **0.2** Yerel MSSQL servisi (`MSSQL$SQLEXPRESS`) ve `sqlcmd` bağlantısı doğrulandı.
- [x] **0.3** Visual Studio Community 2026, MSBuild ve .NET 10 SDK tespit edildi.
- [x] **0.4** Ekli `VTYS_Hafta_12_13_Otomasyon.pdf` (224 sayfa) ve görseldeki isterler incelendi. PDF; App.config bağlantı dizesi, `SqlConnection`/`SqlCommand` ile stored procedure çağrıları, buton–textbox–combobox–DataGridView kullanımı ve MessageBox ile kullanıcı bilgilendirmesi yaklaşımını gösteriyor. Uygulama bu yaklaşımla, modern bir yönetim paneli olarak geliştirilecek.
- [x] **0.5** Git ve GitHub erişim yöntemi doğrulandı: taşınabilir Git 2.56.1 ile yerel depo, GitHub CLI (`gh` 2.108.0) ile kimlik doğrulama ve push yapılacak; hedef hesap `eylemcoban64-netizen`.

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

- [ ] **3.1** `UyelikPaketleri` için `sp_UyelikPaketleri_Ekle / _Listele / _Guncelle / _Sil` prosedürleri yazılacak.
- [ ] **3.2** `Egitmenler` için `sp_Egitmenler_Ekle / _Listele / _Guncelle / _Sil` prosedürleri yazılacak.
- [ ] **3.3** `Uyeler` için `sp_Uyeler_Ekle / _Listele / _Guncelle / _Sil` prosedürleri yazılacak (paket süresinden otomatik bitiş tarihi hesabı ve ilişkili listeleme join'leri dahil).
- [ ] **3.4** `Satislar` için `sp_Satislar_Ekle / _Listele / _Guncelle / _Sil` prosedürleri yazılacak (paket fiyatı varsayılanı, indirim doğrulaması ve join'li listeleme dahil).
- [ ] **3.5** `GirisLogları` için `sp_GirisLogları_Ekle / _Listele / _Guncelle / _Sil` prosedürleri yazılacak (kullanım süresi hesabı ve join'li listeleme dahil).
- [ ] **3.6** `SilinenKayitArsivi` için `sp_SilinenKayitArsivi_Ekle / _Listele / _Guncelle / _Sil` prosedürleri yazılacak (JSON doğrulama ve tablo filtresi dahil).
- [ ] **3.7** 24 prosedür `sqlcmd` ile derlenip `sys.procedures` üzerinden doğrulanacak; tümü `CREATE OR ALTER`, parametreli ve Türkçe `THROW` mesajlı olacak.

## Aşama 4 — Trigger'lar (Seçilen 3 Tablo + INSTEAD OF DELETE)

- [ ] **4.1** Trigger uygulanacak 3 tablo: `Uyeler`, `Satislar`, `GirisLogları`.
- [ ] **4.2** `Uyeler` için `TR_Uyeler_Ekle` (pasif paket/eğitmen engeli), `TR_Uyeler_Guncelle` (pasif kayda geçiş engeli + açık girişleri otomatik kapatma), `TR_Uyeler_Sil` (JSON arşivleme) trigger'ları yazılacak.
- [ ] **4.3** `Satislar` için `TR_Satislar_Ekle`, `TR_Satislar_Guncelle`, `TR_Satislar_Sil` trigger'ları yazılacak.
- [ ] **4.4** `GirisLogları` için `TR_GirisLogları_Ekle`, `TR_GirisLogları_Guncelle`, `TR_GirisLogları_Sil` trigger'ları yazılacak.
- [ ] **4.5** Silme trigger'ları silinen kaydı `SilinenKayitArsivi` tablosuna JSON olarak arşivleyecek.
- [ ] **4.6** `Egitmenler` için `TR_Egitmenler_InsteadOfSilme` (INSTEAD OF DELETE) trigger'ı yazılacak; kaydı fiziksel silmeden `Aktif = 0` yapıp arşivleyecek.
- [ ] **4.7** `sys.triggers` doğrulanacak: 9 AFTER trigger (3 tablo × INSERT/UPDATE/DELETE) + 1 INSTEAD OF DELETE = 10 trigger.

## Aşama 5 — Uçtan Uca SQL Testleri

- [ ] **5.1** 6 tablonun tamamı için CRUD stored procedure testleri (`07_TestScenarios.sql`).
- [ ] **5.2** `Uyeler`, `Satislar`, `GirisLogları` trigger testleri (INSERT/UPDATE/DELETE, pasif kayıt engelleri, ikinci açık giriş engeli, 4 JSON arşiv kaydı).
- [ ] **5.3** INSTEAD OF DELETE trigger testi (`Egitmenler` fiziksel silinmez, pasife alınır ve `INSTEAD_OF_DELETE` türüyle arşivlenir).
- [ ] **5.4** Index kullanılabilirlik ve kısıt ihlali testleri.
- [ ] **5.5** Demo veriler (`06_SeedData.sql`) ve test sonuç raporu (`Docs/test-output.txt`).

## Aşama 6 — Visual Studio WinForms Otomasyonu

- [ ] **6.1–6.11** WinForms proje iskeleti, `App.config` bağlantı dizesi, `SqlConnection`/`SqlCommand` ile stored procedure çağrıları, giriş ekranı, yönetim paneli ve 6 tablo için CRUD ekranları; arama, `MessageBox` mesajları, derleme ve ekran testleri.

## Aşama 7 — Dokümantasyon ve Sunum Hazırlığı

- [ ] **7.1** Kurulum/sunum dokümanları (`Docs/KURULUM.md`, `Docs/SUNUM_NOTLARI.md`).
- [ ] **7.2** Ekran görüntüleri (`Docs/screenshots/`) ve test çıktısı.
- [ ] **7.3** README'nin nihai hali.

## Aşama 8 — GitHub Teslimi (3 Commit, Farklı Günler)

- [ ] **8.1** Git deposu ve `.gitignore`.
- [ ] **8.2** 1. commit: Dokümantasyon + veritabanı şeması (README, `.gitignore`, `01_CreateDatabase.sql`, `02_Tables.sql`, `03_Indexes.sql`).
- [ ] **8.3** 2. commit: Stored procedure'ler + trigger'lar + demo verileri + SQL testleri.
- [ ] **8.4** 3. commit: WinForms uygulaması + nihai dokümantasyon.
- [ ] **8.5** Commit'lerin GitHub'a push edilmesi ve tarihlerin doğrulanması.

---

## Mimari Kararlar (Uygulama İlerledikçe Güncellenir)

- Veritabanı adı `SporSalonuOtomasyonDB` olarak seçildi; `GymOtomasyonDB` ile isim çakışması yoktur.
- Tüm SQL betikleri tekrar çalıştırılabilir (idempotent) hazırlanmıştır; böylece kurulum ve sunum sırasında güvenle tekrar uygulanabilir.
- 3N (3NF) tasarım: paket, eğitmen ve üye bilgileri yalnızca kendi tablolarında tutulur; ilişkiler yabancı anahtarlarla kurulur. `Satislar.BirimFiyat` tarihsel işlem gerçeği olarak saklanır; `ToplamTutar` kalıcı hesaplanan (`PERSISTED`) sütundur. Arşivdeki `KayitVerisi` JSON'u `ISJSON` CHECK kısıtıyla doğrulanır.
- Index'ler: `IX_Uyeler_AdSoyad`, `IX_Satislar_SatisTarihi`, `IX_GirisLoglari_Uye_GirisZamani` (PK dışı arama index'leri) + `UX_Egitmenler_Eposta`, `UX_Uyeler_Eposta` (tekil filtered index'ler).

## Dosya Yapısı

```text
├── Readme.md
├── .gitignore
└── Database/
    ├── 01_CreateDatabase.sql
    ├── 02_Tables.sql
    └── 03_Indexes.sql
```

## Notlar

- Bu README'deki her madde tamamlandığında ilgili onay kutusu `[x]` yapılır ve "Son güncelleme" satırı yenilenir.
