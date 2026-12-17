/* ============================================================
   Spor Salonu Otomasyonu - 06 Ornek (Demo) Veriler
   Tablolar bos ise sunum icin gercekci baslangic verileri eklenir.
   Tarihler bugune gore dinamik hesaplanir; boylece giris loglari
   her zaman gecerli uyelik araligina denk gelir.
   ============================================================ */
USE [SporSalonuOtomasyonDB];
GO
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

/* ---------- Uyelik Paketleri ---------- */
IF NOT EXISTS (SELECT 1 FROM dbo.UyelikPaketleri)
BEGIN
    INSERT INTO dbo.UyelikPaketleri (PaketAdi, Aciklama, SureAy, Fiyat, Aktif) VALUES
        (N'Aylık Fitness',        N'Salon, kardiyo ve ağırlık alanlarının 1 aylık kullanımı.', 1, 1200.00, 1),
        (N'3 Aylık Fitness',      N'3 ay boyunca sınırsız salon kullanımı ve başlangıç programı.', 3, 3000.00, 1),
        (N'Yıllık Premium',       N'12 ay salon + grup dersleri + kişiye özel antrenman programı.', 12, 9600.00, 1),
        (N'Öğrenci Aylık',        N'Öğrenci belgesi ile aylık indirimli fitness üyeliği.', 1, 800.00, 1),
        (N'Pilates 3 Ay',         N'Haftada 2 gün reformer ve mat pilates grup dersi.', 3, 3600.00, 1),
        (N'Eski Kampanya (Pasif)', N'Satışa kapatılmış eski kampanya paketi.', 1, 600.00, 0);
    PRINT N'6 üyelik paketi eklendi.';
END
GO

/* ---------- Egitmenler ---------- */
IF NOT EXISTS (SELECT 1 FROM dbo.Egitmenler)
BEGIN
    INSERT INTO dbo.Egitmenler (TcKimlikNo, Ad, Soyad, UzmanlikAlani, Telefon, Eposta, IseBaslamaTarihi, Aktif) VALUES
        ('20000000001', N'Deniz', N'Yıldız',  N'Fitness ve Kardiyo',    N'0555 200 00 01', N'deniz.yildiz@fitlife.com', DATEFROMPARTS(2021, 2, 1), 1),
        ('20000000002', N'Selin', N'Arslan',  N'Pilates ve Esneme',     N'0555 200 00 02', N'selin.arslan@fitlife.com', DATEFROMPARTS(2022, 9, 12), 1),
        ('20000000003', N'Mert',  N'Aydın',   N'Kuvvet ve Kondisyon',   N'0555 200 00 03', N'mert.aydin@fitlife.com',   DATEFROMPARTS(2023, 1, 16), 1),
        ('20000000004', N'Emre',  N'Kaya',    N'Yoga ve Meditasyon',    N'0555 200 00 04', N'emre.kaya@fitlife.com',    DATEFROMPARTS(2020, 6, 1), 0);
    PRINT N'4 eğitmen eklendi.';
END
GO

