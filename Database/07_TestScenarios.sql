/* ============================================================
   Spor Salonu Otomasyonu - 07 Uctan Uca SQL Testleri
   - Pozitif CRUD + trigger + arsiv testleri tek transaction icinde
     calisir ve sonunda ROLLBACK ile veritabani temiz birakilir.
   - Negatif (beklenen hata) testleri ayri ayri TRY/CATCH ile
     dogrulanir; hata olusmazsa test BASARISIZ olur ve script durur.
   ============================================================ */
USE [SporSalonuOtomasyonDB];
GO
SET NOCOUNT ON;
SET XACT_ABORT OFF;
GO

DECLARE @Test TABLE
(
    TestNo    INT IDENTITY(1,1) PRIMARY KEY,
    TestAdi   NVARCHAR(160) NOT NULL,
    Durum     NVARCHAR(10)  NOT NULL,
    Aciklama  NVARCHAR(300) NULL
);
DECLARE @Sonuc TABLE (Deger INT);
DECLARE @SonucEgitmen TABLE (EtkilenenSatir INT, TriggerTuru NVARCHAR(30));

DECLARE @ArsivBaslangic INT = (SELECT COUNT(*) FROM dbo.SilinenKayitArsivi);
DECLARE @AktifPaketID    INT = (SELECT PaketID FROM dbo.UyelikPaketleri WHERE PaketAdi = N'Aylık Fitness');
DECLARE @PasifPaketID    INT = (SELECT PaketID FROM dbo.UyelikPaketleri WHERE PaketAdi = N'Eski Kampanya (Pasif)');
DECLARE @AktifEgitmenID  INT = (SELECT EgitmenID FROM dbo.Egitmenler WHERE TcKimlikNo = '20000000001');
DECLARE @PasifEgitmenID  INT = (SELECT EgitmenID FROM dbo.Egitmenler WHERE TcKimlikNo = '20000000004');
DECLARE @ElifID          INT = (SELECT UyeID FROM dbo.Uyeler WHERE TcKimlikNo = '10000000002');
DECLARE @CanID           INT = (SELECT UyeID FROM dbo.Uyeler WHERE TcKimlikNo = '10000000007');
DECLARE @AhmetID         INT = (SELECT UyeID FROM dbo.Uyeler WHERE TcKimlikNo = '10000000001');
DECLARE @Bugun           DATE = CAST(GETDATE() AS DATE);
DECLARE @BirAySonra      DATE = DATEADD(MONTH, 1, @Bugun);
DECLARE @PaketFiyat      DECIMAL(10,2) = (SELECT Fiyat FROM dbo.UyelikPaketleri WHERE PaketID = @AktifPaketID);
DECLARE @IseBaslama      DATE = DATEFROMPARTS(2024, 1, 15);
DECLARE @DogumTarihi     DATE = DATEFROMPARTS(1994, 6, 15);
DECLARE @Simdi           DATETIME2(0) = SYSDATETIME();
DECLARE @GirisZamani1    DATETIME2(0) = DATEADD(HOUR, -1, SYSDATETIME());
DECLARE @GirisZamani2    DATETIME2(0) = DATEADD(HOUR, -2, SYSDATETIME());
DECLARE @CikisZamani1    DATETIME2(0) = DATEADD(MINUTE, -30, SYSDATETIME());

DECLARE @PaketID INT, @EgitmenID INT, @UyeID INT, @SatisID INT, @GirisID INT, @ArsivID INT;
DECLARE @ElifLogSayisi INT = (SELECT COUNT(*) FROM dbo.GirisLogları WHERE UyeID = @ElifID);

/* ============================================================
   A) POZITIF TESTLER (transaction icinde, sonunda ROLLBACK)
   ============================================================ */
BEGIN TRAN;

/* --- A1) UyelikPaketleri CRUD --- */
INSERT INTO @Sonuc EXEC dbo.sp_UyelikPaketleri_Ekle
    @PaketAdi = N'Test Paketi', @SureAy = 2, @Fiyat = 1500.00, @Aciklama = N'Entegrasyon testi', @Aktif = 1;
SET @PaketID = (SELECT TOP (1) Deger FROM @Sonuc);
IF @PaketID IS NULL OR NOT EXISTS (SELECT 1 FROM dbo.UyelikPaketleri WHERE PaketID = @PaketID AND PaketAdi = N'Test Paketi')
    THROW 59000, N'TEST BASARISIZ: UyelikPaketleri_Ekle', 1;
INSERT INTO @Test (TestAdi, Durum, Aciklama) VALUES (N'UyelikPaketleri_Ekle (SP)', N'BASARILI', N'Yeni paket eklendi.');

DELETE FROM @Sonuc;
INSERT INTO @Sonuc EXEC dbo.sp_UyelikPaketleri_Guncelle
    @PaketID = @PaketID, @PaketAdi = N'Test Paketi Güncel', @SureAy = 3, @Fiyat = 1750.00, @Aciklama = N'Güncellendi', @Aktif = 1;
