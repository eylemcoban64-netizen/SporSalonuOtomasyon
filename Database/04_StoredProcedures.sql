/* ============================================================
   Spor Salonu Otomasyonu - 04 Stored Procedure'ler (CRUD)
   Her tablo icin 4 prosedur: Ekle / Listele / Guncelle / Sil
   Toplam 6 tablo x 4 = 24 prosedur.
   ============================================================ */
USE [SporSalonuOtomasyonDB];
GO
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

/* ============================================================
   1) UYELIK PAKETLERI
   ============================================================ */
CREATE OR ALTER PROCEDURE dbo.sp_UyelikPaketleri_Ekle
    @PaketAdi NVARCHAR(80),
    @SureAy   SMALLINT,
    @Fiyat    DECIMAL(10,2),
    @Aciklama NVARCHAR(300) = NULL,
    @Aktif    BIT = 1
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    SET @PaketAdi = NULLIF(LTRIM(RTRIM(@PaketAdi)), N'');
    SET @Aciklama = NULLIF(LTRIM(RTRIM(@Aciklama)), N'');

    IF @PaketAdi IS NULL
        THROW 50001, N'Paket adı boş olamaz.', 1;
    IF @SureAy IS NULL OR @SureAy NOT BETWEEN 1 AND 60
        THROW 50002, N'Paket süresi 1 ile 60 ay arasında olmalıdır.', 1;
    IF @Fiyat IS NULL OR @Fiyat < 0
        THROW 50003, N'Paket fiyatı sıfırdan küçük olamaz.', 1;
    IF EXISTS (SELECT 1 FROM dbo.UyelikPaketleri WHERE PaketAdi = @PaketAdi)
        THROW 50004, N'Bu paket adı zaten kayıtlı.', 1;

    INSERT INTO dbo.UyelikPaketleri (PaketAdi, Aciklama, SureAy, Fiyat, Aktif)
    VALUES (@PaketAdi, @Aciklama, @SureAy, @Fiyat, ISNULL(@Aktif, 1));

    SELECT CAST(SCOPE_IDENTITY() AS INT) AS YeniID;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_UyelikPaketleri_Listele
    @Arama NVARCHAR(80) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET @Arama = NULLIF(LTRIM(RTRIM(@Arama)), N'');

    SELECT PaketID, PaketAdi, Aciklama, SureAy, Fiyat, Aktif, OlusturmaTarihi
    FROM dbo.UyelikPaketleri
    WHERE @Arama IS NULL
       OR PaketAdi LIKE @Arama + N'%'
       OR Aciklama LIKE N'%' + @Arama + N'%'
    ORDER BY Aktif DESC, PaketAdi;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_UyelikPaketleri_Guncelle
    @PaketID  INT,
    @PaketAdi NVARCHAR(80),
    @SureAy   SMALLINT,
    @Fiyat    DECIMAL(10,2),
    @Aciklama NVARCHAR(300) = NULL,
    @Aktif    BIT = 1
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    SET @PaketAdi = NULLIF(LTRIM(RTRIM(@PaketAdi)), N'');
    SET @Aciklama = NULLIF(LTRIM(RTRIM(@Aciklama)), N'');

    IF NOT EXISTS (SELECT 1 FROM dbo.UyelikPaketleri WHERE PaketID = @PaketID)
        THROW 50010, N'Güncellenecek paket bulunamadı.', 1;
    IF @PaketAdi IS NULL
        THROW 50011, N'Paket adı boş olamaz.', 1;
    IF @SureAy IS NULL OR @SureAy NOT BETWEEN 1 AND 60
        THROW 50012, N'Paket süresi 1 ile 60 ay arasında olmalıdır.', 1;
    IF @Fiyat IS NULL OR @Fiyat < 0
        THROW 50013, N'Paket fiyatı sıfırdan küçük olamaz.', 1;
    IF EXISTS (SELECT 1 FROM dbo.UyelikPaketleri WHERE PaketAdi = @PaketAdi AND PaketID <> @PaketID)
        THROW 50014, N'Bu paket adı başka bir pakette kullanılıyor.', 1;

    UPDATE dbo.UyelikPaketleri
       SET PaketAdi = @PaketAdi,
           Aciklama = @Aciklama,
           SureAy = @SureAy,
           Fiyat = @Fiyat,
           Aktif = ISNULL(@Aktif, 1)
     WHERE PaketID = @PaketID;

    SELECT 1 AS EtkilenenSatir;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_UyelikPaketleri_Sil
    @PaketID INT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.UyelikPaketleri WHERE PaketID = @PaketID)
        THROW 50020, N'Silinecek paket bulunamadı.', 1;

    BEGIN TRY
        DELETE FROM dbo.UyelikPaketleri WHERE PaketID = @PaketID;
        SELECT 1 AS EtkilenenSatir;
    END TRY
    BEGIN CATCH
        IF ERROR_NUMBER() = 547
            THROW 50021, N'Bu pakete bağlı üye veya satış kayıtları olduğu için paket silinemez. Paketi pasif duruma alabilirsiniz.', 1;
        THROW;
    END CATCH
END
GO

/* ============================================================
   2) EGITMENLER
   ============================================================ */
