using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

public class SidebarItem : Control
{
    public string Icon { get; set; }          // Segoe MDL2 glyph, e.g. "\uE80F"
    public string Caption { get; set; }
    public string Badge { get; set; }
    public Color BadgeColor { get; set; } = Color.FromArgb(150, 235, 210);
    public bool HasChevron { get; set; }
    public bool Expanded { get; set; }
    public bool Collapsed { get; set; }       // icon-only mode

    bool _active, _hover;
    public bool Active { get => _active; set { _active = value; Invalidate(); } }

    static readonly Color Bg = Color.FromArgb(27, 30, 34);
    static readonly Color HoverBg = Color.FromArgb(36, 40, 45);
    static readonly Color ActiveBg = Color.FromArgb(42, 46, 52);
    static readonly Color Dim = Color.FromArgb(150, 155, 162);

    public SidebarItem()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        Height = 44;
        Cursor = Cursors.Hand;
        Font = new Font("Segoe UI Semibold", 10F);
    }

    protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { _hover = false; Invalidate(); base.OnMouseLeave(e); }

    static GraphicsPath Round(Rectangle r, int rad)
    {
        var p = new GraphicsPath();
        int d = rad * 2;
        p.AddArc(r.X, r.Y, d, d, 180, 90);
        p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
        p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
        p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
        p.CloseFigure();
        return p;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
        g.Clear(Bg);

        var rect = new Rectangle(0, 0, Width - 1, Height - 1);
        if (_active || _hover)
            using (var path = Round(rect, 10))
            using (var b = new SolidBrush(_active ? ActiveBg : HoverBg))
                g.FillPath(b, path);

        var fg = _active ? Color.White : Dim;
        int textX = 16;

        if (Icon != null)
        {
            using (var f = new Font("Segoe MDL2 Assets", 14F))
                TextRenderer.DrawText(g, Icon, f, new Rectangle(12, 0, 30, Height), fg,
                    TextFormatFlags.VerticalCenter | TextFormatFlags.HorizontalCenter);
            textX = 50;
        }
        else textX = 40; // sub-item indent

        if (Collapsed) return;

        TextRenderer.DrawText(g, Caption, Font, new Rectangle(textX, 0, Width - textX - 10, Height), fg,
            TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis);

        int right = Width - 14;
        if (HasChevron)
        {
            using (var f = new Font("Segoe MDL2 Assets", 9F))
                TextRenderer.DrawText(g, Expanded ? "\uE70E" : "\uE70D", f,
                    new Rectangle(right - 20, 0, 20, Height), fg,
                    TextFormatFlags.VerticalCenter | TextFormatFlags.HorizontalCenter);
        }
        else if (Badge != null)
        {
            var sz = TextRenderer.MeasureText(Badge, Font);
            var br = new Rectangle(right - Math.Max(24, sz.Width + 8), (Height - 22) / 2,
                                   Math.Max(24, sz.Width + 8), 22);
            using (var path = Round(br, 5))
            using (var b = new SolidBrush(BadgeColor))
                g.FillPath(b, path);
            TextRenderer.DrawText(g, Badge, new Font("Segoe UI Semibold", 9F), br, Color.FromArgb(20, 30, 28),
                TextFormatFlags.VerticalCenter | TextFormatFlags.HorizontalCenter);
        }
    }
}