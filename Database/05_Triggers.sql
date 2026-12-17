/* ============================================================
   Spor Salonu Otomasyonu - 05 Trigger'lar
   Secilen 3 tablo: Uyeler, Satislar, GirisLogları
   Her biri icin AFTER INSERT / AFTER UPDATE / AFTER DELETE (9 trigger)
   Ek olarak Egitmenler icin INSTEAD OF DELETE (1 trigger)
   Silme trigger'lari kaydi SilinenKayitArsivi tablosuna JSON olarak arsivler.
   ============================================================ */
USE [SporSalonuOtomasyonDB];
GO
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

/* ============================================================
   A) UYELER TRIGGER'LARI
   ============================================================ */

/* 1) Ekleme: pasif paket veya pasif egitmen ile yeni uye engellenir. */
CREATE OR ALTER TRIGGER dbo.TR_Uyeler_Ekle
ON dbo.Uyeler
AFTER INSERT
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (
        SELECT 1
        FROM inserted AS i
        INNER JOIN dbo.UyelikPaketleri AS p ON p.PaketID = i.UyelikPaketID
        LEFT JOIN dbo.Egitmenler AS e ON e.EgitmenID = i.EgitmenID
        WHERE p.Aktif = 0
           OR (i.EgitmenID IS NOT NULL AND e.Aktif = 0)
    )
    BEGIN
        THROW 51001, N'Pasif bir üyelik paketi veya pasif bir eğitmen ile yeni üye kaydı yapılamaz.', 1;
    END
END
GO

/* 2) Guncelleme:
      - Pasif pakete / pasif egitmene gecis engellenir.
      - Uye pasife alinirsa acik giris kayitlari otomatik kapatilir. */
CREATE OR ALTER TRIGGER dbo.TR_Uyeler_Guncelle
ON dbo.Uyeler
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (
        SELECT 1
        FROM inserted AS i
        INNER JOIN deleted AS d ON d.UyeID = i.UyeID
        INNER JOIN dbo.UyelikPaketleri AS p ON p.PaketID = i.UyelikPaketID
        LEFT JOIN dbo.Egitmenler AS e ON e.EgitmenID = i.EgitmenID
        WHERE (i.UyelikPaketID <> d.UyelikPaketID AND p.Aktif = 0)
           OR (i.EgitmenID IS NOT NULL
               AND (d.EgitmenID IS NULL OR i.EgitmenID <> d.EgitmenID)
               AND e.Aktif = 0)
    )
    BEGIN
        THROW 51002, N'Pasif bir üyelik paketine veya pasif bir eğitmene geçiş yapılamaz.', 1;
    END

    /* Uye pasife alindiysa (1 -> 0) acik girislerin cikisini simdi olarak kapat. */
    UPDATE g
       SET CikisZamani = CASE
                             WHEN SYSDATETIME() >= g.GirisZamani THEN SYSDATETIME()
                             ELSE g.GirisZamani
                         END
    FROM dbo.GirisLogları AS g
    INNER JOIN inserted AS i ON i.UyeID = g.UyeID
    INNER JOIN deleted AS d ON d.UyeID = i.UyeID
    WHERE d.Aktif = 1
      AND i.Aktif = 0
      AND g.CikisZamani IS NULL;
END
GO

/* 3) Silme: silinen uye tam veriyle birlikte arsivlenir. */
CREATE OR ALTER TRIGGER dbo.TR_Uyeler_Sil
ON dbo.Uyeler
AFTER DELETE
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.SilinenKayitArsivi
        (TabloAdi, KayitID, IslemTuru, KayitOzeti, KayitVerisi)
    SELECT
        N'Uyeler',
        d.UyeID,
        N'SILME',
        CONCAT(N'Üye: ', d.Ad, N' ', d.Soyad, N' | TC: ', d.TcKimlikNo),
        (SELECT d.* FOR JSON PATH, WITHOUT_ARRAY_WRAPPER, INCLUDE_NULL_VALUES)
    FROM deleted AS d;
END
GO

/* ============================================================
   B) SATISLAR TRIGGER'LARI
   ============================================================ */

