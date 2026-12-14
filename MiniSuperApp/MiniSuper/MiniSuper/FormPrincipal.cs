using System.Data;
using MiniSuper;
using Oracle.ManagedDataAccess.Client;
using Oracle.ManagedDataAccess.Types;

namespace SistemaVentas;

public partial class FormPrincipal : Form
{
    private int idUsuario;
    private string usuarioApp = "";
    private string nombreRol = "";
    private string sesId = "";

    public bool CerroSesion { get; private set; }

    // Constructor vacío: lo usa el diseñador de Visual Studio
    public FormPrincipal()
    {
        InitializeComponent();
    }

    public FormPrincipal(int idUsuario, string usuarioApp, string nombreRol, string sesId) : this()
    {
        this.idUsuario = idUsuario;
        this.usuarioApp = usuarioApp;
        this.nombreRol = nombreRol;
        this.sesId = sesId;
    }

    private void FormPrincipal_Load(object sender, EventArgs e)
    {
        if (DesignMode) return;

        Tema.EstilizarGrid(dgvProductos);
        Tema.EstilizarGrid(dgvReportes);
        dgvProductos.CellFormatting += dgvProductos_CellFormatting;

        lblSesion.Text = $"Usuario: {usuarioApp} | Rol: {nombreRol} | Sesión: {sesId}";
        lblUsuarioSide.Text = usuarioApp;
        lblRolSide.Text = RolBonito();
        avatarUsuario.Text = string.IsNullOrEmpty(usuarioApp) ? "?" : usuarioApp.Substring(0, 1).ToUpper();

        MostrarPestana(0);
        ConfigurarPorRol();
        CargarProductos();
    }

    private string RolBonito()
    {
        switch (nombreRol)
        {
            case "CAJERO": return "Cajero";
            case "JEFE_PISO": return "Jefe de piso";
            case "DUENO": return "Dueño";
            default: return nombreRol;
        }
    }

    // ---------- Navegación lateral ----------
    private void MostrarPestana(int indice)
    {
        string[] titulos = { "Operación y ventas", "Precios y existencias", "Consultas y bitácora" };
        tabControl1.SelectedIndex = indice;
        lblTitulo.Text = titulos[indice];
        btnNavOperacion.Activo = indice == 0;
        btnNavGestion.Activo = indice == 1;
        btnNavConsultas.Activo = indice == 2;
    }

    private void btnNavOperacion_Click(object sender, EventArgs e) { MostrarPestana(0); }
    private void btnNavGestion_Click(object sender, EventArgs e) { MostrarPestana(1); }
    private void btnNavConsultas_Click(object sender, EventArgs e) { MostrarPestana(2); }

    private void ConfigurarPorRol()
    {
        grpVenta.Enabled = nombreRol == "CAJERO" || nombreRol == "DUENO";
        grpPrecio.Enabled = nombreRol == "DUENO";
        grpStock.Enabled = nombreRol == "JEFE_PISO" || nombreRol == "DUENO";
        btnBitacora.Enabled = nombreRol == "DUENO";
    }

    private DataTable Consultar(string sql)
    {
        using (var conn = ConexionOracle.CrearConexion())
        using (var da = new OracleDataAdapter(sql, conn))
        {
            var dt = new DataTable();
            da.Fill(dt);
            return dt;
        }
    }

    private void CargarProductos()
    {
        try
        {
            string sql = nombreRol == "DUENO"
                ? "SELECT id_producto, nombre_prod, costo_unit, precio_unit, existencia FROM MS_PRODUCTOS ORDER BY id_producto"
                : "SELECT id_producto, nombre_prod, precio_unit, existencia FROM VW_CATALOGO_OPERACION ORDER BY id_producto";
            dgvProductos.DataSource = Consultar(sql);
            Tema.FormatearColumnas(dgvProductos);
            lblOrigen.Text = nombreRol == "DUENO"
                ? "Origen: MS_PRODUCTOS (con costo_unit)"
                : "Origen: VW_CATALOGO_OPERACION (sin costo_unit)";
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Error al cargar productos");
        }
    }

