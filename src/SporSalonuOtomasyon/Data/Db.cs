using System.Configuration;
using System.Data;
using Microsoft.Data.SqlClient;

namespace SporSalonuOtomasyon.Data;

/// <summary>
/// Veritabanı erişim katmanı. Tüm işlemler App.config içindeki
/// "SporSalonuConnectionString" bağlantı dizesi ve stored procedure'ler ile yapılır.
/// </summary>
public static class Db
{
    public const string BaglantiDizesiAdi = "SporSalonuConnectionString";

    public static string ConnectionString
    {
        get
        {
            ConnectionStringSettings? ayar = ConfigurationManager.ConnectionStrings[BaglantiDizesiAdi];
            if (ayar is null || string.IsNullOrWhiteSpace(ayar.ConnectionString))
                throw new InvalidOperationException(
                    $"App.config içinde '{BaglantiDizesiAdi}' adlı bağlantı dizesi bulunamadı.");
            return ayar.ConnectionString;
        }
    }

    /// <summary>Bağlantı dizesindeki Sunucu ve Veritabanı bilgisini okur.</summary>
    public static (string Sunucu, string Veritabani) BaglantiBilgisi()
    {
        SqlConnectionStringBuilder b = new(ConnectionString);
        return (b.DataSource, b.InitialCatalog);
    }

    /// <summary>SQL parametresi üretir; null değerleri DBNull.Value olarak gönderir.</summary>
    public static SqlParameter P(string ad, object? deger)
        => new(ad, deger ?? DBNull.Value);

    private static SqlCommand Komut(SqlConnection baglanti, string prosedur, SqlParameter[] parametreler)
    {
        SqlCommand komut = new(prosedur, baglanti)
        {
            CommandType = CommandType.StoredProcedure,
            CommandTimeout = 30
        };
        foreach (SqlParameter p in parametreler)
            komut.Parameters.Add(p);
        return komut;
    }

    /// <summary>Listeleme prosedürünü çalıştırıp sonucu DataTable olarak döndürür.</summary>
    public static DataTable Tablo(string prosedur, params SqlParameter[] parametreler)
    {
        using SqlConnection baglanti = new(ConnectionString);
        baglanti.Open();
        using SqlCommand komut = Komut(baglanti, prosedur, parametreler);
        using SqlDataAdapter adaptor = new(komut);
        DataTable tablo = new();
        adaptor.Fill(tablo);
        return tablo;
    }

    /// <summary>Ekleme prosedürünü çalıştırır ve üretilen yeni kayıt kimliğini (SCOPE_IDENTITY) döndürür.</summary>
    public static int YeniId(string prosedur, params SqlParameter[] parametreler)
    {
        using SqlConnection baglanti = new(ConnectionString);
        baglanti.Open();
        using SqlCommand komut = Komut(baglanti, prosedur, parametreler);
        object? sonuc = komut.ExecuteScalar();
        if (sonuc is null || sonuc == DBNull.Value)
            throw new InvalidOperationException("Kayıt işlendi ancak yeni kayıt kimliği alınamadı.");
        return Convert.ToInt32(sonuc);
    }

    /// <summary>Güncelleme / silme prosedürünü çalıştırır.</summary>
    public static void Calistir(string prosedur, params SqlParameter[] parametreler)
    {
        using SqlConnection baglanti = new(ConnectionString);
        baglanti.Open();
        using SqlCommand komut = Komut(baglanti, prosedur, parametreler);
        komut.ExecuteNonQuery();
    }

    /// <summary>Bağlantıyı ve veritabanını dener; başarılıysa sunucu/veritabanı bilgisini döndürür.</summary>
    public static string BaglantiTesti()
    {
        using SqlConnection baglanti = new(ConnectionString);
        baglanti.Open();
        using SqlCommand komut = new(
            @"SELECT @@SERVERNAME AS Sunucu,
                     DB_NAME() AS Veritabani,
                     CAST(SERVERPROPERTY('ProductVersion') AS NVARCHAR(50)) AS Surum,
                     (SELECT COUNT(*) FROM dbo.Uyeler) AS UyeSayisi",
            baglanti);
        using SqlDataReader okuyucu = komut.ExecuteReader();
        if (!okuyucu.Read())
            throw new InvalidOperationException("Bağlantı açıldı ancak sunucu bilgisi okunamadı.");

        string sunucu = okuyucu["Sunucu"]?.ToString() ?? ".";
        string veritabani = okuyucu["Veritabani"]?.ToString() ?? "";
        string surum = okuyucu["Surum"]?.ToString() ?? "";
        int uyeSayisi = Convert.ToInt32(okuyucu["UyeSayisi"]);

        return $"Sunucu: {sunucu}  •  Veritabanı: {veritabani}\nSQL Server sürümü: {surum}  •  Kayıtlı üye: {uyeSayisi}";
    }
}
