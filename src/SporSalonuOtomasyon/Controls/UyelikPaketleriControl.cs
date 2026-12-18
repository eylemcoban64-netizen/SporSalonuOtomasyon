using System.Data;
using Microsoft.Data.SqlClient;
using SporSalonuOtomasyon.Data;

namespace SporSalonuOtomasyon.Controls;

/// <summary>Üyelik paketleri yönetim ekranı (Ekle / Listele / Güncelle / Sil).</summary>
public partial class UyelikPaketleriControl : CrudUserControlBase
{
    public override string Baslik => "Üyelik Paketleri";

    public UyelikPaketleriControl()
    {
        InitializeComponent();

        dgv.CellFormatting += BoolGridFormat;
        dgv.SelectionChanged += Dgv_SelectionChanged;
        btnAra.Click += (_, _) => GuvenliCalistir(Ara);
        btnTemizle.Click += (_, _) => GuvenliCalistir(() => { txtArama.Text = string.Empty; Ara(); });
        btnYeni.Click += (_, _) => YeniMod();
        btnKaydet.Click += (_, _) => GuvenliCalistir(Kaydet);
        btnSil.Click += (_, _) => GuvenliCalistir(Sil);
        btnYenile.Click += (_, _) => GuvenliCalistir(RefreshData);
        txtArama.KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                btnAra.PerformClick();
            }
        };
    }

    public override void RefreshData()
    {
        Yukleniyor = true;
        try
        {
            GridYukle();
        }
        finally
        {
            Yukleniyor = false;
        }
        YeniMod();
    }

    private void GridYukle()
    {
        DataTable tablo = Db.Tablo("sp_UyelikPaketleri_Listele", Db.P("@Arama", NullableMetin(txtArama.Text)));
        dgv.DataSource = tablo;
        GridSecimiTemizle(dgv);
    }

    private void Ara()
    {
        Yukleniyor = true;
        try
        {
            GridYukle();
        }
        finally
        {
            Yukleniyor = false;
        }
        YeniMod();
    }

    private void YeniMod()
    {
        SeciliId = null;
        lblFormBaslik.Text = "Yeni Paket";
        txtPaketAdi.Text = string.Empty;
        numSureAy.Value = 1;
        numFiyat.Value = 0;
        txtAciklama.Text = string.Empty;
        chkAktif.Checked = true;
        GridSecimiTemizle(dgv);
    }

    private void Dgv_SelectionChanged(object? sender, EventArgs e)
    {
        if (Yukleniyor || dgv.CurrentRow is null || !dgv.CurrentRow.Selected) return;
        if (dgv.CurrentRow.DataBoundItem is not DataRowView satir) return;

        SeciliId = Convert.ToInt32(satir["PaketID"]);
        lblFormBaslik.Text = $"Düzenleme — Paket #{SeciliId}";
        txtPaketAdi.Text = satir["PaketAdi"]?.ToString() ?? string.Empty;
        numSureAy.Value = Math.Clamp(Convert.ToInt32(satir["SureAy"]), numSureAy.Minimum, numSureAy.Maximum);
        numFiyat.Value = Math.Clamp(Convert.ToDecimal(satir["Fiyat"]), numFiyat.Minimum, numFiyat.Maximum);
        txtAciklama.Text = satir["Aciklama"]?.ToString() ?? string.Empty;
        chkAktif.Checked = Convert.ToBoolean(satir["Aktif"]);
    }

    private void Kaydet()
    {
        string paketAdi = txtPaketAdi.Text.Trim();
        if (paketAdi.Length == 0)
            throw new InvalidOperationException("Paket adı boş olamaz.");

        SqlParameter[] alanlar =
        {
            Db.P("@PaketAdi", paketAdi),
            Db.P("@SureAy", (short)numSureAy.Value),
            Db.P("@Fiyat", numFiyat.Value),
            Db.P("@Aciklama", NullableMetin(txtAciklama.Text)),
            Db.P("@Aktif", chkAktif.Checked)
        };

        if (SeciliId is null)
        {
            int yeniId = Db.YeniId("sp_UyelikPaketleri_Ekle", alanlar);
            YenileVeSec(yeniId);
            GosterBilgi($"Yeni üyelik paketi eklendi (PaketID = {yeniId}).");
            return;
        }

        int id = SeciliId.Value;
        Db.Calistir("sp_UyelikPaketleri_Guncelle",
            new[] { Db.P("@PaketID", id) }.Concat(alanlar).ToArray());
        YenileVeSec(id);
        GosterBilgi($"Üyelik paketi güncellendi (PaketID = {id}).");
    }

    private void YenileVeSec(int id)
    {
        txtArama.Text = string.Empty;
        Yukleniyor = true;
        try
        {
            GridYukle();
        }
        finally
        {
            Yukleniyor = false;
        }
        if (!GridSatirSec(dgv, id, "PaketID"))
            YeniMod();
        else
            Dgv_SelectionChanged(dgv, EventArgs.Empty);
    }

    private void Sil()
    {
        if (SeciliId is null)
            throw new InvalidOperationException("Silinecek paketi önce listeden seçiniz.");

        int id = SeciliId.Value;
        string ad = txtPaketAdi.Text.Trim();
        if (!OnayAl($"'{ad}' paketi kalıcı olarak silinecek.\n\nBu pakete bağlı üye veya satış kaydı varsa silme işlemi veritabanı tarafından engellenir.\n\nDevam edilsin mi?"))
            return;

        Db.Calistir("sp_UyelikPaketleri_Sil", Db.P("@PaketID", id));
        Yukleniyor = true;
        try
        {
            GridYukle();
        }
        finally
        {
            Yukleniyor = false;
        }
        YeniMod();
        GosterBilgi($"Paket silindi (PaketID = {id}).");
    }
}