IF NOT EXISTS (SELECT 1 FROM dbo.UyelikPaketleri WHERE PaketID = @PaketID AND PaketAdi = N'Test Paketi Güncel' AND SureAy = 3 AND Fiyat = 1750.00)
    THROW 59000, N'TEST BASARISIZ: UyelikPaketleri_Guncelle', 1;
INSERT INTO @Test (TestAdi, Durum, Aciklama) VALUES (N'UyelikPaketleri_Guncelle (SP)', N'BASARILI', N'Paket adı, süresi ve fiyatı güncellendi.');

EXEC dbo.sp_UyelikPaketleri_Listele @Arama = N'Test Paketi';

/* --- A2) Egitmenler CRUD + INSTEAD OF DELETE --- */
DELETE FROM @Sonuc;
INSERT INTO @Sonuc EXEC dbo.sp_Egitmenler_Ekle
    @TcKimlikNo = '29999999991', @Ad = N'Test', @Soyad = N'Eğitmen', @UzmanlikAlani = N'Fonksiyonel Antrenman',
    @Telefon = N'0555 999 00 01', @Eposta = N'test.egitmen@example.com', @IseBaslamaTarihi = @IseBaslama, @Aktif = 1;
SET @EgitmenID = (SELECT TOP (1) Deger FROM @Sonuc);
IF @EgitmenID IS NULL OR NOT EXISTS (SELECT 1 FROM dbo.Egitmenler WHERE EgitmenID = @EgitmenID AND TcKimlikNo = '29999999991')
    THROW 59000, N'TEST BASARISIZ: Egitmenler_Ekle', 1;
INSERT INTO @Test (TestAdi, Durum, Aciklama) VALUES (N'Egitmenler_Ekle (SP)', N'BASARILI', N'Yeni eğitmen eklendi.');

DELETE FROM @Sonuc;
INSERT INTO @Sonuc EXEC dbo.sp_Egitmenler_Guncelle
    @EgitmenID = @EgitmenID, @TcKimlikNo = '29999999991', @Ad = N'Test', @Soyad = N'Eğitmen', @UzmanlikAlani = N'Kuvvet Antrenmanı',
    @Telefon = N'0555 999 00 01', @Eposta = N'test.egitmen@example.com', @IseBaslamaTarihi = @IseBaslama, @Aktif = 1;
IF NOT EXISTS (SELECT 1 FROM dbo.Egitmenler WHERE EgitmenID = @EgitmenID AND UzmanlikAlani = N'Kuvvet Antrenmanı')
    THROW 59000, N'TEST BASARISIZ: Egitmenler_Guncelle', 1;
INSERT INTO @Test (TestAdi, Durum, Aciklama) VALUES (N'Egitmenler_Guncelle (SP)', N'BASARILI', N'Uzmanlık alanı güncellendi.');

/* --- A3) Uyeler CRUD --- */
DELETE FROM @Sonuc;
INSERT INTO @Sonuc EXEC dbo.sp_Uyeler_Ekle
    @TcKimlikNo = '19999999991', @Ad = N'Test', @Soyad = N'Üye', @Telefon = N'0555 999 00 02', @UyelikPaketID = @AktifPaketID,
    @DogumTarihi = @DogumTarihi, @Cinsiyet = N'Belirtilmedi', @Eposta = N'test.uye@example.com', @Adres = N'Test Adres',
    @EgitmenID = @AktifEgitmenID, @UyelikBaslangicTarihi = @Bugun, @UyelikBitisTarihi = NULL, @Aktif = 1;
SET @UyeID = (SELECT TOP (1) Deger FROM @Sonuc);
IF @UyeID IS NULL
   OR NOT EXISTS (SELECT 1 FROM dbo.Uyeler WHERE UyeID = @UyeID AND TcKimlikNo = '19999999991' AND UyelikBitisTarihi = @BirAySonra)
    THROW 59000, N'TEST BASARISIZ: Uyeler_Ekle veya otomatik bitiş tarihi hesabı', 1;
INSERT INTO @Test (TestAdi, Durum, Aciklama) VALUES (N'Uyeler_Ekle (SP) + otomatik bitiş tarihi', N'BASARILI', N'Paket süresinden 1 aylık bitiş tarihi hesaplandı.');

DELETE FROM @Sonuc;
INSERT INTO @Sonuc EXEC dbo.sp_Uyeler_Guncelle
    @UyeID = @UyeID, @TcKimlikNo = '19999999991', @Ad = N'Test', @Soyad = N'Üye Güncel', @Telefon = N'0555 999 00 03', @UyelikPaketID = @AktifPaketID,
    @DogumTarihi = @DogumTarihi, @Cinsiyet = N'Belirtilmedi', @Eposta = N'test.uye@example.com', @Adres = N'Test Adres Güncel',
    @EgitmenID = @AktifEgitmenID, @UyelikBaslangicTarihi = @Bugun, @UyelikBitisTarihi = @BirAySonra, @Aktif = 1;
