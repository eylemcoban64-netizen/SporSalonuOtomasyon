using System.Data;
using System.Globalization;
using SporSalonuOtomasyon.Data;

namespace SporSalonuOtomasyon.Controls;

/// <summary>Genel Bakış (dashboard): özet kartlar, son satışlar ve son giriş hareketleri.</summary>
public partial class OverviewControl : UserControl, IRefreshable
{
    private static readonly CultureInfo Tr = CultureInfo.GetCultureInfo("tr-TR");

    private readonly StatCard _kartToplamUye;
    private readonly StatCard _kartAktifUye;
    private readonly StatCard _kartAktifEgitmen;
    private readonly StatCard _kartAktifPaket;
    private readonly StatCard _kartSatisToplam;
    private readonly StatCard _kartBugunkuGiris;
    private readonly StatCard _kartAcikGiris;
    private readonly StatCard _kartArsiv;

    public string Baslik => "Genel Bakış";

    public OverviewControl()
    {
        InitializeComponent();

        _kartToplamUye = new StatCard("Toplam Üye", Color.FromArgb(37, 99, 235));
        _kartAktifUye = new StatCard("Aktif Üye", Color.FromArgb(5, 150, 105));
        _kartAktifEgitmen = new StatCard("Aktif Eğitmen", Color.FromArgb(79, 70, 229));
        _kartAktifPaket = new StatCard("Aktif Paket", Color.FromArgb(217, 119, 6));
        _kartSatisToplam = new StatCard("Toplam Satış Tutarı", Color.FromArgb(225, 29, 72));
        _kartBugunkuGiris = new StatCard("Bugünkü Giriş", Color.FromArgb(8, 145, 178));
        _kartAcikGiris = new StatCard("Açık Giriş (Salonda)", Color.FromArgb(234, 88, 12));
        _kartArsiv = new StatCard("Arşiv Kaydı", Color.FromArgb(71, 85, 105));

        StatCard[] kartlar =
        {
            _kartToplamUye, _kartAktifUye, _kartAktifEgitmen, _kartAktifPaket,
            _kartSatisToplam, _kartBugunkuGiris, _kartAcikGiris, _kartArsiv
        };

        for (int i = 0; i < kartlar.Length; i++)
        {
            int sutun = i % 4;
            int satir = i / 4;
            kartlar[i].Dock = DockStyle.Fill;
            kartlar[i].Margin = new Padding(0, 0, sutun == 3 ? 0 : 14, satir == 0 ? 14 : 0);
            tlpKartlar.Controls.Add(kartlar[i], sutun, satir);
        }

        dgvSonGirisler.CellFormatting += DgvSonGirisler_CellFormatting;
        btnYenile.Click += (_, _) =>
        {
            try
            {
                RefreshData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Özet bilgiler yüklenemedi:\n" + ex.Message, "Veritabanı Hatası",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        };
    }

    private void DgvSonGirisler_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.ColumnIndex == colGirisSure.Index && e.Value is int dakika)
        {
            e.Value = $"{dakika} dk";
            e.FormattingApplied = true;
        }
    }

    public void RefreshData()
    {
        DataTable uyeler = Db.Tablo("sp_Uyeler_Listele");
        DataTable paketler = Db.Tablo("sp_UyelikPaketleri_Listele");
        DataTable egitmenler = Db.Tablo("sp_Egitmenler_Listele");
        DataTable satislar = Db.Tablo("sp_Satislar_Listele");
        DataTable girisler = Db.Tablo("sp_GirisLogları_Listele");
        DataTable arsiv = Db.Tablo("sp_SilinenKayitArsivi_Listele");

        decimal toplamSatis = 0;
        foreach (DataRow satir in satislar.Rows)
            toplamSatis += Convert.ToDecimal(satir["ToplamTutar"]);

        int bugunkuGiris = 0;
        int acikGiris = 0;
        foreach (DataRow satir in girisler.Rows)
        {
            if (Convert.ToDateTime(satir["GirisZamani"]).Date == DateTime.Today)
                bugunkuGiris++;
            if (satir["CikisZamani"] == DBNull.Value)
                acikGiris++;
        }

        _kartToplamUye.DegerAyarla(uyeler.Rows.Count.ToString("N0", Tr));
        _kartAktifUye.DegerAyarla(Say(uyeler, "Aktif").ToString("N0", Tr));
        _kartAktifEgitmen.DegerAyarla(Say(egitmenler, "Aktif").ToString("N0", Tr));
        _kartAktifPaket.DegerAyarla(Say(paketler, "Aktif").ToString("N0", Tr));
        _kartSatisToplam.DegerAyarla(toplamSatis.ToString("N2", Tr) + " ₺");
        _kartBugunkuGiris.DegerAyarla(bugunkuGiris.ToString("N0", Tr));
        _kartAcikGiris.DegerAyarla(acikGiris.ToString("N0", Tr));
        _kartArsiv.DegerAyarla(arsiv.Rows.Count.ToString("N0", Tr));

        dgvSonSatislar.DataSource = IlkSatirlar(satislar, 6);
        dgvSonSatislar.ClearSelection();
        dgvSonSatislar.CurrentCell = null;

        dgvSonGirisler.DataSource = IlkSatirlar(girisler, 6);
        dgvSonGirisler.ClearSelection();
        dgvSonGirisler.CurrentCell = null;

        lblGuncelleme.Text = "Son güncelleme: " + DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss", Tr);
    }

    private static int Say(DataTable tablo, string kolon)
    {
        int sayac = 0;
        foreach (DataRow satir in tablo.Rows)
        {
            if (satir[kolon] != DBNull.Value && Convert.ToBoolean(satir[kolon]))
                sayac++;
        }
        return sayac;
    }

    private static DataTable IlkSatirlar(DataTable kaynak, int adet)
    {
        DataTable sonuc = kaynak.Clone();
        for (int i = 0; i < kaynak.Rows.Count && i < adet; i++)
            sonuc.ImportRow(kaynak.Rows[i]);
        return sonuc;
    }
}