CREATE OR ALTER PROCEDURE dbo.sp_Egitmenler_Ekle
    @TcKimlikNo       CHAR(11),
    @Ad               NVARCHAR(50),
    @Soyad            NVARCHAR(50),
    @UzmanlikAlani    NVARCHAR(80),
    @Telefon          NVARCHAR(20),
    @Eposta           NVARCHAR(120) = NULL,
    @IseBaslamaTarihi DATE = NULL,
    @Aktif            BIT = 1
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    SET @TcKimlikNo = LTRIM(RTRIM(@TcKimlikNo));
    SET @Ad = NULLIF(LTRIM(RTRIM(@Ad)), N'');
    SET @Soyad = NULLIF(LTRIM(RTRIM(@Soyad)), N'');
    SET @UzmanlikAlani = NULLIF(LTRIM(RTRIM(@UzmanlikAlani)), N'');
    SET @Telefon = NULLIF(LTRIM(RTRIM(@Telefon)), N'');
    SET @Eposta = NULLIF(LTRIM(RTRIM(@Eposta)), N'');
    SET @IseBaslamaTarihi = ISNULL(@IseBaslamaTarihi, CAST(GETDATE() AS DATE));

    IF @TcKimlikNo IS NULL OR LEN(@TcKimlikNo) <> 11 OR @TcKimlikNo LIKE N'%[^0-9]%'
        THROW 50101, N'T.C. kimlik numarası 11 haneli olmalı ve yalnızca rakamlardan oluşmalıdır.', 1;
    IF @Ad IS NULL OR @Soyad IS NULL OR @UzmanlikAlani IS NULL OR @Telefon IS NULL
        THROW 50102, N'Ad, soyad, uzmanlık alanı ve telefon alanları zorunludur.', 1;
    IF @Eposta IS NOT NULL AND @Eposta NOT LIKE N'%_@_%._%'
        THROW 50103, N'Geçerli bir e-posta adresi giriniz.', 1;
    IF @IseBaslamaTarihi > CAST(GETDATE() AS DATE)
        THROW 50104, N'İşe başlama tarihi gelecekte olamaz.', 1;
    IF EXISTS (SELECT 1 FROM dbo.Egitmenler WHERE TcKimlikNo = @TcKimlikNo)
        THROW 50105, N'Bu T.C. kimlik numarası ile kayıtlı bir eğitmen zaten var.', 1;
    IF @Eposta IS NOT NULL AND EXISTS (SELECT 1 FROM dbo.Egitmenler WHERE Eposta = @Eposta)
        THROW 50106, N'Bu e-posta adresi başka bir eğitmende kayıtlı.', 1;

    INSERT INTO dbo.Egitmenler (TcKimlikNo, Ad, Soyad, UzmanlikAlani, Telefon, Eposta, IseBaslamaTarihi, Aktif)
    VALUES (@TcKimlikNo, @Ad, @Soyad, @UzmanlikAlani, @Telefon, @Eposta, @IseBaslamaTarihi, ISNULL(@Aktif, 1));

    SELECT CAST(SCOPE_IDENTITY() AS INT) AS YeniID;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_Egitmenler_Listele
    @Arama NVARCHAR(100) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET @Arama = NULLIF(LTRIM(RTRIM(@Arama)), N'');

    SELECT EgitmenID, TcKimlikNo, Ad, Soyad, UzmanlikAlani, Telefon, Eposta,
           IseBaslamaTarihi, Aktif, OlusturmaTarihi
    FROM dbo.Egitmenler
    WHERE @Arama IS NULL
       OR Ad LIKE @Arama + N'%'
       OR Soyad LIKE @Arama + N'%'
       OR TcKimlikNo LIKE N'%' + @Arama + N'%'
       OR Telefon LIKE N'%' + @Arama + N'%'
       OR UzmanlikAlani LIKE N'%' + @Arama + N'%'
       OR Eposta LIKE N'%' + @Arama + N'%'
    ORDER BY Aktif DESC, Ad, Soyad;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_Egitmenler_Guncelle
    @EgitmenID        INT,
    @TcKimlikNo       CHAR(11),
    @Ad               NVARCHAR(50),
    @Soyad            NVARCHAR(50),
    @UzmanlikAlani    NVARCHAR(80),
    @Telefon          NVARCHAR(20),
    @Eposta           NVARCHAR(120) = NULL,
    @IseBaslamaTarihi DATE = NULL,
    @Aktif            BIT = 1
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    SET @TcKimlikNo = LTRIM(RTRIM(@TcKimlikNo));
    SET @Ad = NULLIF(LTRIM(RTRIM(@Ad)), N'');
    SET @Soyad = NULLIF(LTRIM(RTRIM(@Soyad)), N'');
    SET @UzmanlikAlani = NULLIF(LTRIM(RTRIM(@UzmanlikAlani)), N'');
    SET @Telefon = NULLIF(LTRIM(RTRIM(@Telefon)), N'');
    SET @Eposta = NULLIF(LTRIM(RTRIM(@Eposta)), N'');
    SET @IseBaslamaTarihi = ISNULL(@IseBaslamaTarihi, CAST(GETDATE() AS DATE));

    IF NOT EXISTS (SELECT 1 FROM dbo.Egitmenler WHERE EgitmenID = @EgitmenID)
        THROW 50110, N'Güncellenecek eğitmen bulunamadı.', 1;
    IF @TcKimlikNo IS NULL OR LEN(@TcKimlikNo) <> 11 OR @TcKimlikNo LIKE N'%[^0-9]%'
        THROW 50111, N'T.C. kimlik numarası 11 haneli olmalı ve yalnızca rakamlardan oluşmalıdır.', 1;
    IF @Ad IS NULL OR @Soyad IS NULL OR @UzmanlikAlani IS NULL OR @Telefon IS NULL
        THROW 50112, N'Ad, soyad, uzmanlık alanı ve telefon alanları zorunludur.', 1;
    IF @Eposta IS NOT NULL AND @Eposta NOT LIKE N'%_@_%._%'
        THROW 50113, N'Geçerli bir e-posta adresi giriniz.', 1;
    IF @IseBaslamaTarihi > CAST(GETDATE() AS DATE)
        THROW 50114, N'İşe başlama tarihi gelecekte olamaz.', 1;
    IF EXISTS (SELECT 1 FROM dbo.Egitmenler WHERE TcKimlikNo = @TcKimlikNo AND EgitmenID <> @EgitmenID)
        THROW 50115, N'Bu T.C. kimlik numarası başka bir eğitmende kayıtlı.', 1;
    IF @Eposta IS NOT NULL AND EXISTS (SELECT 1 FROM dbo.Egitmenler WHERE Eposta = @Eposta AND EgitmenID <> @EgitmenID)
        THROW 50116, N'Bu e-posta adresi başka bir eğitmende kayıtlı.', 1;

    UPDATE dbo.Egitmenler
       SET TcKimlikNo = @TcKimlikNo,
           Ad = @Ad,
           Soyad = @Soyad,
           UzmanlikAlani = @UzmanlikAlani,
           Telefon = @Telefon,
           Eposta = @Eposta,
           IseBaslamaTarihi = @IseBaslamaTarihi,
           Aktif = ISNULL(@Aktif, 1)
     WHERE EgitmenID = @EgitmenID;

    SELECT 1 AS EtkilenenSatir;