IF NOT EXISTS (SELECT 1 FROM dbo.Uyeler WHERE UyeID = @UyeID AND Soyad = N'Üye Güncel' AND Telefon = N'0555 999 00 03')
    THROW 59000, N'TEST BASARISIZ: Uyeler_Guncelle', 1;
INSERT INTO @Test (TestAdi, Durum, Aciklama) VALUES (N'Uyeler_Guncelle (SP)', N'BASARILI', N'Soyad, telefon ve adres güncellendi.');

EXEC dbo.sp_Uyeler_Listele @Arama = N'Test';

/* --- A4) Satislar CRUD + DELETE trigger arsivi --- */
DELETE FROM @Sonuc;
INSERT INTO @Sonuc EXEC dbo.sp_Satislar_Ekle
    @UyeID = @UyeID, @PaketID = @AktifPaketID, @EgitmenID = @AktifEgitmenID, @Adet = 2, @BirimFiyat = NULL,
    @IndirimTutar = 100.00, @OdemeYontemi = N'Kredi Kartı', @SatisTarihi = NULL, @Aciklama = N'Test satışı';
SET @SatisID = (SELECT TOP (1) Deger FROM @Sonuc);
IF @SatisID IS NULL
   OR NOT EXISTS (SELECT 1 FROM dbo.Satislar WHERE SatisID = @SatisID AND BirimFiyat = @PaketFiyat AND ToplamTutar = (@PaketFiyat * 2 - 100.00))
    THROW 59000, N'TEST BASARISIZ: Satislar_Ekle (varsayılan fiyat / toplam tutar)', 1;
INSERT INTO @Test (TestAdi, Durum, Aciklama) VALUES (N'Satislar_Ekle (SP) + varsayılan fiyat + hesaplanan toplam', N'BASARILI', N'Paket fiyatı otomatik alındı, toplam tutar hesaplandı.');

DELETE FROM @Sonuc;
INSERT INTO @Sonuc EXEC dbo.sp_Satislar_Guncelle
    @SatisID = @SatisID, @UyeID = @UyeID, @PaketID = @AktifPaketID, @EgitmenID = @AktifEgitmenID, @Adet = 1, @BirimFiyat = @PaketFiyat,
    @IndirimTutar = 50.00, @OdemeYontemi = N'Nakit', @SatisTarihi = @Simdi, @Aciklama = N'Test satışı güncel';
IF NOT EXISTS (SELECT 1 FROM dbo.Satislar WHERE SatisID = @SatisID AND Adet = 1 AND IndirimTutar = 50.00 AND ToplamTutar = (@PaketFiyat - 50.00) AND OdemeYontemi = N'Nakit')
    THROW 59000, N'TEST BASARISIZ: Satislar_Guncelle', 1;
INSERT INTO @Test (TestAdi, Durum, Aciklama) VALUES (N'Satislar_Guncelle (SP)', N'BASARILI', N'Adet, indirim, ödeme yöntemi ve toplam tutar güncellendi.');

EXEC dbo.sp_Satislar_Listele @Arama = N'Test';

DELETE FROM @Sonuc;
INSERT INTO @Sonuc EXEC dbo.sp_Satislar_Sil @SatisID = @SatisID;
IF EXISTS (SELECT 1 FROM dbo.Satislar WHERE SatisID = @SatisID)
   OR NOT EXISTS (
        SELECT 1 FROM dbo.SilinenKayitArsivi
        WHERE TabloAdi = N'Satislar' AND KayitID = @SatisID AND IslemTuru = N'SILME'
          AND ISJSON(KayitVerisi) = 1 AND JSON_VALUE(KayitVerisi, '$.SatisID') = CAST(@SatisID AS NVARCHAR(20)))
    THROW 59000, N'TEST BASARISIZ: Satislar_Sil / TR_Satislar_Sil arşivi', 1;
INSERT INTO @Test (TestAdi, Durum, Aciklama) VALUES (N'Satislar_Sil (SP) + TR_Satislar_Sil (AFTER DELETE)', N'BASARILI', N'Satış silindi ve JSON olarak arşivlendi.');

/* --- A5) GirisLogları CRUD + acik giris otomatik kapatma + arsiv --- */
DELETE FROM @Sonuc;
INSERT INTO @Sonuc EXEC dbo.sp_GirisLogları_Ekle
    @UyeID = @UyeID, @GirisZamani = @GirisZamani1, @CikisZamani = NULL, @GirisYontemi = N'QR Kod', @Notlar = N'Test girişi';
SET @GirisID = (SELECT TOP (1) Deger FROM @Sonuc);
IF @GirisID IS NULL OR NOT EXISTS (SELECT 1 FROM dbo.GirisLogları WHERE GirisID = @GirisID AND CikisZamani IS NULL)
    THROW 59000, N'TEST BASARISIZ: GirisLogları_Ekle', 1;
INSERT INTO @Test (TestAdi, Durum, Aciklama) VALUES (N'GirisLogları_Ekle (SP)', N'BASARILI', N'Açık giriş kaydı oluşturuldu.');