/* 4) Ekleme: yalnizca aktif uye, aktif paket ve (atanmissa) aktif egitmen ile satis. */
CREATE OR ALTER TRIGGER dbo.TR_Satislar_Ekle
ON dbo.Satislar
AFTER INSERT
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (
        SELECT 1
        FROM inserted AS i
        INNER JOIN dbo.Uyeler AS u ON u.UyeID = i.UyeID
        INNER JOIN dbo.UyelikPaketleri AS p ON p.PaketID = i.PaketID
        LEFT JOIN dbo.Egitmenler AS e ON e.EgitmenID = i.EgitmenID
        WHERE u.Aktif = 0
           OR p.Aktif = 0
           OR (i.EgitmenID IS NOT NULL AND e.Aktif = 0)
    )
    BEGIN
        THROW 51101, N'Satış yalnızca aktif bir üye, aktif bir üyelik paketi ve aktif bir eğitmen ile yapılabilir.', 1;
    END
END
GO

/* 5) Guncelleme: pasif uyeye / pasif pakete / pasif egitmene gecis engellenir. */
CREATE OR ALTER TRIGGER dbo.TR_Satislar_Guncelle
ON dbo.Satislar
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (
        SELECT 1
        FROM inserted AS i
        INNER JOIN deleted AS d ON d.SatisID = i.SatisID
        INNER JOIN dbo.Uyeler AS u ON u.UyeID = i.UyeID
        INNER JOIN dbo.UyelikPaketleri AS p ON p.PaketID = i.PaketID
        LEFT JOIN dbo.Egitmenler AS e ON e.EgitmenID = i.EgitmenID
        WHERE (i.UyeID <> d.UyeID AND u.Aktif = 0)
           OR (i.PaketID <> d.PaketID AND p.Aktif = 0)
           OR (i.EgitmenID IS NOT NULL
               AND (d.EgitmenID IS NULL OR i.EgitmenID <> d.EgitmenID)
               AND e.Aktif = 0)
    )
    BEGIN
        THROW 51102, N'Pasif bir üyeye, pasif bir üyelik paketine veya pasif bir eğitmene geçiş yapılamaz.', 1;
    END
END
GO

/* 6) Silme: silinen satis tam veriyle birlikte arsivlenir. */
CREATE OR ALTER TRIGGER dbo.TR_Satislar_Sil
ON dbo.Satislar
AFTER DELETE
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.SilinenKayitArsivi
        (TabloAdi, KayitID, IslemTuru, KayitOzeti, KayitVerisi)
    SELECT
        N'Satislar',
        d.SatisID,
        N'SILME',
        CONCAT(N'Satış #', d.SatisID, N' | Tutar: ', CAST(d.ToplamTutar AS NVARCHAR(30)), N' TL | Ödeme: ', d.OdemeYontemi),
        (SELECT d.* FOR JSON PATH, WITHOUT_ARRAY_WRAPPER, INCLUDE_NULL_VALUES)
    FROM deleted AS d;
END
GO

/* ============================================================
   C) GIRIS LOGLARI TRIGGER'LARI
   ============================================================ */

/* 7) Ekleme:
      - Uye aktif olmali, giris tarihi uyelik araliginda olmali.
      - Ayni uyenin acik (cikisi yapilmamis) ikinci girisi engellenir. */
CREATE OR ALTER TRIGGER dbo.TR_GirisLogları_Ekle
ON dbo.GirisLogları
AFTER INSERT
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (
        SELECT 1
        FROM inserted AS i
        INNER JOIN dbo.Uyeler AS u ON u.UyeID = i.UyeID
        WHERE u.Aktif = 0
           OR CAST(i.GirisZamani AS DATE) < u.UyelikBaslangicTarihi
           OR CAST(i.GirisZamani AS DATE) > u.UyelikBitisTarihi
    )
    BEGIN
        THROW 51201, N'Giriş kaydı yalnızca aktif bir üye için ve üyelik tarih aralığında oluşturulabilir.', 1;
    END

    IF EXISTS (
        SELECT 1
        FROM inserted AS i
        INNER JOIN dbo.GirisLogları AS g
            ON g.UyeID = i.UyeID
           AND g.GirisID <> i.GirisID
           AND g.CikisZamani IS NULL
    )
    BEGIN
        THROW 51202, N'Bu üyenin çıkışı yapılmamış açık bir giriş kaydı zaten var. Önce mevcut girişin çıkışını kaydedin.', 1;
    END
