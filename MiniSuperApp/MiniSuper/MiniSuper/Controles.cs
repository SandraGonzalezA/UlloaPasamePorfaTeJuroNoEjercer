using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace SistemaVentas;

public enum VarianteBoton { Primario, Secundario, Navegacion, Contorno }

/// <summary>Botón plano con esquinas redondeadas y colores olivo.</summary>
public class BotonOlivo : Button
{
    private VarianteBoton _variante = VarianteBoton.Primario;
    private bool _hover, _presionado, _activo;
    private int _radio = 10;

    public BotonOlivo()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        FlatStyle = FlatStyle.Flat;
        FlatAppearance.BorderSize = 0;
        Cursor = Cursors.Hand;
        Font = new Font("Segoe UI Semibold", 10F);
        Size = new Size(160, 40);
    }

    [Category("MiniSuper"), DefaultValue(VarianteBoton.Primario)]
    public VarianteBoton Variante { get => _variante; set { _variante = value; Invalidate(); } }

    [Category("MiniSuper"), DefaultValue(false)]
    public bool Activo { get => _activo; set { _activo = value; Invalidate(); } }

    [Category("MiniSuper"), DefaultValue(10)]
    public int Radio { get => _radio; set { _radio = Math.Max(0, value); Invalidate(); } }

    protected override bool ShowFocusCues => false;

    protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { _hover = false; _presionado = false; Invalidate(); base.OnMouseLeave(e); }
    protected override void OnMouseDown(MouseEventArgs e) { if (e.Button == MouseButtons.Left) { _presionado = true; Invalidate(); } base.OnMouseDown(e); }
    protected override void OnMouseUp(MouseEventArgs e) { _presionado = false; Invalidate(); base.OnMouseUp(e); }
    protected override void OnEnabledChanged(EventArgs e) { Invalidate(); base.OnEnabledChanged(e); }
    protected override void OnTextChanged(EventArgs e) { Invalidate(); base.OnTextChanged(e); }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Parent?.BackColor ?? SystemColors.Control);

        var rect = new Rectangle(0, 0, Width - 1, Height - 1);
        Color relleno = Color.Transparent, borde = Color.Transparent, texto;

        switch (_variante)
        {
            case VarianteBoton.Primario:
                relleno = !Enabled ? Color.FromArgb(206, 208, 192)
                        : _presionado ? Tema.OlivoPress
                        : _hover ? Tema.OlivoHover : Tema.Olivo;
                texto = Enabled ? Color.White : Color.FromArgb(150, 152, 136);
                break;
            case VarianteBoton.Secundario:
                relleno = _hover && Enabled ? Tema.OlivoPalido : Color.White;
                borde = Enabled ? Tema.Olivo : Tema.Borde;
                texto = Enabled ? Tema.OlivoOscuro : Color.FromArgb(150, 152, 136);
                break;
            case VarianteBoton.Navegacion:
                if (_activo) relleno = Color.FromArgb(85, 99, 42);
                else if (_hover) relleno = Color.FromArgb(70, 80, 38);
                texto = _activo ? Color.White : Color.FromArgb(217, 221, 191);
                if (!Enabled) texto = Color.FromArgb(130, 135, 105);
                break;
            default: // Contorno
                if (_hover && Enabled) relleno = Color.FromArgb(45, 255, 255, 255);
                borde = Tema.OlivoClaro;
                texto = Color.FromArgb(244, 241, 228);
                break;
        }

        using (var path = Tema.RectRedondo(rect, _radio))
        {
            if (relleno.A > 0) using (var b = new SolidBrush(relleno)) g.FillPath(b, path);
            if (borde.A > 0) using (var p = new Pen(borde, 1.5f)) g.DrawPath(p, path);
        }

        var flags = TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis |
                    TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix;
        Rectangle area = ClientRectangle;
        if (_variante == VarianteBoton.Navegacion)
        {
            if (_activo)
                using (var barra = Tema.RectRedondo(new Rectangle(0, 10, 4, Height - 20), 2))
                using (var b = new SolidBrush(Tema.OlivoClaro))
                    g.FillPath(b, barra);
            flags |= TextFormatFlags.Left;
            area = new Rectangle(22, 0, Width - 30, Height);
        }
        else
        {
            flags |= TextFormatFlags.HorizontalCenter;
        }
        TextRenderer.DrawText(g, Text, Font, area, texto, flags);
    }
}