DELETE FROM @Sonuc;
INSERT INTO @Sonuc EXEC dbo.sp_GirisLogları_Guncelle
    @GirisID = @GirisID, @UyeID = @UyeID, @GirisZamani = @GirisZamani2, @CikisZamani = @CikisZamani1,
    @GirisYontemi = N'Kart', @Notlar = N'Test girişi güncel';
IF NOT EXISTS (SELECT 1 FROM dbo.GirisLogları WHERE GirisID = @GirisID AND GirisYontemi = N'Kart' AND CikisZamani IS NOT NULL)
    THROW 59000, N'TEST BASARISIZ: GirisLogları_Guncelle', 1;
INSERT INTO @Test (TestAdi, Durum, Aciklama) VALUES (N'GirisLogları_Guncelle (SP)', N'BASARILI', N'Giriş zamanı, çıkış zamanı ve yöntem güncellendi.');

/* Çıkışı tekrar aç, sonra üyeyi pasife al: TR_Uyeler_Guncelle açık girişi kapatmalı. */
DELETE FROM @Sonuc;
INSERT INTO @Sonuc EXEC dbo.sp_GirisLogları_Guncelle
    @GirisID = @GirisID, @UyeID = @UyeID, @GirisZamani = @GirisZamani2, @CikisZamani = NULL,
    @GirisYontemi = N'QR Kod', @Notlar = N'Çıkışı açık test girişi';

DELETE FROM @Sonuc;
INSERT INTO @Sonuc EXEC dbo.sp_Uyeler_Guncelle
    @UyeID = @UyeID, @TcKimlikNo = '19999999991', @Ad = N'Test', @Soyad = N'Üye Güncel', @Telefon = N'0555 999 00 03', @UyelikPaketID = @AktifPaketID,
    @DogumTarihi = @DogumTarihi, @Cinsiyet = N'Belirtilmedi', @Eposta = N'test.uye@example.com', @Adres = N'Test Adres Güncel',
    @EgitmenID = @AktifEgitmenID, @UyelikBaslangicTarihi = @Bugun, @UyelikBitisTarihi = @BirAySonra, @Aktif = 0;
IF NOT EXISTS (SELECT 1 FROM dbo.GirisLogları WHERE GirisID = @GirisID AND CikisZamani IS NOT NULL)
    THROW 59000, N'TEST BASARISIZ: TR_Uyeler_Guncelle açık girişi kapatmadı', 1;
INSERT INTO @Test (TestAdi, Durum, Aciklama) VALUES (N'TR_Uyeler_Guncelle (pasife alma -> açık girişi kapatma)', N'BASARILI', N'Üye pasife alındığında açık giriş otomatik kapatıldı.');

EXEC dbo.sp_GirisLogları_Listele @Arama = N'Test';

DELETE FROM @Sonuc;
INSERT INTO @Sonuc EXEC dbo.sp_GirisLogları_Sil @GirisID = @GirisID;
IF EXISTS (SELECT 1 FROM dbo.GirisLogları WHERE GirisID = @GirisID)
   OR NOT EXISTS (
        SELECT 1 FROM dbo.SilinenKayitArsivi
        WHERE TabloAdi = N'GirisLogları' AND KayitID = @GirisID AND IslemTuru = N'SILME'
          AND ISJSON(KayitVerisi) = 1 AND JSON_VALUE(KayitVerisi, '$.GirisID') = CAST(@GirisID AS NVARCHAR(20)))
    THROW 59000, N'TEST BASARISIZ: GirisLogları_Sil / TR_GirisLogları_Sil arşivi', 1;
INSERT INTO @Test (TestAdi, Durum, Aciklama) VALUES (N'GirisLogları_Sil (SP) + TR_GirisLogları_Sil (AFTER DELETE)', N'BASARILI', N'Giriş kaydı silindi ve JSON olarak arşivlendi.');

/* Bağımlı kayıtlar temizlendi; şimdi üye silme + arşiv. */
DELETE FROM @Sonuc;
INSERT INTO @Sonuc EXEC dbo.sp_Uyeler_Sil @UyeID = @UyeID;
IF EXISTS (SELECT 1 FROM dbo.Uyeler WHERE UyeID = @UyeID)
   OR NOT EXISTS (
        SELECT 1 FROM dbo.SilinenKayitArsivi
        WHERE TabloAdi = N'Uyeler' AND KayitID = @UyeID AND IslemTuru = N'SILME'
          AND ISJSON(KayitVerisi) = 1 AND JSON_VALUE(KayitVerisi, '$.TcKimlikNo') = N'19999999991')
    THROW 59000, N'TEST BASARISIZ: Uyeler_Sil / TR_Uyeler_Sil arşivi', 1;
INSERT INTO @Test (TestAdi, Durum, Aciklama) VALUES (N'Uyeler_Sil (SP) + TR_Uyeler_Sil (AFTER DELETE)', N'BASARILI', N'Üye silindi ve JSON olarak arşivlendi.');