/* ---------- Uyeler ---------- */
IF NOT EXISTS (SELECT 1 FROM dbo.Uyeler)
BEGIN
    DECLARE @Aylik   INT = (SELECT PaketID FROM dbo.UyelikPaketleri WHERE PaketAdi = N'Aylık Fitness');
    DECLARE @UcAylik INT = (SELECT PaketID FROM dbo.UyelikPaketleri WHERE PaketAdi = N'3 Aylık Fitness');
    DECLARE @Yillik  INT = (SELECT PaketID FROM dbo.UyelikPaketleri WHERE PaketAdi = N'Yıllık Premium');
    DECLARE @Ogrenci INT = (SELECT PaketID FROM dbo.UyelikPaketleri WHERE PaketAdi = N'Öğrenci Aylık');
    DECLARE @Pilates INT = (SELECT PaketID FROM dbo.UyelikPaketleri WHERE PaketAdi = N'Pilates 3 Ay');

    DECLARE @Deniz INT = (SELECT EgitmenID FROM dbo.Egitmenler WHERE TcKimlikNo = '20000000001');
    DECLARE @Selin INT = (SELECT EgitmenID FROM dbo.Egitmenler WHERE TcKimlikNo = '20000000002');
    DECLARE @Mert  INT = (SELECT EgitmenID FROM dbo.Egitmenler WHERE TcKimlikNo = '20000000003');

    DECLARE @Bugun DATE = CAST(GETDATE() AS DATE);

    INSERT INTO dbo.Uyeler
        (TcKimlikNo, Ad, Soyad, DogumTarihi, Cinsiyet, Telefon, Eposta, Adres,
         UyelikPaketID, EgitmenID, UyelikBaslangicTarihi, UyelikBitisTarihi, Aktif)
    VALUES
        ('10000000001', N'Ahmet', N'Yılmaz', DATEFROMPARTS(1990, 5, 12), N'Erkek', N'0555 100 00 01', N'ahmet.yilmaz@example.com', N'Kadıköy / İstanbul',
         @Aylik, @Deniz, DATEADD(DAY, -20, @Bugun), DATEADD(MONTH, 1, DATEADD(DAY, -20, @Bugun)), 1),
        ('10000000002', N'Elif', N'Demir', DATEFROMPARTS(1995, 8, 3), N'Kadın', N'0555 100 00 02', N'elif.demir@example.com', N'Ataşehir / İstanbul',
         @UcAylik, @Deniz, DATEADD(DAY, -40, @Bugun), DATEADD(MONTH, 3, DATEADD(DAY, -40, @Bugun)), 1),
        ('10000000003', N'Mehmet', N'Kaya', DATEFROMPARTS(1988, 11, 21), N'Erkek', N'0555 100 00 03', N'mehmet.kaya@example.com', N'Beşiktaş / İstanbul',
         @Yillik, @Selin, DATEADD(DAY, -90, @Bugun), DATEADD(MONTH, 12, DATEADD(DAY, -90, @Bugun)), 1),
        ('10000000004', N'Zeynep', N'Çelik', DATEFROMPARTS(1998, 2, 14), N'Kadın', N'0555 100 00 04', N'zeynep.celik@example.com', N'Üsküdar / İstanbul',
         @Pilates, @Selin, DATEADD(DAY, -10, @Bugun), DATEADD(MONTH, 3, DATEADD(DAY, -10, @Bugun)), 1),
        ('10000000005', N'Burak', N'Şahin', DATEFROMPARTS(2003, 7, 9), N'Erkek', N'0555 100 00 05', N'burak.sahin@example.com', N'Maltepe / İstanbul',
         @Ogrenci, @Mert, DATEADD(DAY, -5, @Bugun), DATEADD(MONTH, 1, DATEADD(DAY, -5, @Bugun)), 1),
        ('10000000006', N'Merve', N'Aksoy', DATEFROMPARTS(1992, 4, 27), N'Kadın', N'0555 100 00 06', N'merve.aksoy@example.com', N'Bakırköy / İstanbul',
         @UcAylik, @Deniz, DATEADD(DAY, -75, @Bugun), DATEADD(MONTH, 3, DATEADD(DAY, -75, @Bugun)), 1),
        ('10000000007', N'Can', N'Öztürk', DATEFROMPARTS(1985, 9, 30), N'Erkek', N'0555 100 00 07', N'can.ozturk@example.com', N'Şişli / İstanbul',
         @Aylik, @Deniz, DATEADD(DAY, -90, @Bugun), DATEADD(DAY, -60, @Bugun), 0),
        ('10000000008', N'Selin', N'Koç', DATEFROMPARTS(1997, 12, 5), N'Kadın', N'0555 100 00 08', N'selin.koc@example.com', N'Bostancı / İstanbul',
         @Pilates, @Selin, DATEADD(DAY, -15, @Bugun), DATEADD(MONTH, 3, DATEADD(DAY, -15, @Bugun)), 1);

    PRINT N'8 üye eklendi.';
END
GO