/// <summary>Tarjeta blanca con borde suave y esquinas redondeadas.</summary>
public class TarjetaPanel : Panel
{
    private int _radio = 16;
    private Color _colorBorde = Color.FromArgb(221, 216, 188);

    public TarjetaPanel()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        BackColor = Color.White;
    }

    [Category("MiniSuper"), DefaultValue(16)]
    public int Radio { get => _radio; set { _radio = Math.Max(0, value); Invalidate(); } }

    [Category("MiniSuper")]
    public Color ColorBorde { get => _colorBorde; set { _colorBorde = value; Invalidate(); } }

    protected override void OnPaintBackground(PaintEventArgs e) { }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Parent?.BackColor ?? SystemColors.Control);
        var rect = new Rectangle(0, 0, Width - 1, Height - 1);
        using (var path = Tema.RectRedondo(rect, _radio))
        using (var fill = new SolidBrush(BackColor))
        using (var pen = new Pen(_colorBorde, 1f))
        {
            g.FillPath(fill, path);
            g.DrawPath(pen, path);
        }
    }
}

/// <summary>Panel de color sólido con círculos translúcidos decorativos.</summary>
public class PanelDecorado : Panel
{
    private Color _colorCirculos = Color.FromArgb(24, 255, 255, 255);
    private bool _circuloInferior;

    public PanelDecorado()
    {
        DoubleBuffered = true;
        ResizeRedraw = true;
    }

    [Category("MiniSuper")]
    public Color ColorCirculos { get => _colorCirculos; set { _colorCirculos = value; Invalidate(); } }

    [Category("MiniSuper"), DefaultValue(false)]
    public bool CirculoInferior { get => _circuloInferior; set { _circuloInferior = value; Invalidate(); } }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        using (var b = new SolidBrush(_colorCirculos))
        {
            g.FillEllipse(b, Width - 120, -90, 270, 270);
            if (_circuloInferior) g.FillEllipse(b, -100, Height - 150, 240, 240);
        }
    }
}

/// <summary>Círculo con una inicial, para mostrar al usuario.</summary>
public class AvatarCircular : Control
{
    private Color _colorFondo = Color.FromArgb(181, 191, 130);

    public AvatarCircular()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        Size = new Size(46, 46);
        Font = new Font("Georgia", 14F, FontStyle.Bold);
        ForeColor = Color.FromArgb(59, 68, 34);
    }

    [Category("MiniSuper")]
    public Color ColorFondo { get => _colorFondo; set { _colorFondo = value; Invalidate(); } }

    protected override void OnTextChanged(EventArgs e) { Invalidate(); base.OnTextChanged(e); }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Parent?.BackColor ?? SystemColors.Control);
        using (var b = new SolidBrush(_colorFondo))
            g.FillEllipse(b, 0, 0, Width - 1, Height - 1);
        TextRenderer.DrawText(g, Text, Font, ClientRectangle, ForeColor,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
    }
}

/// <summary>TabControl que en ejecución oculta las pestañas (se navega con el menú lateral). En el diseñador se ven normales.</summary>
public class TabsOcultas : TabControl
{
    protected override void WndProc(ref Message m)
    {
        if (m.Msg == 0x1328 && !DesignMode) // TCM_ADJUSTRECT
        {
            m.Result = (IntPtr)1;
            return;
        }
        base.WndProc(ref m);
    }
}
