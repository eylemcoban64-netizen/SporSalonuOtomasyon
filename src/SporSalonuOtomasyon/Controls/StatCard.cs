using System.Drawing;
using System.Windows.Forms;

namespace SporSalonuOtomasyon.Controls;

/// <summary>Genel Bakış ekranındaki özet bilgi kartı.</summary>
public sealed class StatCard : UserControl
{
    private readonly Panel _vurgu;
    private readonly Label _lblEtiket;
    private readonly Label _lblDeger;

    public StatCard(string etiket, Color vurguRengi)
    {
        BackColor = Color.White;
        Margin = new Padding(0);
        MinimumSize = new Size(150, 84);

        _vurgu = new Panel
        {
            BackColor = vurguRengi,
            Location = new Point(0, 0),
            Size = new Size(5, 92)
        };

        _lblEtiket = new Label
        {
            AutoSize = false,
            Location = new Point(20, 12),
            Size = new Size(210, 22),
            Font = new Font("Segoe UI", 9F),
            ForeColor = Color.FromArgb(107, 114, 128),
            Text = etiket,
            TextAlign = ContentAlignment.MiddleLeft
        };

        _lblDeger = new Label
        {
            AutoSize = false,
            Location = new Point(18, 36),
            Size = new Size(212, 46),
            Font = new Font("Segoe UI", 22F, FontStyle.Bold),
            ForeColor = Color.FromArgb(17, 24, 39),
            Text = "—",
            TextAlign = ContentAlignment.MiddleLeft,
            AutoEllipsis = true
        };

        // Dock sırası: önce Fill (değer), sonra Top/Left kenarlar
        Controls.Add(_lblDeger);
        Controls.Add(_lblEtiket);
        Controls.Add(_vurgu);

        // Boyut en sonda atanır; OnResize içindeki alanlar bu noktada hazırdır.
        Size = new Size(240, 92);
    }

    public void DegerAyarla(string deger) => _lblDeger.Text = deger;

    public void AltBilgiAyarla(string altBilgi) => _lblEtiket.Text = altBilgi;

    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);
        if (_vurgu is null || _lblEtiket is null || _lblDeger is null) return;

        _vurgu.SetBounds(0, 0, 5, ClientSize.Height);
        _lblEtiket.SetBounds(20, 12, Math.Max(40, ClientSize.Width - 34), 22);
        _lblDeger.SetBounds(18, 36, Math.Max(40, ClientSize.Width - 30), Math.Max(24, ClientSize.Height - 42));
    }
}