END
GO

/* Egitmenler silme: INSTEAD OF DELETE trigger'i fiziksel silme yerine
   pasife alma + arsivleme yapar. Bu prosedur DELETE komutunu tetikler. */
CREATE OR ALTER PROCEDURE dbo.sp_Egitmenler_Sil
    @EgitmenID INT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.Egitmenler WHERE EgitmenID = @EgitmenID)
        THROW 50120, N'Silinecek eğitmen bulunamadı.', 1;

    DELETE FROM dbo.Egitmenler WHERE EgitmenID = @EgitmenID;

    SELECT 1 AS EtkilenenSatir, N'INSTEAD_OF_DELETE' AS TriggerTuru;
END
GO

/* ============================================================
   3) UYELER
   ============================================================ */
CREATE OR ALTER PROCEDURE dbo.sp_Uyeler_Ekle
    @TcKimlikNo            CHAR(11),
    @Ad                    NVARCHAR(50),
    @Soyad                 NVARCHAR(50),
    @Telefon               NVARCHAR(20),
    @UyelikPaketID         INT,
    @DogumTarihi           DATE = NULL,
    @Cinsiyet              NVARCHAR(12) = N'Belirtilmedi',
    @Eposta                NVARCHAR(120) = NULL,
    @Adres                 NVARCHAR(300) = NULL,
    @EgitmenID             INT = NULL,
    @UyelikBaslangicTarihi DATE = NULL,
    @UyelikBitisTarihi     DATE = NULL,
    @Aktif                 BIT = 1
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @SureAy SMALLINT;

    SET @TcKimlikNo = LTRIM(RTRIM(@TcKimlikNo));
    SET @Ad = NULLIF(LTRIM(RTRIM(@Ad)), N'');
    SET @Soyad = NULLIF(LTRIM(RTRIM(@Soyad)), N'');
    SET @Telefon = NULLIF(LTRIM(RTRIM(@Telefon)), N'');
    SET @Cinsiyet = ISNULL(NULLIF(LTRIM(RTRIM(@Cinsiyet)), N''), N'Belirtilmedi');
    SET @Eposta = NULLIF(LTRIM(RTRIM(@Eposta)), N'');
    SET @Adres = NULLIF(LTRIM(RTRIM(@Adres)), N'');
    SET @UyelikBaslangicTarihi = ISNULL(@UyelikBaslangicTarihi, CAST(GETDATE() AS DATE));

    IF @TcKimlikNo IS NULL OR LEN(@TcKimlikNo) <> 11 OR @TcKimlikNo LIKE N'%[^0-9]%'
        THROW 50201, N'T.C. kimlik numarası 11 haneli olmalı ve yalnızca rakamlardan oluşmalıdır.', 1;
    IF @Ad IS NULL OR @Soyad IS NULL OR @Telefon IS NULL
        THROW 50202, N'Ad, soyad ve telefon alanları zorunludur.', 1;
    IF @Cinsiyet NOT IN (N'Kadın', N'Erkek', N'Belirtilmedi')
        THROW 50203, N'Cinsiyet değeri Kadın, Erkek veya Belirtilmedi olmalıdır.', 1;
    IF @DogumTarihi IS NOT NULL AND @DogumTarihi > CAST(GETDATE() AS DATE)
        THROW 50204, N'Doğum tarihi gelecekte olamaz.', 1;
    IF @Eposta IS NOT NULL AND @Eposta NOT LIKE N'%_@_%._%'
        THROW 50205, N'Geçerli bir e-posta adresi giriniz.', 1;
    IF EXISTS (SELECT 1 FROM dbo.Uyeler WHERE TcKimlikNo = @TcKimlikNo)
        THROW 50206, N'Bu T.C. kimlik numarası ile kayıtlı bir üye zaten var.', 1;
    IF @Eposta IS NOT NULL AND EXISTS (SELECT 1 FROM dbo.Uyeler WHERE Eposta = @Eposta)
        THROW 50207, N'Bu e-posta adresi başka bir üyede kayıtlı.', 1;

    SELECT @SureAy = SureAy FROM dbo.UyelikPaketleri WHERE PaketID = @UyelikPaketID;
    IF @SureAy IS NULL
        THROW 50208, N'Seçilen üyelik paketi bulunamadı.', 1;
    IF @EgitmenID IS NOT NULL AND NOT EXISTS (SELECT 1 FROM dbo.Egitmenler WHERE EgitmenID = @EgitmenID)
        THROW 50209, N'Seçilen eğitmen bulunamadı.', 1;

    SET @UyelikBitisTarihi = ISNULL(@UyelikBitisTarihi, DATEADD(MONTH, @SureAy, @UyelikBaslangicTarihi));
    IF @UyelikBitisTarihi < @UyelikBaslangicTarihi
        THROW 50210, N'Üyelik bitiş tarihi başlangıç tarihinden önce olamaz.', 1;

    INSERT INTO dbo.Uyeler
        (TcKimlikNo, Ad, Soyad, DogumTarihi, Cinsiyet, Telefon, Eposta, Adres,
         UyelikPaketID, EgitmenID, UyelikBaslangicTarihi, UyelikBitisTarihi, Aktif)
    VALUES
        (@TcKimlikNo, @Ad, @Soyad, @DogumTarihi, @Cinsiyet, @Telefon, @Eposta, @Adres,
         @UyelikPaketID, @EgitmenID, @UyelikBaslangicTarihi, @UyelikBitisTarihi, ISNULL(@Aktif, 1));

    SELECT CAST(SCOPE_IDENTITY() AS INT) AS YeniID;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_Uyeler_Listele
    @Arama NVARCHAR(100) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET @Arama = NULLIF(LTRIM(RTRIM(@Arama)), N'');

    SELECT u.UyeID, u.TcKimlikNo, u.Ad, u.Soyad, u.DogumTarihi, u.Cinsiyet,
           u.Telefon, u.Eposta, u.Adres,
           u.UyelikPaketID, p.PaketAdi,
           u.EgitmenID, COALESCE(e.Ad + N' ' + e.Soyad, N'Atanmadı') AS EgitmenAdSoyad,
           u.UyelikBaslangicTarihi, u.UyelikBitisTarihi, u.Aktif, u.OlusturmaTarihi
    FROM dbo.Uyeler AS u
    INNER JOIN dbo.UyelikPaketleri AS p ON p.PaketID = u.UyelikPaketID
    LEFT JOIN dbo.Egitmenler AS e ON e.EgitmenID = u.EgitmenID
    WHERE @Arama IS NULL
       OR u.Ad LIKE @Arama + N'%'
       OR u.Soyad LIKE @Arama + N'%'
       OR u.TcKimlikNo LIKE N'%' + @Arama + N'%'
       OR u.Telefon LIKE N'%' + @Arama + N'%'
       OR u.Eposta LIKE N'%' + @Arama + N'%'
       OR p.PaketAdi LIKE N'%' + @Arama + N'%'
    ORDER BY u.Aktif DESC, u.Soyad, u.Ad;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_Uyeler_Guncelle
    @UyeID                 INT,
    @TcKimlikNo            CHAR(11),
    @Ad                    NVARCHAR(50),
    @Soyad                 NVARCHAR(50),
    @Telefon               NVARCHAR(20),
    @UyelikPaketID         INT,
    @DogumTarihi           DATE = NULL,
    @Cinsiyet              NVARCHAR(12) = N'Belirtilmedi',
    @Eposta                NVARCHAR(120) = NULL,
    @Adres                 NVARCHAR(300) = NULL,
    @EgitmenID             INT = NULL,
    @UyelikBaslangicTarihi DATE = NULL,
    @UyelikBitisTarihi     DATE = NULL,
    @Aktif                 BIT = 1
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @SureAy SMALLINT;

    SET @TcKimlikNo = LTRIM(RTRIM(@TcKimlikNo));
    SET @Ad = NULLIF(LTRIM(RTRIM(@Ad)), N'');
    SET @Soyad = NULLIF(LTRIM(RTRIM(@Soyad)), N'');
    SET @Telefon = NULLIF(LTRIM(RTRIM(@Telefon)), N'');
    SET @Cinsiyet = ISNULL(NULLIF(LTRIM(RTRIM(@Cinsiyet)), N''), N'Belirtilmedi');
    SET @Eposta = NULLIF(LTRIM(RTRIM(@Eposta)), N'');
    SET @Adres = NULLIF(LTRIM(RTRIM(@Adres)), N'');

    IF NOT EXISTS (SELECT 1 FROM dbo.Uyeler WHERE UyeID = @UyeID)
        THROW 50220, N'Güncellenecek üye bulunamadı.', 1;
    IF @TcKimlikNo IS NULL OR LEN(@TcKimlikNo) <> 11 OR @TcKimlikNo LIKE N'%[^0-9]%'
        THROW 50221, N'T.C. kimlik numarası 11 haneli olmalı ve yalnızca rakamlardan oluşmalıdır.', 1;
    IF @Ad IS NULL OR @Soyad IS NULL OR @Telefon IS NULL
        THROW 50222, N'Ad, soyad ve telefon alanları zorunludur.', 1;
    IF @Cinsiyet NOT IN (N'Kadın', N'Erkek', N'Belirtilmedi')
        THROW 50223, N'Cinsiyet değeri Kadın, Erkek veya Belirtilmedi olmalıdır.', 1;
    IF @DogumTarihi IS NOT NULL AND @DogumTarihi > CAST(GETDATE() AS DATE)
        THROW 50224, N'Doğum tarihi gelecekte olamaz.', 1;
    IF @Eposta IS NOT NULL AND @Eposta NOT LIKE N'%_@_%._%'
        THROW 50225, N'Geçerli bir e-posta adresi giriniz.', 1;
    IF EXISTS (SELECT 1 FROM dbo.Uyeler WHERE TcKimlikNo = @TcKimlikNo AND UyeID <> @UyeID)
        THROW 50226, N'Bu T.C. kimlik numarası başka bir üyede kayıtlı.', 1;
    IF @Eposta IS NOT NULL AND EXISTS (SELECT 1 FROM dbo.Uyeler WHERE Eposta = @Eposta AND UyeID <> @UyeID)
        THROW 50227, N'Bu e-posta adresi başka bir üyede kayıtlı.', 1;

    SELECT @UyelikBaslangicTarihi = ISNULL(@UyelikBaslangicTarihi, UyelikBaslangicTarihi)
    FROM dbo.Uyeler WHERE UyeID = @UyeID;

    SELECT @SureAy = SureAy FROM dbo.UyelikPaketleri WHERE PaketID = @UyelikPaketID;
    IF @SureAy IS NULL
        THROW 50228, N'Seçilen üyelik paketi bulunamadı.', 1;
    IF @EgitmenID IS NOT NULL AND NOT EXISTS (SELECT 1 FROM dbo.Egitmenler WHERE EgitmenID = @EgitmenID)
        THROW 50229, N'Seçilen eğitmen bulunamadı.', 1;

    SET @UyelikBitisTarihi = ISNULL(@UyelikBitisTarihi, DATEADD(MONTH, @SureAy, @UyelikBaslangicTarihi));
    IF @UyelikBitisTarihi < @UyelikBaslangicTarihi
        THROW 50230, N'Üyelik bitiş tarihi başlangıç tarihinden önce olamaz.', 1;

    UPDATE dbo.Uyeler
       SET TcKimlikNo = @TcKimlikNo,
           Ad = @Ad,
           Soyad = @Soyad,
           DogumTarihi = @DogumTarihi,
           Cinsiyet = @Cinsiyet,
           Telefon = @Telefon,
           Eposta = @Eposta,
           Adres = @Adres,
           UyelikPaketID = @UyelikPaketID,
           EgitmenID = @EgitmenID,
           UyelikBaslangicTarihi = @UyelikBaslangicTarihi,
           UyelikBitisTarihi = @UyelikBitisTarihi,
           Aktif = ISNULL(@Aktif, 1)
     WHERE UyeID = @UyeID;

    SELECT 1 AS EtkilenenSatir;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_Uyeler_Sil
    @UyeID INT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.Uyeler WHERE UyeID = @UyeID)
        THROW 50240, N'Silinecek üye bulunamadı.', 1;

    BEGIN TRY
        DELETE FROM dbo.Uyeler WHERE UyeID = @UyeID;
        SELECT 1 AS EtkilenenSatir;
    END TRY
    BEGIN CATCH
        IF ERROR_NUMBER() = 547
            THROW 50241, N'Bu üyeye bağlı satış veya giriş kaydı olduğu için üye silinemez. Bağlı kayıtları silin veya üyeyi pasif duruma alın.', 1;
        THROW;
    END CATCH