/* --- A6) Egitmen silme: INSTEAD OF DELETE (fiziksel silme yok) --- */
DELETE FROM @SonucEgitmen;
INSERT INTO @SonucEgitmen EXEC dbo.sp_Egitmenler_Sil @EgitmenID = @EgitmenID;
IF NOT EXISTS (SELECT 1 FROM @SonucEgitmen WHERE TriggerTuru = N'INSTEAD_OF_DELETE')
    THROW 59000, N'TEST BASARISIZ: Egitmenler_Sil INSTEAD_OF_DELETE sonucu dönmedi', 1;
IF NOT EXISTS (SELECT 1 FROM dbo.Egitmenler WHERE EgitmenID = @EgitmenID AND Aktif = 0)
    THROW 59000, N'TEST BASARISIZ: INSTEAD OF DELETE eğitmeni pasife almadı / fiziksel sildi', 1;
IF NOT EXISTS (
    SELECT 1 FROM dbo.SilinenKayitArsivi
    WHERE TabloAdi = N'Egitmenler' AND KayitID = @EgitmenID AND IslemTuru = N'INSTEAD_OF_DELETE'
      AND ISJSON(KayitVerisi) = 1 AND JSON_VALUE(KayitVerisi, '$.TcKimlikNo') = N'29999999991')
    THROW 59000, N'TEST BASARISIZ: INSTEAD OF DELETE arşiv kaydı yok', 1;
INSERT INTO @Test (TestAdi, Durum, Aciklama) VALUES (N'Egitmenler_Sil (SP) + TR_Egitmenler_InsteadOfSilme', N'BASARILI', N'Fiziksel silme yapılmadı; eğitmen pasife alındı ve arşivlendi.');

/* --- A7) Paket silme (bağımlı kaydı kalmadı) --- */
DELETE FROM @Sonuc;
INSERT INTO @Sonuc EXEC dbo.sp_UyelikPaketleri_Sil @PaketID = @PaketID;
IF EXISTS (SELECT 1 FROM dbo.UyelikPaketleri WHERE PaketID = @PaketID)
    THROW 59000, N'TEST BASARISIZ: UyelikPaketleri_Sil', 1;
INSERT INTO @Test (TestAdi, Durum, Aciklama) VALUES (N'UyelikPaketleri_Sil (SP)', N'BASARILI', N'Bağımlı kaydı olmayan test paketi silindi.');

/* --- A8) SilinenKayitArsivi CRUD (SP) --- */
DELETE FROM @Sonuc;
INSERT INTO @Sonuc EXEC dbo.sp_SilinenKayitArsivi_Ekle
    @TabloAdi = N'UyelikPaketleri', @KayitID = 12345, @KayitOzeti = N'Manuel test arşivi',
    @KayitVerisi = N'{"Test":true,"KayitID":12345}', @IslemTuru = N'MANUEL';
SET @ArsivID = (SELECT TOP (1) Deger FROM @Sonuc);
IF @ArsivID IS NULL OR NOT EXISTS (SELECT 1 FROM dbo.SilinenKayitArsivi WHERE ArsivID = @ArsivID AND TabloAdi = N'UyelikPaketleri')
    THROW 59000, N'TEST BASARISIZ: SilinenKayitArsivi_Ekle', 1;
INSERT INTO @Test (TestAdi, Durum, Aciklama) VALUES (N'SilinenKayitArsivi_Ekle (SP)', N'BASARILI', N'Manuel arşiv kaydı eklendi.');

DELETE FROM @Sonuc;
INSERT INTO @Sonuc EXEC dbo.sp_SilinenKayitArsivi_Guncelle
    @ArsivID = @ArsivID, @TabloAdi = N'UyelikPaketleri', @KayitID = 12345, @KayitOzeti = N'Manuel test arşivi güncel',
    @KayitVerisi = N'{"Test":true,"KayitID":12345,"Guncellendi":true}', @IslemTuru = N'MANUEL';
IF NOT EXISTS (SELECT 1 FROM dbo.SilinenKayitArsivi WHERE ArsivID = @ArsivID AND KayitOzeti = N'Manuel test arşivi güncel')
    THROW 59000, N'TEST BASARISIZ: SilinenKayitArsivi_Guncelle', 1;
INSERT INTO @Test (TestAdi, Durum, Aciklama) VALUES (N'SilinenKayitArsivi_Guncelle (SP)', N'BASARILI', N'Arşiv özeti ve JSON verisi güncellendi.');

EXEC dbo.sp_SilinenKayitArsivi_Listele @TabloAdi = N'Uyeler';

DELETE FROM @Sonuc;
INSERT INTO @Sonuc EXEC dbo.sp_SilinenKayitArsivi_Sil @ArsivID = @ArsivID;
IF EXISTS (SELECT 1 FROM dbo.SilinenKayitArsivi WHERE ArsivID = @ArsivID)
    THROW 59000, N'TEST BASARISIZ: SilinenKayitArsivi_Sil', 1;