END
GO

/* 8) Guncelleme:
      - Ayni uyenin acik ikinci girisi engellenir.
      - Uye veya giris zamani degistiyse yeni tarih uyelik araliginda olmali. */
CREATE OR ALTER TRIGGER dbo.TR_GirisLogları_Guncelle
ON dbo.GirisLogları
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (
        SELECT 1
        FROM inserted AS i
        INNER JOIN dbo.GirisLogları AS g
            ON g.UyeID = i.UyeID
           AND g.GirisID <> i.GirisID
           AND g.CikisZamani IS NULL
        WHERE i.CikisZamani IS NULL
    )
    BEGIN
        THROW 51212, N'Bu üyenin çıkışı yapılmamış açık bir giriş kaydı zaten var.', 1;
    END

    IF EXISTS (
        SELECT 1
        FROM inserted AS i
        INNER JOIN deleted AS d ON d.GirisID = i.GirisID
        INNER JOIN dbo.Uyeler AS u ON u.UyeID = i.UyeID
        WHERE (i.UyeID <> d.UyeID OR i.GirisZamani <> d.GirisZamani)
          AND (CAST(i.GirisZamani AS DATE) < u.UyelikBaslangicTarihi
               OR CAST(i.GirisZamani AS DATE) > u.UyelikBitisTarihi)
    )
    BEGIN
        THROW 51211, N'Giriş zamanı üyenin üyelik tarih aralığında olmalıdır.', 1;
    END
END
GO

/* 9) Silme: silinen giris kaydi tam veriyle birlikte arsivlenir. */
CREATE OR ALTER TRIGGER dbo.TR_GirisLogları_Sil
ON dbo.GirisLogları
AFTER DELETE
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.SilinenKayitArsivi
        (TabloAdi, KayitID, IslemTuru, KayitOzeti, KayitVerisi)
    SELECT
        N'GirisLogları',
        d.GirisID,
        N'SILME',
        CONCAT(N'Giriş #', d.GirisID, N' | Üye ID: ', d.UyeID, N' | Zaman: ', CONVERT(NVARCHAR(19), d.GirisZamani, 120)),
        (SELECT d.* FOR JSON PATH, WITHOUT_ARRAY_WRAPPER, INCLUDE_NULL_VALUES)
    FROM deleted AS d;
END
GO

/* ============================================================
   D) EGITMENLER - INSTEAD OF DELETE TRIGGER
   Fiziksel silme yerine:
      1) Egitmen kaydi SilinenKayitArsivi'ne INSTEAD_OF_DELETE olarak yazilir.
      2) Egitmen Aktif = 0 (pasif) yapilir; boylece gecmis satis/uye iliskileri korunur.
   ============================================================ */
CREATE OR ALTER TRIGGER dbo.TR_Egitmenler_InsteadOfSilme
ON dbo.Egitmenler
INSTEAD OF DELETE
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.SilinenKayitArsivi
        (TabloAdi, KayitID, IslemTuru, KayitOzeti, KayitVerisi)
    SELECT
        N'Egitmenler',
        d.EgitmenID,
        N'INSTEAD_OF_DELETE',
        CONCAT(N'Eğitmen pasife alındı: ', d.Ad, N' ', d.Soyad, N' | TC: ', d.TcKimlikNo),
        (SELECT d.* FOR JSON PATH, WITHOUT_ARRAY_WRAPPER, INCLUDE_NULL_VALUES)
    FROM deleted AS d
    WHERE NOT EXISTS (
        SELECT 1
        FROM dbo.SilinenKayitArsivi AS a
        WHERE a.TabloAdi = N'Egitmenler'
          AND a.KayitID = d.EgitmenID
          AND a.IslemTuru = N'INSTEAD_OF_DELETE'
    );

    UPDATE e
       SET Aktif = 0
    FROM dbo.Egitmenler AS e
    INNER JOIN deleted AS d ON d.EgitmenID = e.EgitmenID;
END
GO