END
GO

/* ============================================================
   4) SATISLAR
   ============================================================ */
CREATE OR ALTER PROCEDURE dbo.sp_Satislar_Ekle
    @UyeID          INT,
    @PaketID        INT,
    @EgitmenID      INT = NULL,
    @Adet           SMALLINT = 1,
    @BirimFiyat     DECIMAL(10,2) = NULL,
    @IndirimTutar   DECIMAL(10,2) = 0,
    @OdemeYontemi   NVARCHAR(20) = N'Nakit',
    @SatisTarihi    DATETIME2(0) = NULL,
    @Aciklama       NVARCHAR(300) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    SET @Adet = ISNULL(@Adet, 1);
    SET @IndirimTutar = ISNULL(@IndirimTutar, 0);
    SET @OdemeYontemi = ISNULL(NULLIF(LTRIM(RTRIM(@OdemeYontemi)), N''), N'Nakit');
    SET @SatisTarihi = ISNULL(@SatisTarihi, SYSDATETIME());
    SET @Aciklama = NULLIF(LTRIM(RTRIM(@Aciklama)), N'');

    IF @Adet NOT BETWEEN 1 AND 24
        THROW 50301, N'Satış adedi 1 ile 24 arasında olmalıdır.', 1;
    IF @IndirimTutar < 0
        THROW 50302, N'İndirim tutarı negatif olamaz.', 1;
    IF @OdemeYontemi NOT IN (N'Nakit', N'Kredi Kartı', N'Havale/EFT', N'Diğer')
        THROW 50303, N'Geçersiz ödeme yöntemi.', 1;

    IF @BirimFiyat IS NULL
        SELECT @BirimFiyat = Fiyat FROM dbo.UyelikPaketleri WHERE PaketID = @PaketID;
    IF @BirimFiyat IS NULL
        THROW 50304, N'Seçilen üyelik paketi bulunamadı.', 1;
    IF @BirimFiyat < 0
        THROW 50305, N'Birim fiyat negatif olamaz.', 1;
    IF @IndirimTutar > (@Adet * @BirimFiyat)
        THROW 50306, N'İndirim tutarı toplam tutardan büyük olamaz.', 1;

    INSERT INTO dbo.Satislar
        (SatisTarihi, UyeID, PaketID, EgitmenID, Adet, BirimFiyat, IndirimTutar, OdemeYontemi, Aciklama)
    VALUES
        (@SatisTarihi, @UyeID, @PaketID, @EgitmenID, @Adet, @BirimFiyat, @IndirimTutar, @OdemeYontemi, @Aciklama);

    SELECT CAST(SCOPE_IDENTITY() AS INT) AS YeniID;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_Satislar_Listele
    @Arama NVARCHAR(100) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET @Arama = NULLIF(LTRIM(RTRIM(@Arama)), N'');

    SELECT s.SatisID, s.SatisTarihi, s.UyeID,
           u.Ad + N' ' + u.Soyad AS UyeAdSoyad, u.TcKimlikNo AS UyeTcKimlikNo,
           s.PaketID, p.PaketAdi,
           s.EgitmenID, COALESCE(e.Ad + N' ' + e.Soyad, N'Atanmadı') AS EgitmenAdSoyad,
           s.Adet, s.BirimFiyat, s.IndirimTutar, s.ToplamTutar,
           s.OdemeYontemi, s.Aciklama, s.OlusturmaTarihi
    FROM dbo.Satislar AS s
    INNER JOIN dbo.Uyeler AS u ON u.UyeID = s.UyeID
    INNER JOIN dbo.UyelikPaketleri AS p ON p.PaketID = s.PaketID
    LEFT JOIN dbo.Egitmenler AS e ON e.EgitmenID = s.EgitmenID
    WHERE @Arama IS NULL
       OR u.Ad LIKE @Arama + N'%'
       OR u.Soyad LIKE @Arama + N'%'
       OR u.TcKimlikNo LIKE N'%' + @Arama + N'%'
       OR p.PaketAdi LIKE N'%' + @Arama + N'%'
       OR s.OdemeYontemi LIKE N'%' + @Arama + N'%'
       OR s.Aciklama LIKE N'%' + @Arama + N'%'
    ORDER BY s.SatisTarihi DESC, s.SatisID DESC;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_Satislar_Guncelle
    @SatisID        INT,
    @UyeID          INT,
    @PaketID        INT,
    @EgitmenID      INT = NULL,
    @Adet           SMALLINT = 1,
    @BirimFiyat     DECIMAL(10,2) = NULL,
    @IndirimTutar   DECIMAL(10,2) = 0,
    @OdemeYontemi   NVARCHAR(20) = N'Nakit',
    @SatisTarihi    DATETIME2(0) = NULL,
    @Aciklama       NVARCHAR(300) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    SET @Adet = ISNULL(@Adet, 1);
    SET @IndirimTutar = ISNULL(@IndirimTutar, 0);
    SET @OdemeYontemi = ISNULL(NULLIF(LTRIM(RTRIM(@OdemeYontemi)), N''), N'Nakit');
    SET @Aciklama = NULLIF(LTRIM(RTRIM(@Aciklama)), N'');

    IF NOT EXISTS (SELECT 1 FROM dbo.Satislar WHERE SatisID = @SatisID)
        THROW 50310, N'Güncellenecek satış bulunamadı.', 1;
    IF @Adet NOT BETWEEN 1 AND 24
        THROW 50311, N'Satış adedi 1 ile 24 arasında olmalıdır.', 1;
    IF @IndirimTutar < 0
        THROW 50312, N'İndirim tutarı negatif olamaz.', 1;
    IF @OdemeYontemi NOT IN (N'Nakit', N'Kredi Kartı', N'Havale/EFT', N'Diğer')
        THROW 50313, N'Geçersiz ödeme yöntemi.', 1;

    IF @BirimFiyat IS NULL
        SELECT @BirimFiyat = ISNULL(@BirimFiyat, Fiyat) FROM dbo.UyelikPaketleri WHERE PaketID = @PaketID;
    IF @BirimFiyat IS NULL
        THROW 50314, N'Seçilen üyelik paketi bulunamadı.', 1;
    IF @BirimFiyat < 0
        THROW 50315, N'Birim fiyat negatif olamaz.', 1;
    IF @IndirimTutar > (@Adet * @BirimFiyat)
        THROW 50316, N'İndirim tutarı toplam tutardan büyük olamaz.', 1;

    SELECT @SatisTarihi = ISNULL(@SatisTarihi, SatisTarihi)
    FROM dbo.Satislar WHERE SatisID = @SatisID;

    UPDATE dbo.Satislar
       SET SatisTarihi = @SatisTarihi,
           UyeID = @UyeID,
           PaketID = @PaketID,
           EgitmenID = @EgitmenID,
           Adet = @Adet,
           BirimFiyat = @BirimFiyat,
           IndirimTutar = @IndirimTutar,
           OdemeYontemi = @OdemeYontemi,
           Aciklama = @Aciklama
     WHERE SatisID = @SatisID;

    SELECT 1 AS EtkilenenSatir;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_Satislar_Sil
    @SatisID INT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.Satislar WHERE SatisID = @SatisID)
        THROW 50320, N'Silinecek satış bulunamadı.', 1;

    DELETE FROM dbo.Satislar WHERE SatisID = @SatisID;
    SELECT 1 AS EtkilenenSatir;