INSERT INTO @Test (TestAdi, Durum, Aciklama) VALUES (N'SilinenKayitArsivi_Sil (SP)', N'BASARILI', N'Manuel arşiv kaydı silindi.');

/* --- A9) Transaction içi arşiv farkı: 4 trigger arşivi (satış, giriş, üye, eğitmen) --- */
IF (SELECT COUNT(*) FROM dbo.SilinenKayitArsivi) - @ArsivBaslangic <> 4
    THROW 59000, N'TEST BASARISIZ: Trigger arşiv kayıt sayısı beklenen 4 değil.', 1;
INSERT INTO @Test (TestAdi, Durum, Aciklama) VALUES (N'Trigger arşiv toplamı', N'BASARILI', N'4 silme işlemi (Satış, Giriş, Üye, Eğitmen) 4 arşiv kaydı oluşturdu.');

ROLLBACK;

IF @@TRANCOUNT <> 0 THROW 59000, N'TEST BASARISIZ: Transaction rollback edilemedi.', 1;
IF (SELECT COUNT(*) FROM dbo.SilinenKayitArsivi) <> @ArsivBaslangic
    THROW 59000, N'TEST BASARISIZ: Rollback sonrası arşiv başlangıç durumuna dönmedi.', 1;
INSERT INTO @Test (TestAdi, Durum, Aciklama) VALUES (N'Rollback ile temiz durum', N'BASARILI', N'Pozitif testlerin veritabanı kalıcı değişikliği bırakmadı doğrulandı.');

/* ============================================================
   B) NEGATIF (BEKLENEN HATA) TESTLERI
   ============================================================ */
DECLARE @Beklenen INT;

/* B1) Pasif paketle üye ekleme engeli (TR_Uyeler_Ekle) */
BEGIN TRY
    EXEC dbo.sp_Uyeler_Ekle
        @TcKimlikNo = '19999999992', @Ad = N'Pasif', @Soyad = N'Paket Testi', @Telefon = N'0555 999 00 04', @UyelikPaketID = @PasifPaketID,
        @EgitmenID = @AktifEgitmenID, @UyelikBaslangicTarihi = @Bugun, @UyelikBitisTarihi = @BirAySonra;
    THROW 59001, N'TEST BASARISIZ: Pasif paketle üye eklenebildi.', 1;
END TRY
BEGIN CATCH
    IF ERROR_NUMBER() <> 51001 THROW;
    IF EXISTS (SELECT 1 FROM dbo.Uyeler WHERE TcKimlikNo = '19999999992') THROW 59001, N'TEST BASARISIZ: Hatalı kayıt eklenmiş.', 1;
    INSERT INTO @Test (TestAdi, Durum, Aciklama) VALUES (N'TR_Uyeler_Ekle: pasif paket engeli', N'BASARILI', N'Beklenen hata 51001 alındı, kayıt eklenmedi.');
END CATCH;

/* B2) Pasif eğitmenle üye ekleme engeli (TR_Uyeler_Ekle) */
BEGIN TRY
    EXEC dbo.sp_Uyeler_Ekle
        @TcKimlikNo = '19999999993', @Ad = N'Pasif', @Soyad = N'Eğitmen Testi', @Telefon = N'0555 999 00 05', @UyelikPaketID = @AktifPaketID,
        @EgitmenID = @PasifEgitmenID, @UyelikBaslangicTarihi = @Bugun, @UyelikBitisTarihi = @BirAySonra;
    THROW 59001, N'TEST BASARISIZ: Pasif eğitmenle üye eklenebildi.', 1;
END TRY
BEGIN CATCH
    IF ERROR_NUMBER() <> 51001 THROW;
    IF EXISTS (SELECT 1 FROM dbo.Uyeler WHERE TcKimlikNo = '19999999993') THROW 59001, N'TEST BASARISIZ: Hatalı kayıt eklenmiş.', 1;
    INSERT INTO @Test (TestAdi, Durum, Aciklama) VALUES (N'TR_Uyeler_Ekle: pasif eğitmen engeli', N'BASARILI', N'Beklenen hata 51001 alındı, kayıt eklenmedi.');
END CATCH;

/* B3) Pasif paketle satış engeli (TR_Satislar_Ekle) */
BEGIN TRY
    EXEC dbo.sp_Satislar_Ekle
        @UyeID = @AhmetID, @PaketID = @PasifPaketID, @EgitmenID = @AktifEgitmenID, @Adet = 1, @BirimFiyat = NULL,
        @IndirimTutar = 0.00, @OdemeYontemi = N'Nakit', @Aciklama = N'Negatif test';
    THROW 59001, N'TEST BASARISIZ: Pasif paketle satış yapılabildi.', 1;