    private void dgvProductos_CellClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;
        string id = dgvProductos.Rows[e.RowIndex].Cells[0].Value?.ToString() ?? "";
        txtIdProducto.Text = id;
        txtIdGestion.Text = id;
    }

    // Resalta en rojo/ámbar las existencias agotadas o casi agotadas
    private void dgvProductos_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || e.Value == null) return;
        var col = dgvProductos.Columns[e.ColumnIndex];
        if (!string.Equals(col.DataPropertyName, "EXISTENCIA", StringComparison.OrdinalIgnoreCase)) return;
        if (!int.TryParse(e.Value.ToString(), out int n)) return;

        if (n == 0)
        {
            e.CellStyle.ForeColor = Tema.Rojo;
            e.CellStyle.Font = Tema.FuenteNegrita;
        }
        else if (n <= 2)
        {
            e.CellStyle.ForeColor = Tema.Ambar;
            e.CellStyle.Font = Tema.FuenteNegrita;
        }
    }

    // ---------- Pestaña 1: venta con transacción ----------
    private void btnVender_Click(object sender, EventArgs e)
    {
        if (!int.TryParse(txtIdProducto.Text, out int idProducto))
        {
            MessageBox.Show("Selecciona un producto de la tabla o escribe su id_producto.");
            return;
        }

        using (var conn = ConexionOracle.CrearConexion())
        {
            try
            {
                conn.Open();
                using (var tx = conn.BeginTransaction())
                {
                    try
                    {
                        int idVenta;
                        using (var cmd = new OracleCommand(
                            @"INSERT INTO MS_VENTAS (id_usuario, total_venta, ses_id)
                              VALUES (:p_usuario, 0, :p_ses)
                              RETURNING id_venta INTO :p_id_venta", conn))
                        {
                            cmd.BindByName = true;
                            cmd.Transaction = tx;
                            cmd.Parameters.Add("p_usuario", OracleDbType.Int32).Value = idUsuario;
                            cmd.Parameters.Add("p_ses", OracleDbType.Varchar2).Value = sesId;
                            var pId = new OracleParameter("p_id_venta", OracleDbType.Decimal)
                            {
                                Direction = ParameterDirection.Output
                            };
                            cmd.Parameters.Add(pId);
                            cmd.ExecuteNonQuery();
                            idVenta = ((OracleDecimal)pId.Value).ToInt32();
                        }

                        using (var sp = new OracleCommand("SP_REGISTRAR_VENTA", conn))
                        {
                            sp.CommandType = CommandType.StoredProcedure;
                            sp.BindByName = true;
                            sp.Transaction = tx;
                            sp.Parameters.Add("p_id_venta", OracleDbType.Int32).Value = idVenta;
                            sp.Parameters.Add("p_id_producto", OracleDbType.Int32).Value = idProducto;
                            sp.Parameters.Add("p_cantidad", OracleDbType.Int32).Value = (int)numCantidad.Value;
                            sp.Parameters.Add("p_ses_id", OracleDbType.Varchar2).Value = sesId;
                            sp.ExecuteNonQuery();
                        }

                        tx.Commit();
                        MessageBox.Show("Venta registrada correctamente");
                    }
                    catch (OracleException ex)
                    {
                        tx.Rollback();
                        MessageBox.Show(ex.Message, "No se pudo registrar la venta");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error");
            }
        }
        CargarProductos();
    }

    // ---------- Pestaña 2: precios y existencias ----------
    private void EjecutarUpdate(string sql, string nombreParam, OracleDbType tipo, object valor, int idProducto)
    {
        try
        {
            using (var conn = ConexionOracle.CrearConexion())
            {
                conn.Open();
                using (var cmd = new OracleCommand(sql, conn))
                {
                    cmd.BindByName = true;
                    cmd.Parameters.Add(nombreParam, tipo).Value = valor;
                    cmd.Parameters.Add("p_id", OracleDbType.Int32).Value = idProducto;
                    int filas = cmd.ExecuteNonQuery();
                    MessageBox.Show(filas > 0 ? "Cambio guardado" : "No se encontró el producto");
                }
            }
        }
        catch (OracleException ex)
        {
            MessageBox.Show(ex.Message, "No se pudo guardar el cambio");
        }
        CargarProductos();
    }

    private void btnCambiarPrecio_Click(object sender, EventArgs e)
    {
        if (!int.TryParse(txtIdGestion.Text, out int id) || !decimal.TryParse(txtNuevoPrecio.Text, out decimal precio))
        {
            MessageBox.Show("Revisa el id_producto y el nuevo precio.");
            return;
        }
        EjecutarUpdate("UPDATE MS_PRODUCTOS SET precio_unit = :p_precio WHERE id_producto = :p_id",
            "p_precio", OracleDbType.Decimal, precio, id);
    }

    private void btnAjustarStock_Click(object sender, EventArgs e)
    {
        if (!int.TryParse(txtIdGestion.Text, out int id))
        {
            MessageBox.Show("Revisa el id_producto.");
            return;
        }
        EjecutarUpdate("UPDATE MS_PRODUCTOS SET existencia = :p_exist WHERE id_producto = :p_id",
            "p_exist", OracleDbType.Int32, (int)numExistencia.Value, id);
    }

    // ---------- Pestaña 3: consultas ----------
    private void CargarReporte(string sql)
    {
        try
        {
            dgvReportes.DataSource = Consultar(sql);
            Tema.FormatearColumnas(dgvReportes);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Error en la consulta");
        }
    }

    private void btnHistorial_Click(object sender, EventArgs e)
    {
        CargarReporte(
            @"SELECT v.id_venta, u.usuario_app, r.nombre_rol, p.nombre_prod, d.cantidad,
                     d.precio_unit, v.total_venta, v.ses_id
                FROM MS_VENTAS v
                JOIN MS_USUARIOS u ON v.id_usuario = u.id_usuario
                JOIN MS_ROLES r ON u.id_rol = r.id_rol
                JOIN MS_DETALLE_VENTA d ON v.id_venta = d.id_venta
                JOIN MS_PRODUCTOS p ON d.id_producto = p.id_producto
               ORDER BY v.id_venta DESC");
    }

    private void btnStockBajo_Click(object sender, EventArgs e)
    {
        CargarReporte(
            @"SELECT id_producto, nombre_prod, precio_unit, existencia
                FROM VW_CATALOGO_OPERACION
               WHERE existencia < (SELECT AVG(existencia) FROM MS_PRODUCTOS)");
    }

    private void btnBitacora_Click(object sender, EventArgs e)
    {
        CargarReporte(
            @"SELECT 'BITACORA' AS origen, b.fecha_reg AS fecha, b.ses_id AS quien,
                     b.tabla_afec || ' ' || b.accion AS evento, b.detalle
                FROM MS_BITACORA b
              UNION ALL
              SELECT 'PERMISOS', h.fecha_cambio, h.modificado_por,
                     r.nombre_rol || ' ' || h.accion_permiso || ' ' || h.permiso_clave, h.detalle
                FROM MS_HIST_PERMISOS h
                JOIN MS_ROLES r ON h.id_rol = r.id_rol
               ORDER BY 2 DESC");
    }

    private void btnCerrarSesion_Click(object sender, EventArgs e)
    {
        CerroSesion = true;
        Close();
    }
}