/* ---------- Satislar ---------- */
IF NOT EXISTS (SELECT 1 FROM dbo.Satislar)
BEGIN
    INSERT INTO dbo.Satislar
        (SatisTarihi, UyeID, PaketID, EgitmenID, Adet, BirimFiyat, IndirimTutar, OdemeYontemi, Aciklama)
    SELECT DATEADD(DAY, -19, SYSDATETIME()), u.UyeID, p.PaketID, e.EgitmenID, 1, p.Fiyat, 0.00, N'Kredi Kartı', N'İlk üyelik satışı'
    FROM dbo.Uyeler u, dbo.UyelikPaketleri p, dbo.Egitmenler e
    WHERE u.TcKimlikNo = '10000000001' AND p.PaketAdi = N'Aylık Fitness' AND e.TcKimlikNo = '20000000001';

    INSERT INTO dbo.Satislar
        (SatisTarihi, UyeID, PaketID, EgitmenID, Adet, BirimFiyat, IndirimTutar, OdemeYontemi, Aciklama)
    SELECT DATEADD(DAY, -39, SYSDATETIME()), u.UyeID, p.PaketID, e.EgitmenID, 1, p.Fiyat, 200.00, N'Havale/EFT', N'3 aylık paket kampanyası'
    FROM dbo.Uyeler u, dbo.UyelikPaketleri p, dbo.Egitmenler e
    WHERE u.TcKimlikNo = '10000000002' AND p.PaketAdi = N'3 Aylık Fitness' AND e.TcKimlikNo = '20000000001';

    INSERT INTO dbo.Satislar
        (SatisTarihi, UyeID, PaketID, EgitmenID, Adet, BirimFiyat, IndirimTutar, OdemeYontemi, Aciklama)
    SELECT DATEADD(DAY, -89, SYSDATETIME()), u.UyeID, p.PaketID, e.EgitmenID, 1, p.Fiyat, 600.00, N'Kredi Kartı', N'Yıllık üyelik peşin ödeme indirimi'
    FROM dbo.Uyeler u, dbo.UyelikPaketleri p, dbo.Egitmenler e
    WHERE u.TcKimlikNo = '10000000003' AND p.PaketAdi = N'Yıllık Premium' AND e.TcKimlikNo = '20000000002';

    INSERT INTO dbo.Satislar
        (SatisTarihi, UyeID, PaketID, EgitmenID, Adet, BirimFiyat, IndirimTutar, OdemeYontemi, Aciklama)
    SELECT DATEADD(DAY, -9, SYSDATETIME()), u.UyeID, p.PaketID, e.EgitmenID, 1, p.Fiyat, 0.00, N'Nakit', N'Pilates grup dersi kaydı'
    FROM dbo.Uyeler u, dbo.UyelikPaketleri p, dbo.Egitmenler e
    WHERE u.TcKimlikNo = '10000000004' AND p.PaketAdi = N'Pilates 3 Ay' AND e.TcKimlikNo = '20000000002';

    INSERT INTO dbo.Satislar
        (SatisTarihi, UyeID, PaketID, EgitmenID, Adet, BirimFiyat, IndirimTutar, OdemeYontemi, Aciklama)
    SELECT DATEADD(DAY, -4, SYSDATETIME()), u.UyeID, p.PaketID, e.EgitmenID, 1, p.Fiyat, 0.00, N'Nakit', N'Öğrenci üyeliği'
    FROM dbo.Uyeler u, dbo.UyelikPaketleri p, dbo.Egitmenler e
    WHERE u.TcKimlikNo = '10000000005' AND p.PaketAdi = N'Öğrenci Aylık' AND e.TcKimlikNo = '20000000003';

    INSERT INTO dbo.Satislar
        (SatisTarihi, UyeID, PaketID, EgitmenID, Adet, BirimFiyat, IndirimTutar, OdemeYontemi, Aciklama)
    SELECT DATEADD(DAY, -74, SYSDATETIME()), u.UyeID, p.PaketID, e.EgitmenID, 1, p.Fiyat, 100.00, N'Kredi Kartı', N'3 aylık yenileme'
    FROM dbo.Uyeler u, dbo.UyelikPaketleri p, dbo.Egitmenler e
    WHERE u.TcKimlikNo = '10000000006' AND p.PaketAdi = N'3 Aylık Fitness' AND e.TcKimlikNo = '20000000001';

    INSERT INTO dbo.Satislar
        (SatisTarihi, UyeID, PaketID, EgitmenID, Adet, BirimFiyat, IndirimTutar, OdemeYontemi, Aciklama)
    SELECT DATEADD(DAY, -14, SYSDATETIME()), u.UyeID, p.PaketID, e.EgitmenID, 1, p.Fiyat, 0.00, N'Kredi Kartı', N'Pilates 3 aylık üyelik'
    FROM dbo.Uyeler u, dbo.UyelikPaketleri p, dbo.Egitmenler e
    WHERE u.TcKimlikNo = '10000000008' AND p.PaketAdi = N'Pilates 3 Ay' AND e.TcKimlikNo = '20000000002';

    PRINT N'7 satış eklendi.';