END TRY
BEGIN CATCH
    IF ERROR_NUMBER() <> 51101 THROW;
    IF EXISTS (SELECT 1 FROM dbo.Satislar WHERE UyeID = @AhmetID AND PaketID = @PasifPaketID) THROW 59001, N'TEST BASARISIZ: Hatalı satış eklenmiş.', 1;
    INSERT INTO @Test (TestAdi, Durum, Aciklama) VALUES (N'TR_Satislar_Ekle: pasif paket engeli', N'BASARILI', N'Beklenen hata 51101 alındı, satış eklenmedi.');
END CATCH;

/* B4) Pasif üyeye satış engeli (TR_Satislar_Ekle) */
BEGIN TRY
    EXEC dbo.sp_Satislar_Ekle
        @UyeID = @CanID, @PaketID = @AktifPaketID, @EgitmenID = @AktifEgitmenID, @Adet = 1, @BirimFiyat = NULL,
        @IndirimTutar = 0.00, @OdemeYontemi = N'Nakit', @Aciklama = N'Negatif test';
    THROW 59001, N'TEST BASARISIZ: Pasif üyeye satış yapılabildi.', 1;
END TRY
BEGIN CATCH
    IF ERROR_NUMBER() <> 51101 THROW;
    IF EXISTS (SELECT 1 FROM dbo.Satislar WHERE UyeID = @CanID) THROW 59001, N'TEST BASARISIZ: Hatalı satış eklenmiş.', 1;
    INSERT INTO @Test (TestAdi, Durum, Aciklama) VALUES (N'TR_Satislar_Ekle: pasif üye engeli', N'BASARILI', N'Beklenen hata 51101 alındı, satış eklenmedi.');
END CATCH;

/* B5) Aynı üyenin ikinci açık girişi engeli (TR_GirisLogları_Ekle) */
BEGIN TRY
    EXEC dbo.sp_GirisLogları_Ekle
        @UyeID = @ElifID, @GirisZamani = @Simdi, @CikisZamani = NULL, @GirisYontemi = N'QR Kod', @Notlar = N'Negatif test';
    THROW 59001, N'TEST BASARISIZ: İkinci açık giriş kaydı oluşturulabildi.', 1;
END TRY
BEGIN CATCH
    IF ERROR_NUMBER() <> 51202 THROW;
    IF (SELECT COUNT(*) FROM dbo.GirisLogları WHERE UyeID = @ElifID) <> @ElifLogSayisi THROW 59001, N'TEST BASARISIZ: Hatalı giriş kaydı eklenmiş.', 1;
    INSERT INTO @Test (TestAdi, Durum, Aciklama) VALUES (N'TR_GirisLogları_Ekle: ikinci açık giriş engeli', N'BASARILI', N'Beklenen hata 51202 alındı, kayıt eklenmedi.');
END CATCH;

/* B6) Pasif üyeye giriş engeli (TR_GirisLogları_Ekle) */
BEGIN TRY
    EXEC dbo.sp_GirisLogları_Ekle
        @UyeID = @CanID, @GirisZamani = @Simdi, @CikisZamani = NULL, @GirisYontemi = N'Manuel', @Notlar = N'Negatif test';
    THROW 59001, N'TEST BASARISIZ: Pasif üyeye giriş kaydı eklendi.', 1;
END TRY
BEGIN CATCH
    IF ERROR_NUMBER() <> 51201 THROW;
    IF EXISTS (SELECT 1 FROM dbo.GirisLogları WHERE UyeID = @CanID) THROW 59001, N'TEST BASARISIZ: Hatalı giriş kaydı eklenmiş.', 1;
    INSERT INTO @Test (TestAdi, Durum, Aciklama) VALUES (N'TR_GirisLogları_Ekle: pasif üye / tarih aralığı engeli', N'BASARILI', N'Beklenen hata 51201 alındı, kayıt eklenmedi.');
END CATCH;

/* B7) Bağımlı kaydı olan üyeyi silme engeli (FK + SP hata dönüşümü) */
BEGIN TRY
    EXEC dbo.sp_Uyeler_Sil @UyeID = @AhmetID;
    THROW 59001, N'TEST BASARISIZ: Bağımlı kaydı olan üye silinebildi.', 1;
END TRY
BEGIN CATCH
    IF ERROR_NUMBER() <> 50241 THROW;
    IF NOT EXISTS (SELECT 1 FROM dbo.Uyeler WHERE UyeID = @AhmetID) THROW 59001, N'TEST BASARISIZ: Üye silinmiş.', 1;
    IF (SELECT COUNT(*) FROM dbo.SilinenKayitArsivi) <> @ArsivBaslangic THROW 59001, N'TEST BASARISIZ: Başarısız silme arşiv kaydı oluşturmuş.', 1;
    INSERT INTO @Test (TestAdi, Durum, Aciklama) VALUES (N'sp_Uyeler_Sil: bağımlı kayıt (FK) engeli', N'BASARILI', N'Beklenen hata 50241 alındı; üye silinmedi, arşiv değişmedi.');
END CATCH;