END
GO

/* ============================================================
   5) GIRIS LOGLARI
   ============================================================ */
CREATE OR ALTER PROCEDURE dbo.sp_GirisLogları_Ekle
    @UyeID        INT,
    @GirisZamani  DATETIME2(0) = NULL,
    @CikisZamani  DATETIME2(0) = NULL,
    @GirisYontemi NVARCHAR(20) = N'Manuel',
    @Notlar       NVARCHAR(250) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    SET @GirisZamani = ISNULL(@GirisZamani, SYSDATETIME());
    SET @GirisYontemi = ISNULL(NULLIF(LTRIM(RTRIM(@GirisYontemi)), N''), N'Manuel');
    SET @Notlar = NULLIF(LTRIM(RTRIM(@Notlar)), N'');

    IF @GirisYontemi NOT IN (N'QR Kod', N'Kart', N'Manuel')
        THROW 50401, N'Geçersiz giriş yöntemi. QR Kod, Kart veya Manuel seçiniz.', 1;
    IF @CikisZamani IS NOT NULL AND @CikisZamani < @GirisZamani
        THROW 50402, N'Çıkış zamanı giriş zamanından önce olamaz.', 1;

    INSERT INTO dbo.GirisLogları (UyeID, GirisZamani, CikisZamani, GirisYontemi, Notlar)
    VALUES (@UyeID, @GirisZamani, @CikisZamani, @GirisYontemi, @Notlar);

    SELECT CAST(SCOPE_IDENTITY() AS INT) AS YeniID;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_GirisLogları_Listele
    @Arama NVARCHAR(100) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET @Arama = NULLIF(LTRIM(RTRIM(@Arama)), N'');

    SELECT g.GirisID, g.UyeID,
           u.Ad + N' ' + u.Soyad AS UyeAdSoyad, u.TcKimlikNo AS UyeTcKimlikNo,
           g.GirisZamani, g.CikisZamani, g.GirisYontemi, g.Notlar, g.OlusturmaTarihi,
           CAST(DATEDIFF(MINUTE, g.GirisZamani, ISNULL(g.CikisZamani, SYSDATETIME())) AS INT) AS KalisDakika
    FROM dbo.GirisLogları AS g
    INNER JOIN dbo.Uyeler AS u ON u.UyeID = g.UyeID
    WHERE @Arama IS NULL
       OR u.Ad LIKE @Arama + N'%'
       OR u.Soyad LIKE @Arama + N'%'
       OR u.TcKimlikNo LIKE N'%' + @Arama + N'%'
       OR g.GirisYontemi LIKE N'%' + @Arama + N'%'
       OR g.Notlar LIKE N'%' + @Arama + N'%'
    ORDER BY g.GirisZamani DESC, g.GirisID DESC;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_GirisLogları_Guncelle
    @GirisID      INT,
    @UyeID        INT,
    @GirisZamani  DATETIME2(0),
    @CikisZamani  DATETIME2(0) = NULL,
    @GirisYontemi NVARCHAR(20) = N'Manuel',
    @Notlar       NVARCHAR(250) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    SET @GirisYontemi = ISNULL(NULLIF(LTRIM(RTRIM(@GirisYontemi)), N''), N'Manuel');
    SET @Notlar = NULLIF(LTRIM(RTRIM(@Notlar)), N'');

    IF NOT EXISTS (SELECT 1 FROM dbo.GirisLogları WHERE GirisID = @GirisID)
        THROW 50410, N'Güncellenecek giriş kaydı bulunamadı.', 1;
    IF @GirisYontemi NOT IN (N'QR Kod', N'Kart', N'Manuel')
        THROW 50411, N'Geçersiz giriş yöntemi. QR Kod, Kart veya Manuel seçiniz.', 1;
    IF @CikisZamani IS NOT NULL AND @CikisZamani < @GirisZamani
        THROW 50412, N'Çıkış zamanı giriş zamanından önce olamaz.', 1;

    UPDATE dbo.GirisLogları
       SET UyeID = @UyeID,
           GirisZamani = @GirisZamani,
           CikisZamani = @CikisZamani,
           GirisYontemi = @GirisYontemi,
           Notlar = @Notlar
     WHERE GirisID = @GirisID;

    SELECT 1 AS EtkilenenSatir;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_GirisLogları_Sil
    @GirisID INT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.GirisLogları WHERE GirisID = @GirisID)
        THROW 50420, N'Silinecek giriş kaydı bulunamadı.', 1;

    DELETE FROM dbo.GirisLogları WHERE GirisID = @GirisID;
    SELECT 1 AS EtkilenenSatir;
