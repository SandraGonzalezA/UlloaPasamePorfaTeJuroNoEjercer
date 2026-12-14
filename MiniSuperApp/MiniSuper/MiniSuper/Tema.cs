using System.Drawing.Drawing2D;

namespace SistemaVentas;

/// <summary>Paleta verde olivo y ayudas de estilo para todo el sistema.</summary>
public static class Tema
{
    public static readonly Color OlivoOscuro = Color.FromArgb(59, 68, 34);    // barra lateral
    public static readonly Color Olivo = Color.FromArgb(102, 118, 47);        // botones principales
    public static readonly Color OlivoHover = Color.FromArgb(85, 99, 42);
    public static readonly Color OlivoPress = Color.FromArgb(68, 79, 33);
    public static readonly Color OlivoClaro = Color.FromArgb(181, 191, 130);
    public static readonly Color OlivoPalido = Color.FromArgb(228, 232, 204);
    public static readonly Color Crema = Color.FromArgb(244, 241, 228);       // fondo general
    public static readonly Color CremaOscuro = Color.FromArgb(233, 228, 207);
    public static readonly Color Borde = Color.FromArgb(221, 216, 188);
    public static readonly Color Texto = Color.FromArgb(46, 51, 25);
    public static readonly Color TextoSuave = Color.FromArgb(110, 115, 88);
    public static readonly Color Alterna = Color.FromArgb(250, 248, 239);
    public static readonly Color Rojo = Color.FromArgb(168, 73, 58);
    public static readonly Color Ambar = Color.FromArgb(183, 121, 31);

    public static readonly Font FuenteNegrita = new Font("Segoe UI Semibold", 10F);

    private static readonly Dictionary<string, string> Encabezados = new()
    {
        ["ID_PRODUCTO"] = "ID",
        ["NOMBRE_PROD"] = "Producto",
        ["COSTO_UNIT"] = "Costo",
        ["PRECIO_UNIT"] = "Precio",
        ["EXISTENCIA"] = "Existencia",
        ["ID_VENTA"] = "Venta",
        ["USUARIO_APP"] = "Usuario",
        ["NOMBRE_ROL"] = "Rol",
        ["CANTIDAD"] = "Cant.",
        ["TOTAL_VENTA"] = "Total",
        ["SES_ID"] = "Sesión",
        ["ORIGEN"] = "Origen",
        ["FECHA"] = "Fecha",
        ["QUIEN"] = "Quién",
        ["EVENTO"] = "Evento",
        ["DETALLE"] = "Detalle"
    };

    private static readonly string[] Dinero = { "COSTO_UNIT", "PRECIO_UNIT", "TOTAL_VENTA" };

    public static GraphicsPath RectRedondo(Rectangle r, int radio)
    {
        int d = Math.Max(1, Math.Min(radio * 2, Math.Min(r.Width, r.Height)));
        var path = new GraphicsPath();
        path.AddArc(r.X, r.Y, d, d, 180, 90);
        path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
        path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
        path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        return path;
    }

    public static void EstilizarGrid(DataGridView dgv)
    {
        dgv.BorderStyle = BorderStyle.None;
        dgv.BackgroundColor = Color.White;
        dgv.EnableHeadersVisualStyles = false;
        dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        dgv.ColumnHeadersHeight = 40;
        dgv.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = Olivo,
            ForeColor = Color.White,
            Font = new Font("Segoe UI Semibold", 9.5F),
            Alignment = DataGridViewContentAlignment.MiddleLeft,
            Padding = new Padding(10, 0, 0, 0),
            SelectionBackColor = Olivo,
            SelectionForeColor = Color.White
        };
        dgv.DefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = Color.White,
            ForeColor = Texto,
            Font = new Font("Segoe UI", 10F),
            Padding = new Padding(10, 0, 0, 0),
            SelectionBackColor = OlivoPalido,
            SelectionForeColor = Texto
        };
        dgv.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle { BackColor = Alterna };
        dgv.RowHeadersVisible = false;
        dgv.RowTemplate.Height = 36;
        dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        dgv.GridColor = Borde;
        dgv.AllowUserToAddRows = false;
        dgv.AllowUserToDeleteRows = false;
        dgv.AllowUserToResizeRows = false;
        dgv.ReadOnly = true;
        dgv.MultiSelect = false;
        dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
    }

    public static void FormatearColumnas(DataGridView dgv)
    {
        foreach (DataGridViewColumn col in dgv.Columns)
        {
            string clave = (col.DataPropertyName ?? col.Name).ToUpperInvariant();
            if (Encabezados.TryGetValue(clave, out var texto)) col.HeaderText = texto;
            if (Array.IndexOf(Dinero, clave) >= 0)
            {
                col.DefaultCellStyle.Format = "C2";
                col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
            if (clave == "FECHA") col.DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
            if (clave == "ID_PRODUCTO" || clave == "ID_VENTA" || clave == "CANTIDAD") col.FillWeight = 45;
            if (clave == "NOMBRE_PROD" || clave == "DETALLE") col.FillWeight = 160;
        }
    }
}
