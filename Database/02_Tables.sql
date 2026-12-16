/* ============================================================
   Spor Salonu Otomasyonu - 02 Tablolar, Iliskiler ve Kisitlar
   Normalizasyon: 3N (3NF)
   - Her tablo yalnizca kendi varligina ait atomik sutunlari tutar.
   - Paket / egitmen / uye bilgileri iliskili tablolardan ID ile cagrilir.
   - Satislar tablosunda BirimFiyat, satis anindaki fiyat dondugu icin
     (tarihsel islem gercegi) saklanir; paket adi/suresi tekrar edilmez.
   - SilinenKayitArsivi bagimsiz bir arsiv varligidir.
   ============================================================ */
USE [SporSalonuOtomasyonDB];
GO
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

/* ---------- 1) UyelikPaketleri ---------- */
IF OBJECT_ID(N'dbo.UyelikPaketleri', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.UyelikPaketleri
    (
        PaketID         INT IDENTITY(1,1) NOT NULL,
        PaketAdi        NVARCHAR(80)      NOT NULL,
        Aciklama        NVARCHAR(300)     NULL,
        SureAy          SMALLINT          NOT NULL,
        Fiyat           DECIMAL(10,2)     NOT NULL,
        Aktif           BIT               NOT NULL CONSTRAINT DF_UyelikPaketleri_Aktif DEFAULT (1),
        OlusturmaTarihi DATETIME2(0)      NOT NULL CONSTRAINT DF_UyelikPaketleri_OlusturmaTarihi DEFAULT (SYSDATETIME()),

        CONSTRAINT PK_UyelikPaketleri PRIMARY KEY CLUSTERED (PaketID),
        CONSTRAINT UQ_UyelikPaketleri_PaketAdi UNIQUE (PaketAdi),
        CONSTRAINT CK_UyelikPaketleri_PaketAdi CHECK (LEN(LTRIM(RTRIM(PaketAdi))) > 0),
        CONSTRAINT CK_UyelikPaketleri_SureAy CHECK (SureAy BETWEEN 1 AND 60),
        CONSTRAINT CK_UyelikPaketleri_Fiyat CHECK (Fiyat >= 0)
    );
    PRINT N'UyelikPaketleri tablosu olusturuldu.';
END
GO

/* ---------- 2) Egitmenler ---------- */
IF OBJECT_ID(N'dbo.Egitmenler', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Egitmenler
    (
        EgitmenID        INT IDENTITY(1,1) NOT NULL,
        TcKimlikNo       CHAR(11)          NOT NULL,
        Ad               NVARCHAR(50)      NOT NULL,
        Soyad            NVARCHAR(50)      NOT NULL,
        UzmanlikAlani    NVARCHAR(80)      NOT NULL,
        Telefon          NVARCHAR(20)      NOT NULL,
        Eposta           NVARCHAR(120)     NULL,
        IseBaslamaTarihi DATE              NOT NULL CONSTRAINT DF_Egitmenler_IseBaslamaTarihi DEFAULT (CAST(GETDATE() AS DATE)),
        Aktif            BIT               NOT NULL CONSTRAINT DF_Egitmenler_Aktif DEFAULT (1),
        OlusturmaTarihi  DATETIME2(0)      NOT NULL CONSTRAINT DF_Egitmenler_OlusturmaTarihi DEFAULT (SYSDATETIME()),

        CONSTRAINT PK_Egitmenler PRIMARY KEY CLUSTERED (EgitmenID),
        CONSTRAINT UQ_Egitmenler_TcKimlikNo UNIQUE (TcKimlikNo),
        CONSTRAINT CK_Egitmenler_TcKimlikNo CHECK (TcKimlikNo LIKE N'[0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9]'),
        CONSTRAINT CK_Egitmenler_Ad CHECK (LEN(LTRIM(RTRIM(Ad))) > 0),
        CONSTRAINT CK_Egitmenler_Soyad CHECK (LEN(LTRIM(RTRIM(Soyad))) > 0),
        CONSTRAINT CK_Egitmenler_Uzmanlik CHECK (LEN(LTRIM(RTRIM(UzmanlikAlani))) > 0),
        CONSTRAINT CK_Egitmenler_Eposta CHECK (Eposta IS NULL OR Eposta LIKE N'%_@_%._%')
    );
    PRINT N'Egitmenler tablosu olusturuldu.';
END
GO

/* ---------- 3) Uyeler ---------- */
IF OBJECT_ID(N'dbo.Uyeler', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Uyeler
    (
        UyeID                  INT IDENTITY(1,1) NOT NULL,
        TcKimlikNo             CHAR(11)          NOT NULL,
        Ad                     NVARCHAR(50)      NOT NULL,
        Soyad                  NVARCHAR(50)      NOT NULL,
        DogumTarihi            DATE              NULL,
        Cinsiyet               NVARCHAR(12)      NOT NULL CONSTRAINT DF_Uyeler_Cinsiyet DEFAULT (N'Belirtilmedi'),
        Telefon                NVARCHAR(20)      NOT NULL,
        Eposta                 NVARCHAR(120)     NULL,
        Adres                  NVARCHAR(300)     NULL,
        UyelikPaketID          INT               NOT NULL,
        EgitmenID              INT               NULL,
        UyelikBaslangicTarihi  DATE              NOT NULL CONSTRAINT DF_Uyeler_UyelikBaslangicTarihi DEFAULT (CAST(GETDATE() AS DATE)),
        UyelikBitisTarihi      DATE              NOT NULL,
        Aktif                  BIT               NOT NULL CONSTRAINT DF_Uyeler_Aktif DEFAULT (1),
        OlusturmaTarihi        DATETIME2(0)      NOT NULL CONSTRAINT DF_Uyeler_OlusturmaTarihi DEFAULT (SYSDATETIME()),

        CONSTRAINT PK_Uyeler PRIMARY KEY CLUSTERED (UyeID),
        CONSTRAINT UQ_Uyeler_TcKimlikNo UNIQUE (TcKimlikNo),
        CONSTRAINT CK_Uyeler_TcKimlikNo CHECK (TcKimlikNo LIKE N'[0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9]'),
        CONSTRAINT CK_Uyeler_Ad CHECK (LEN(LTRIM(RTRIM(Ad))) > 0),
        CONSTRAINT CK_Uyeler_Soyad CHECK (LEN(LTRIM(RTRIM(Soyad))) > 0),
        CONSTRAINT CK_Uyeler_Cinsiyet CHECK (Cinsiyet IN (N'Kadın', N'Erkek', N'Belirtilmedi')),
        CONSTRAINT CK_Uyeler_Eposta CHECK (Eposta IS NULL OR Eposta LIKE N'%_@_%._%'),
        CONSTRAINT CK_Uyeler_TarihAraligi CHECK (UyelikBitisTarihi >= UyelikBaslangicTarihi),
        CONSTRAINT FK_Uyeler_UyelikPaketleri FOREIGN KEY (UyelikPaketID)
            REFERENCES dbo.UyelikPaketleri (PaketID),
        CONSTRAINT FK_Uyeler_Egitmenler FOREIGN KEY (EgitmenID)
            REFERENCES dbo.Egitmenler (EgitmenID)
    );
    PRINT N'Uyeler tablosu olusturuldu.';
END
GO

/* ---------- 4) Satislar ---------- */
IF OBJECT_ID(N'dbo.Satislar', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Satislar
    (
        SatisID         INT IDENTITY(1,1) NOT NULL,
        SatisTarihi     DATETIME2(0)      NOT NULL CONSTRAINT DF_Satislar_SatisTarihi DEFAULT (SYSDATETIME()),
        UyeID           INT               NOT NULL,
        PaketID         INT               NOT NULL,
        EgitmenID       INT               NULL,
        Adet            SMALLINT          NOT NULL CONSTRAINT DF_Satislar_Adet DEFAULT (1),
        BirimFiyat      DECIMAL(10,2)     NOT NULL,
        IndirimTutar    DECIMAL(10,2)     NOT NULL CONSTRAINT DF_Satislar_IndirimTutar DEFAULT (0),
        ToplamTutar     AS (CAST(((Adet * BirimFiyat) - IndirimTutar) AS DECIMAL(12,2))) PERSISTED,
        OdemeYontemi    NVARCHAR(20)      NOT NULL CONSTRAINT DF_Satislar_OdemeYontemi DEFAULT (N'Nakit'),
        Aciklama        NVARCHAR(300)     NULL,
        OlusturmaTarihi DATETIME2(0)      NOT NULL CONSTRAINT DF_Satislar_OlusturmaTarihi DEFAULT (SYSDATETIME()),

        CONSTRAINT PK_Satislar PRIMARY KEY CLUSTERED (SatisID),
        CONSTRAINT CK_Satislar_Adet CHECK (Adet BETWEEN 1 AND 24),
        CONSTRAINT CK_Satislar_BirimFiyat CHECK (BirimFiyat >= 0),
        CONSTRAINT CK_Satislar_Indirim CHECK (IndirimTutar >= 0),
        CONSTRAINT CK_Satislar_IndirimLimiti CHECK (IndirimTutar <= (Adet * BirimFiyat)),
        CONSTRAINT CK_Satislar_OdemeYontemi CHECK (OdemeYontemi IN (N'Nakit', N'Kredi Kartı', N'Havale/EFT', N'Diğer')),
        CONSTRAINT FK_Satislar_Uyeler FOREIGN KEY (UyeID)
            REFERENCES dbo.Uyeler (UyeID),
        CONSTRAINT FK_Satislar_UyelikPaketleri FOREIGN KEY (PaketID)
            REFERENCES dbo.UyelikPaketleri (PaketID),
        CONSTRAINT FK_Satislar_Egitmenler FOREIGN KEY (EgitmenID)
            REFERENCES dbo.Egitmenler (EgitmenID)
    );
    PRINT N'Satislar tablosu olusturuldu.';
END
GO

/* ---------- 5) GirisLogları ---------- */
IF OBJECT_ID(N'dbo.GirisLogları', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.GirisLogları
    (
        GirisID         INT IDENTITY(1,1) NOT NULL,
        UyeID           INT               NOT NULL,
        GirisZamani     DATETIME2(0)      NOT NULL CONSTRAINT DF_GirisLogları_GirisZamani DEFAULT (SYSDATETIME()),
        CikisZamani     DATETIME2(0)      NULL,
        GirisYontemi    NVARCHAR(20)      NOT NULL CONSTRAINT DF_GirisLogları_GirisYontemi DEFAULT (N'Manuel'),
        Notlar          NVARCHAR(250)     NULL,
        OlusturmaTarihi DATETIME2(0)      NOT NULL CONSTRAINT DF_GirisLogları_OlusturmaTarihi DEFAULT (SYSDATETIME()),

        CONSTRAINT PK_GirisLogları PRIMARY KEY CLUSTERED (GirisID),
        CONSTRAINT CK_GirisLogları_Tarih CHECK (CikisZamani IS NULL OR CikisZamani >= GirisZamani),
        CONSTRAINT CK_GirisLogları_Yontem CHECK (GirisYontemi IN (N'QR Kod', N'Kart', N'Manuel')),
        CONSTRAINT FK_GirisLogları_Uyeler FOREIGN KEY (UyeID)
            REFERENCES dbo.Uyeler (UyeID)
    );
    PRINT N'GirisLogları tablosu olusturuldu.';
END
GO

/* ---------- 6) SilinenKayitArsivi ---------- */
IF OBJECT_ID(N'dbo.SilinenKayitArsivi', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.SilinenKayitArsivi
    (
        ArsivID        INT IDENTITY(1,1) NOT NULL,
        TabloAdi       NVARCHAR(128)     NOT NULL,
        KayitID        INT               NOT NULL,
        IslemTuru      NVARCHAR(30)      NOT NULL CONSTRAINT DF_SilinenKayitArsivi_IslemTuru DEFAULT (N'SILME'),
        KayitOzeti     NVARCHAR(400)     NOT NULL,
        KayitVerisi    NVARCHAR(MAX)     NOT NULL,
        SilinmeTarihi  DATETIME2(0)      NOT NULL CONSTRAINT DF_SilinenKayitArsivi_SilinmeTarihi DEFAULT (SYSDATETIME()),
        SilenKullanici NVARCHAR(128)     NOT NULL CONSTRAINT DF_SilinenKayitArsivi_SilenKullanici DEFAULT (SUSER_SNAME()),

        CONSTRAINT PK_SilinenKayitArsivi PRIMARY KEY CLUSTERED (ArsivID),
        CONSTRAINT CK_SilinenKayitArsivi_TabloAdi CHECK (LEN(LTRIM(RTRIM(TabloAdi))) > 0),
        CONSTRAINT CK_SilinenKayitArsivi_IslemTuru CHECK (IslemTuru IN (N'SILME', N'INSTEAD_OF_DELETE', N'MANUEL')),
        CONSTRAINT CK_SilinenKayitArsivi_Json CHECK (ISJSON(KayitVerisi) = 1)
    );
    PRINT N'SilinenKayitArsivi tablosu olusturuldu.';
END
GO