END
GO

/* ============================================================
   6) SILINEN KAYIT ARSIVI
   ============================================================ */
CREATE OR ALTER PROCEDURE dbo.sp_SilinenKayitArsivi_Ekle
    @TabloAdi       NVARCHAR(128),
    @KayitID        INT,
    @KayitOzeti     NVARCHAR(400),
    @KayitVerisi    NVARCHAR(MAX),
    @IslemTuru      NVARCHAR(30) = N'MANUEL',
    @SilinmeTarihi  DATETIME2(0) = NULL,
    @SilenKullanici NVARCHAR(128) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    SET @TabloAdi = NULLIF(LTRIM(RTRIM(@TabloAdi)), N'');
    SET @KayitOzeti = NULLIF(LTRIM(RTRIM(@KayitOzeti)), N'');
    SET @IslemTuru = ISNULL(NULLIF(LTRIM(RTRIM(@IslemTuru)), N''), N'MANUEL');
    SET @SilinmeTarihi = ISNULL(@SilinmeTarihi, SYSDATETIME());
    SET @SilenKullanici = ISNULL(NULLIF(LTRIM(RTRIM(@SilenKullanici)), N''), SUSER_SNAME());

    IF @TabloAdi IS NULL OR @KayitOzeti IS NULL
        THROW 50501, N'Tablo adı ve kayıt özeti boş olamaz.', 1;
    IF @KayitID IS NULL OR @KayitID <= 0
        THROW 50502, N'Kayıt ID pozitif bir tam sayı olmalıdır.', 1;
    IF @IslemTuru NOT IN (N'SILME', N'INSTEAD_OF_DELETE', N'MANUEL')
        THROW 50503, N'İşlem türü SILME, INSTEAD_OF_DELETE veya MANUEL olmalıdır.', 1;
    IF @KayitVerisi IS NULL OR ISJSON(@KayitVerisi) = 0
        THROW 50504, N'Kayıt verisi geçerli bir JSON metni olmalıdır.', 1;

    INSERT INTO dbo.SilinenKayitArsivi
        (TabloAdi, KayitID, IslemTuru, KayitOzeti, KayitVerisi, SilinmeTarihi, SilenKullanici)
    VALUES
        (@TabloAdi, @KayitID, @IslemTuru, @KayitOzeti, @KayitVerisi, @SilinmeTarihi, @SilenKullanici);

    SELECT CAST(SCOPE_IDENTITY() AS INT) AS YeniID;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_SilinenKayitArsivi_Listele
    @Arama   NVARCHAR(150) = NULL,
    @TabloAdi NVARCHAR(128) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET @Arama = NULLIF(LTRIM(RTRIM(@Arama)), N'');
    SET @TabloAdi = NULLIF(LTRIM(RTRIM(@TabloAdi)), N'');

    SELECT ArsivID, TabloAdi, KayitID, IslemTuru, KayitOzeti, KayitVerisi,
           SilinmeTarihi, SilenKullanici
    FROM dbo.SilinenKayitArsivi
    WHERE (@TabloAdi IS NULL OR TabloAdi = @TabloAdi)
      AND (@Arama IS NULL
           OR TabloAdi LIKE N'%' + @Arama + N'%'
           OR KayitOzeti LIKE N'%' + @Arama + N'%'
           OR KayitVerisi LIKE N'%' + @Arama + N'%'
           OR SilenKullanici LIKE N'%' + @Arama + N'%')
    ORDER BY SilinmeTarihi DESC, ArsivID DESC;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_SilinenKayitArsivi_Guncelle
    @ArsivID        INT,
    @TabloAdi       NVARCHAR(128),
    @KayitID        INT,
    @KayitOzeti     NVARCHAR(400),
    @KayitVerisi    NVARCHAR(MAX),
    @IslemTuru      NVARCHAR(30) = N'MANUEL',
    @SilinmeTarihi  DATETIME2(0) = NULL,
    @SilenKullanici NVARCHAR(128) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    SET @TabloAdi = NULLIF(LTRIM(RTRIM(@TabloAdi)), N'');
    SET @KayitOzeti = NULLIF(LTRIM(RTRIM(@KayitOzeti)), N'');
    SET @IslemTuru = ISNULL(NULLIF(LTRIM(RTRIM(@IslemTuru)), N''), N'MANUEL');
    SET @SilenKullanici = NULLIF(LTRIM(RTRIM(@SilenKullanici)), N'');

    IF NOT EXISTS (SELECT 1 FROM dbo.SilinenKayitArsivi WHERE ArsivID = @ArsivID)
        THROW 50510, N'Güncellenecek arşiv kaydı bulunamadı.', 1;
    IF @TabloAdi IS NULL OR @KayitOzeti IS NULL
        THROW 50511, N'Tablo adı ve kayıt özeti boş olamaz.', 1;
    IF @KayitID IS NULL OR @KayitID <= 0
        THROW 50512, N'Kayıt ID pozitif bir tam sayı olmalıdır.', 1;
    IF @IslemTuru NOT IN (N'SILME', N'INSTEAD_OF_DELETE', N'MANUEL')
        THROW 50513, N'İşlem türü SILME, INSTEAD_OF_DELETE veya MANUEL olmalıdır.', 1;
    IF @KayitVerisi IS NULL OR ISJSON(@KayitVerisi) = 0
        THROW 50514, N'Kayıt verisi geçerli bir JSON metni olmalıdır.', 1;

    SELECT @SilinmeTarihi = ISNULL(@SilinmeTarihi, SilinmeTarihi),
           @SilenKullanici = ISNULL(@SilenKullanici, SilenKullanici)
    FROM dbo.SilinenKayitArsivi WHERE ArsivID = @ArsivID;

    UPDATE dbo.SilinenKayitArsivi
       SET TabloAdi = @TabloAdi,
           KayitID = @KayitID,
           IslemTuru = @IslemTuru,
           KayitOzeti = @KayitOzeti,
           KayitVerisi = @KayitVerisi,
           SilinmeTarihi = @SilinmeTarihi,
           SilenKullanici = @SilenKullanici
     WHERE ArsivID = @ArsivID;

    SELECT 1 AS EtkilenenSatir;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_SilinenKayitArsivi_Sil
    @ArsivID INT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF NOT EXISTS (SELECT 1 FROM dbo.SilinenKayitArsivi WHERE ArsivID = @ArsivID)
        THROW 50520, N'Silinecek arşiv kaydı bulunamadı.', 1;

    DELETE FROM dbo.SilinenKayitArsivi WHERE ArsivID = @ArsivID;
    SELECT 1 AS EtkilenenSatir;
END
GO