/* B8) Geçersiz JSON ile arşiv ekleme engeli */
BEGIN TRY
    EXEC dbo.sp_SilinenKayitArsivi_Ekle
        @TabloAdi = N'Uyeler', @KayitID = 12346, @KayitOzeti = N'Geçersiz JSON testi', @KayitVerisi = N'{gecersiz-json', @IslemTuru = N'MANUEL';
    THROW 59001, N'TEST BASARISIZ: Geçersiz JSON ile arşiv kaydı eklenebildi.', 1;
END TRY
BEGIN CATCH
    IF ERROR_NUMBER() <> 50504 THROW;
    IF (SELECT COUNT(*) FROM dbo.SilinenKayitArsivi) <> @ArsivBaslangic THROW 59001, N'TEST BASARISIZ: Arşiv kaydı eklenmiş.', 1;
    INSERT INTO @Test (TestAdi, Durum, Aciklama) VALUES (N'sp_SilinenKayitArsivi_Ekle: geçersiz JSON engeli', N'BASARILI', N'Beklenen hata 50504 alındı, kayıt eklenmedi.');
END CATCH;

/* B9) Tekrarlanan T.C. kimlik numarası engeli */
BEGIN TRY
    EXEC dbo.sp_Egitmenler_Ekle
        @TcKimlikNo = '20000000001', @Ad = N'Kopya', @Soyad = N'Eğitmen', @UzmanlikAlani = N'Fitness',
        @Telefon = N'0555 999 00 06', @Eposta = N'kopya.egitmen@example.com', @IseBaslamaTarihi = @IseBaslama, @Aktif = 1;
    THROW 59001, N'TEST BASARISIZ: Tekrarlanan T.C. ile eğitmen eklenebildi.', 1;
END TRY
BEGIN CATCH
    IF ERROR_NUMBER() <> 50105 THROW;
    INSERT INTO @Test (TestAdi, Durum, Aciklama) VALUES (N'sp_Egitmenler_Ekle: tekrarlanan T.C. engeli', N'BASARILI', N'Beklenen hata 50105 alındı, kayıt eklenmedi.');
END CATCH;

/* B10) Bağımlı paketi silme engeli */
BEGIN TRY
    EXEC dbo.sp_UyelikPaketleri_Sil @PaketID = @AktifPaketID;
    THROW 59001, N'TEST BASARISIZ: Bağımlı paket silinebildi.', 1;
END TRY
BEGIN CATCH
    IF ERROR_NUMBER() <> 50021 THROW;
    IF NOT EXISTS (SELECT 1 FROM dbo.UyelikPaketleri WHERE PaketID = @AktifPaketID) THROW 59001, N'TEST BASARISIZ: Paket silinmiş.', 1;
    INSERT INTO @Test (TestAdi, Durum, Aciklama) VALUES (N'sp_UyelikPaketleri_Sil: bağımlı kayıt engeli', N'BASARILI', N'Beklenen hata 50021 alındı, paket silinmedi.');
END CATCH;

/* B11) Index'lerin gerçekten kullanılabilir olduğunu zorunlu index ipucuyla doğrula */
IF NOT EXISTS (SELECT 1 FROM dbo.Uyeler WITH (INDEX(IX_Uyeler_AdSoyad)) WHERE Soyad LIKE N'Y%')
    THROW 59001, N'TEST BASARISIZ: IX_Uyeler_AdSoyad kullanılamadı.', 1;
IF NOT EXISTS (SELECT 1 FROM dbo.Satislar WITH (INDEX(IX_Satislar_SatisTarihi)) WHERE SatisTarihi >= DATEADD(DAY, -100, SYSDATETIME()))
    THROW 59001, N'TEST BASARISIZ: IX_Satislar_SatisTarihi kullanılamadı.', 1;
IF NOT EXISTS (SELECT 1 FROM dbo.GirisLogları WITH (INDEX(IX_GirisLoglari_Uye_GirisZamani)) WHERE UyeID = @ElifID)
    THROW 59001, N'TEST BASARISIZ: IX_GirisLoglari_Uye_GirisZamani kullanılamadı.', 1;
INSERT INTO @Test (TestAdi, Durum, Aciklama) VALUES (N'Index kullanılabilirlik testi (3 tablo)', N'BASARILI', N'Üç arama indexi zorunlu index ipucuyla sorgularda kullanıldı.');

/* ============================================================
   C) TEST RAPORU
   ============================================================ */
IF EXISTS (SELECT 1 FROM @Test WHERE Durum <> N'BASARILI')
    THROW 59002, N'TEST BASARISIZ: Bir veya daha fazla test geçmedi.', 1;

SELECT TestNo, TestAdi, Durum, Aciklama
FROM @Test
ORDER BY TestNo;

SELECT COUNT(*) AS ToplamTest,
       SUM(CASE WHEN Durum = N'BASARILI' THEN 1 ELSE 0 END) AS BasariliTest,
       SUM(CASE WHEN Durum <> N'BASARILI' THEN 1 ELSE 0 END) AS BasarisizTest
FROM @Test;

PRINT N'TÜM SQL TESTLERİ BAŞARIYLA TAMAMLANDI.';