END
GO

/* ---------- GirisLogları ---------- */
IF NOT EXISTS (SELECT 1 FROM dbo.GirisLogları)
BEGIN
    DECLARE @Ahmet  INT = (SELECT UyeID FROM dbo.Uyeler WHERE TcKimlikNo = '10000000001');
    DECLARE @Elif   INT = (SELECT UyeID FROM dbo.Uyeler WHERE TcKimlikNo = '10000000002');
    DECLARE @Zeynep INT = (SELECT UyeID FROM dbo.Uyeler WHERE TcKimlikNo = '10000000004');
    DECLARE @Burak  INT = (SELECT UyeID FROM dbo.Uyeler WHERE TcKimlikNo = '10000000005');
    DECLARE @Merve  INT = (SELECT UyeID FROM dbo.Uyeler WHERE TcKimlikNo = '10000000006');
    DECLARE @SelinK INT = (SELECT UyeID FROM dbo.Uyeler WHERE TcKimlikNo = '10000000008');

    DECLARE @Simdi DATETIME2(0) = SYSDATETIME();

    INSERT INTO dbo.GirisLogları (UyeID, GirisZamani, CikisZamani, GirisYontemi, Notlar) VALUES
        (@Ahmet,  DATEADD(HOUR, -3, @Simdi), DATEADD(HOUR, -1, @Simdi), N'QR Kod', N'Sabah antrenmanı'),
        (@Elif,   DATEADD(HOUR, -2, @Simdi), NULL,                      N'Kart',   N'Grup dersi öncesi giriş'),
        (@Zeynep, DATEADD(HOUR, -8, @Simdi), DATEADD(MINUTE, -6 * 60 - 45, @Simdi), N'Manuel', N'Pilates dersi'),
        (@Burak,  DATEADD(HOUR, -5, @Simdi), DATEADD(HOUR, -3, @Simdi), N'QR Kod', N'Kuvvet çalışması'),
        (@Merve,  DATEADD(HOUR, -9, @Simdi), DATEADD(HOUR, -7, @Simdi), N'Kart',   N'Kardiyo'),
        (@SelinK, DATEADD(HOUR, -1, @Simdi), NULL,                      N'QR Kod', N'Akşam pilates dersi'),
        (@Ahmet,  DATEADD(DAY, -1, DATEADD(HOUR, -2, @Simdi)), DATEADD(DAY, -1, DATEADD(HOUR, -1, @Simdi)), N'Kart', N'Dünkü antrenman');

    PRINT N'7 giriş logu eklendi.';
END
GO

/* ---------- SilinenKayitArsivi (örnek arşiv kaydı) ---------- */
IF NOT EXISTS (SELECT 1 FROM dbo.SilinenKayitArsivi)
BEGIN
    INSERT INTO dbo.SilinenKayitArsivi
        (TabloAdi, KayitID, IslemTuru, KayitOzeti, KayitVerisi, SilinmeTarihi, SilenKullanici)
    VALUES
        (N'Uyeler', 999, N'SILME', N'Örnek arşiv kaydı: Silinen demo üye (TC: 99999999999)',
         N'{"UyeID":999,"TcKimlikNo":"99999999999","Ad":"Örnek","Soyad":"Kayıt","UyelikPaketID":1,"Aktif":true,"Aciklama":"SilinenKayitArsivi demo kaydıdır."}',
         DATEADD(DAY, -2, SYSDATETIME()), SUSER_SNAME());
    PRINT N'1 örnek arşiv kaydı eklendi.';
END
GO
