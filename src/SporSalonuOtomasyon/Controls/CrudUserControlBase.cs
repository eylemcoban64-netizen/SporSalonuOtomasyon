using System.Globalization;
using SporSalonuOtomasyon.Data;

namespace SporSalonuOtomasyon.Controls;

/// <summary>Ana formun menüden seçtiği modüllerin ortak arayüzü.</summary>
public interface IRefreshable
{
    string Baslik { get; }
    void RefreshData();
}

/// <summary>
/// Tüm CRUD yönetim ekranlarının ortak davranışları:
/// hata / bilgi / onay mesajları, grid seçim yardımcıları ve güvenli işlem sarmalayıcısı.
/// </summary>
public abstract class CrudUserControlBase : UserControl, IRefreshable
{
    protected static readonly CultureInfo TrKultur = CultureInfo.GetCultureInfo("tr-TR");

    protected bool Yukleniyor;
    protected int? SeciliId;

    public abstract string Baslik { get; }
    public abstract void RefreshData();

    /// <summary>Boş / yalnızca boşluk içeren metinleri SQL NULL'a çevirir.</summary>
    protected static string? NullableMetin(string? metin)
        => string.IsNullOrWhiteSpace(metin) ? null : metin.Trim();

    protected static string ParaMetni(decimal tutar) => tutar.ToString("N2", TrKultur) + " ₺";

    /// <summary>Secenek listesiyle bağlı ComboBox'tan seçili kaydın ID'sini döndürür (seçim yoksa 0).</summary>
    protected static int ComboId(ComboBox combo)
    {
        if (combo.SelectedValue is int id) return id;
        if (combo.SelectedItem is Secenek secenek) return secenek.Id;
        return 0;
    }

    /// <summary>Grid'deki bool (BIT) değerlerini Evet / Hayır olarak gösterir.</summary>
    protected static void BoolGridFormat(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.Value is bool deger)
        {
            e.Value = deger ? "Evet" : "Hayır";
            e.FormattingApplied = true;
        }
    }

    protected static void GridSecimiTemizle(DataGridView grid)
    {
        if (grid.Rows.Count > 0)
        {
            grid.ClearSelection();
            grid.CurrentCell = null;
        }
    }

    /// <summary>Grid içinde verilen ID'ye sahip satırı seçer; seçim formu otomatik doldurur.</summary>
    protected static bool GridSatirSec(DataGridView grid, int id, string idKolonu)
    {
        // DataGridView.Cells[string], sütunun Name'ine göre arar; veri bağlama adı (DataPropertyName) farklı olabilir.
        int indeks = -1;
        foreach (DataGridViewColumn kolon in grid.Columns)
        {
            if (kolon.DataPropertyName == idKolonu || kolon.Name == idKolonu)
            {
                indeks = kolon.Index;
                break;
            }
        }
        if (indeks < 0) return false;

        foreach (DataGridViewRow satir in grid.Rows)
        {
            object? deger = satir.Cells[indeks].Value;
            if (deger is not null && deger != DBNull.Value && Convert.ToInt32(deger) == id)
            {
                grid.CurrentCell = satir.Cells[0];
                satir.Selected = true;
                return true;
            }
        }
        return false;
    }

    protected void GosterBilgi(string mesaj, string baslik = "İşlem Başarılı")
        => MessageBox.Show(this, mesaj, baslik, MessageBoxButtons.OK, MessageBoxIcon.Information);

    protected void GosterHata(string mesaj, string baslik = "İşlem Yapılamadı")
        => MessageBox.Show(this, mesaj, baslik, MessageBoxButtons.OK, MessageBoxIcon.Warning);

    protected bool OnayAl(string mesaj, string baslik = "Silme Onayı")
        => MessageBox.Show(this, mesaj, baslik, MessageBoxButtons.YesNo, MessageBoxIcon.Question,
            MessageBoxDefaultButton.Button2) == DialogResult.Yes;

    /// <summary>Bir işlemi çalıştırır; SQL ve doğrulama hatalarını kullanıcı dostu mesaj kutusuyla gösterir.</summary>
    protected void GuvenliCalistir(Action islem)
    {
        try
        {
            islem();
        }
        catch (Microsoft.Data.SqlClient.SqlException ex)
        {
            string mesaj = string.IsNullOrWhiteSpace(ex.Message) ? "Veritabanı işlemi sırasında bir hata oluştu." : ex.Message;
            if (ex.Number == -1 || ex.Number == 2 || ex.Number == 53 || ex.Number == 4060)
                mesaj += "\n\nSQL Server (SQLEXPRESS) hizmetinin çalıştığını ve SporSalonuOtomasyonDB veritabanına erişilebildiğini kontrol edin.";
            GosterHata(mesaj, "Veritabanı Hatası");
        }
        catch (InvalidOperationException ex)
        {
            GosterHata(ex.Message, "Eksik veya Geçersiz Bilgi");
        }
        catch (Exception ex)
        {
            GosterHata("Beklenmeyen bir hata oluştu:\n" + ex.Message, "Hata");
        }
    }
}
