/* ============================================================
   Spor Salonu Otomasyonu - 03 Index'ler
   Secilen 3 tablo (Uyeler, Satislar, GirisLogları) icin
   Primary Key disinda arama amacli NONCLUSTERED index'ler.
   ============================================================ */
USE [SporSalonuOtomasyonDB];
GO
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

/* 1) Uyeler: Soyad + Ad ile arama (INCLUDE ile ek alanlar kapsanir) */
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Uyeler_AdSoyad' AND object_id = OBJECT_ID(N'dbo.Uyeler'))
BEGIN
    CREATE NONCLUSTERED INDEX IX_Uyeler_AdSoyad
        ON dbo.Uyeler (Soyad, Ad)
        INCLUDE (TcKimlikNo, Telefon, Eposta, UyelikPaketID, EgitmenID, Aktif);
    PRINT N'IX_Uyeler_AdSoyad olusturuldu.';
END
GO

/* 2) Satislar: Satis tarihine gore guncel satis aramasi */
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Satislar_SatisTarihi' AND object_id = OBJECT_ID(N'dbo.Satislar'))
BEGIN
    CREATE NONCLUSTERED INDEX IX_Satislar_SatisTarihi
        ON dbo.Satislar (SatisTarihi DESC)
        INCLUDE (UyeID, PaketID, EgitmenID, Adet, ToplamTutar, OdemeYontemi);
    PRINT N'IX_Satislar_SatisTarihi olusturuldu.';
END
GO

/* 3) GirisLogları: Uye + giris zamani ile giris gecmisi aramasi */
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_GirisLoglari_Uye_GirisZamani' AND object_id = OBJECT_ID(N'dbo.GirisLogları'))
BEGIN
    CREATE NONCLUSTERED INDEX IX_GirisLoglari_Uye_GirisZamani
        ON dbo.GirisLogları (UyeID, GirisZamani DESC)
        INCLUDE (CikisZamani, GirisYontemi);
    PRINT N'IX_GirisLoglari_Uye_GirisZamani olusturuldu.';
END
GO

/* Destekleyici tekil (unique) filtered index'ler: opsiyonel e-posta tekrarini engeller */
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UX_Egitmenler_Eposta' AND object_id = OBJECT_ID(N'dbo.Egitmenler'))
BEGIN
    CREATE UNIQUE NONCLUSTERED INDEX UX_Egitmenler_Eposta
        ON dbo.Egitmenler (Eposta)
        WHERE Eposta IS NOT NULL;
    PRINT N'UX_Egitmenler_Eposta olusturuldu.';
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UX_Uyeler_Eposta' AND object_id = OBJECT_ID(N'dbo.Uyeler'))
BEGIN
    CREATE UNIQUE NONCLUSTERED INDEX UX_Uyeler_Eposta
        ON dbo.Uyeler (Eposta)
        WHERE Eposta IS NOT NULL;
    PRINT N'UX_Uyeler_Eposta olusturuldu.';
END
GO
