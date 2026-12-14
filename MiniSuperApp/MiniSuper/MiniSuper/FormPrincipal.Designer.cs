namespace SistemaVentas
{
    partial class FormPrincipal
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblMarca = new Label();
            lblSubMarca = new Label();
            avatarUsuario = new AvatarCircular();
            lblUsuarioSide = new Label();
            lblRolSide = new Label();
            lblMenu = new Label();
            btnNavOperacion = new BotonOlivo();
            btnNavGestion = new BotonOlivo();
            btnNavConsultas = new BotonOlivo();
            btnCerrarSesion = new BotonOlivo();
            pnlSidebar = new PanelDecorado();
            lblTitulo = new Label();
            lblSesion = new Label();
            pnlEncabezado = new Panel();
            lblCatalogoTitulo = new Label();
            lblOrigen = new Label();
            dgvProductos = new DataGridView();
            tarjetaCatalogo = new TarjetaPanel();
            lblVentaTitulo = new Label();
            lblIdProducto = new Label();
            txtIdProducto = new TextBox();
            lblCantidad = new Label();
            numCantidad = new NumericUpDown();
            btnVender = new BotonOlivo();
            lblVentaAyuda = new Label();
            grpVenta = new TarjetaPanel();
            tabOperacion = new TabPage();
            lblGestionTitulo = new Label();
            lblIdGestion = new Label();
            txtIdGestion = new TextBox();
            lblAyudaGestion = new Label();
            tarjetaId = new TarjetaPanel();
            lblPrecioTitulo = new Label();
            lblPrecioRol = new Label();
            txtNuevoPrecio = new TextBox();
            btnCambiarPrecio = new BotonOlivo();
            lblNotaPrecio = new Label();
            grpPrecio = new TarjetaPanel();
            lblStockTitulo = new Label();
            lblStockRol = new Label();
            numExistencia = new NumericUpDown();
            btnAjustarStock = new BotonOlivo();
            lblNotaStock = new Label();
            grpStock = new TarjetaPanel();
            tabGestion = new TabPage();
            lblReportesTitulo = new Label();
            lblReportesNota = new Label();
            btnHistorial = new BotonOlivo();
            btnStockBajo = new BotonOlivo();
            btnBitacora = new BotonOlivo();
            dgvReportes = new DataGridView();
            tarjetaReportes = new TarjetaPanel();
            tabConsultas = new TabPage();
            tabControl1 = new TabsOcultas();
            pnlContenido = new Panel();
            ((System.ComponentModel.ISupportInitialize)dgvProductos).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numCantidad).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numExistencia).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvReportes).BeginInit();
            pnlSidebar.SuspendLayout();
            pnlEncabezado.SuspendLayout();
            tarjetaCatalogo.SuspendLayout();
            grpVenta.SuspendLayout();
            tabOperacion.SuspendLayout();
            tarjetaId.SuspendLayout();
            grpPrecio.SuspendLayout();
            grpStock.SuspendLayout();
            tabGestion.SuspendLayout();
            tarjetaReportes.SuspendLayout();
            tabConsultas.SuspendLayout();
            tabControl1.SuspendLayout();
            pnlContenido.SuspendLayout();
            SuspendLayout();
            // 
            // lblMarca
            // 
            lblMarca.AutoSize = true;
            lblMarca.BackColor = Color.Transparent;
            lblMarca.Font = new Font("Georgia", 20F, FontStyle.Bold);
            lblMarca.ForeColor = Color.FromArgb(244, 241, 228);
            lblMarca.Location = new Point(24, 24);
            lblMarca.Name = "lblMarca";
            lblMarca.Size = new Size(100, 20);
            lblMarca.TabIndex = 0;
            lblMarca.Text = "MiniSuper";
            // 
            // lblSubMarca
            // 
            lblSubMarca.AutoSize = true;
            lblSubMarca.BackColor = Color.Transparent;
            lblSubMarca.Font = new Font("Segoe UI", 9F);
            lblSubMarca.ForeColor = Color.FromArgb(181, 191, 130);
            lblSubMarca.Location = new Point(27, 64);
            lblSubMarca.Name = "lblSubMarca";
            lblSubMarca.Size = new Size(100, 20);
            lblSubMarca.TabIndex = 1;
            lblSubMarca.Text = "Ventas e inventario";
            // 
            // avatarUsuario
            // 
            avatarUsuario.ColorFondo = Color.FromArgb(181, 191, 130);
            avatarUsuario.Font = new Font("Georgia", 14F, FontStyle.Bold);
            avatarUsuario.ForeColor = Color.FromArgb(59, 68, 34);
            avatarUsuario.Location = new Point(24, 112);
            avatarUsuario.Name = "avatarUsuario";
            avatarUsuario.Size = new Size(46, 46);
            avatarUsuario.TabIndex = 2;
            avatarUsuario.Text = "U";
            // 
            // lblUsuarioSide
            // 
            lblUsuarioSide.AutoSize = true;
            lblUsuarioSide.BackColor = Color.Transparent;
            lblUsuarioSide.Font = new Font("Segoe UI Semibold", 10.5F);
            lblUsuarioSide.ForeColor = Color.FromArgb(244, 241, 228);
            lblUsuarioSide.Location = new Point(82, 114);
            lblUsuarioSide.Name = "lblUsuarioSide";
            lblUsuarioSide.Size = new Size(100, 20);
            lblUsuarioSide.TabIndex = 3;
            lblUsuarioSide.Text = "Usuario";
            // 
            // lblRolSide
            // 
            lblRolSide.AutoSize = true;
            lblRolSide.BackColor = Color.Transparent;
            lblRolSide.Font = new Font("Segoe UI", 9F);
            lblRolSide.ForeColor = Color.FromArgb(181, 191, 130);
            lblRolSide.Location = new Point(83, 138);
            lblRolSide.Name = "lblRolSide";
            lblRolSide.Size = new Size(100, 20);
            lblRolSide.TabIndex = 4;
            lblRolSide.Text = "Rol";
            // 
            // lblMenu
            // 
            lblMenu.AutoSize = true;
            lblMenu.BackColor = Color.Transparent;
            lblMenu.Font = new Font("Segoe UI Semibold", 8.25F);
            lblMenu.ForeColor = Color.FromArgb(181, 191, 130);
            lblMenu.Location = new Point(27, 196);
            lblMenu.Name = "lblMenu";
            lblMenu.Size = new Size(100, 20);
            lblMenu.TabIndex = 5;
            lblMenu.Text = "MENÚ";
            // 
            // btnNavOperacion
            // 
            btnNavOperacion.Activo = true;
            btnNavOperacion.Font = new Font("Segoe UI Semibold", 10.5F);
            btnNavOperacion.Location = new Point(12, 222);
            btnNavOperacion.Name = "btnNavOperacion";
            btnNavOperacion.Radio = 10;
            btnNavOperacion.Size = new Size(226, 46);
            btnNavOperacion.TabIndex = 6;
            btnNavOperacion.Text = "Operación y ventas";
            btnNavOperacion.Variante = VarianteBoton.Navegacion;
            btnNavOperacion.Click += btnNavOperacion_Click;
            // 
            // btnNavGestion
            // 
            btnNavGestion.Font = new Font("Segoe UI Semibold", 10.5F);
            btnNavGestion.Location = new Point(12, 274);
            btnNavGestion.Name = "btnNavGestion";
            btnNavGestion.Radio = 10;
            btnNavGestion.Size = new Size(226, 46);
            btnNavGestion.TabIndex = 7;
            btnNavGestion.Text = "Precios y existencias";
            btnNavGestion.Variante = VarianteBoton.Navegacion;
            btnNavGestion.Click += btnNavGestion_Click;
            // 
            // btnNavConsultas
            // 
            btnNavConsultas.Font = new Font("Segoe UI Semibold", 10.5F);
            btnNavConsultas.Location = new Point(12, 326);
            btnNavConsultas.Name = "btnNavConsultas";
            btnNavConsultas.Radio = 10;
            btnNavConsultas.Size = new Size(226, 46);
            btnNavConsultas.TabIndex = 8;
            btnNavConsultas.Text = "Consultas y bitácora";
            btnNavConsultas.Variante = VarianteBoton.Navegacion;
            btnNavConsultas.Click += btnNavConsultas_Click;
            // 
            // btnCerrarSesion
            // 
            btnCerrarSesion.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnCerrarSesion.Font = new Font("Segoe UI Semibold", 10F);
            btnCerrarSesion.Location = new Point(16, 654);
            btnCerrarSesion.Name = "btnCerrarSesion";
            btnCerrarSesion.Radio = 10;
            btnCerrarSesion.Size = new Size(218, 44);
            btnCerrarSesion.TabIndex = 9;
            btnCerrarSesion.Text = "Cerrar sesión";
            btnCerrarSesion.Variante = VarianteBoton.Contorno;
            btnCerrarSesion.Click += btnCerrarSesion_Click;
            // 
            // pnlSidebar
            // 
            pnlSidebar.BackColor = Color.FromArgb(59, 68, 34);
            pnlSidebar.CirculoInferior = false;
            pnlSidebar.ColorCirculos = Color.FromArgb(24, 255, 255, 255);
            pnlSidebar.Dock = DockStyle.Left;
            pnlSidebar.Location = new Point(0, 0);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Size = new Size(250, 720);
            pnlSidebar.TabIndex = 1;
            pnlSidebar.Controls.Add(lblMarca);
            pnlSidebar.Controls.Add(lblSubMarca);
            pnlSidebar.Controls.Add(avatarUsuario);
            pnlSidebar.Controls.Add(lblUsuarioSide);
            pnlSidebar.Controls.Add(lblRolSide);
            pnlSidebar.Controls.Add(lblMenu);
            pnlSidebar.Controls.Add(btnNavOperacion);
            pnlSidebar.Controls.Add(btnNavGestion);
            pnlSidebar.Controls.Add(btnNavConsultas);
            pnlSidebar.Controls.Add(btnCerrarSesion);
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Georgia", 20F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.FromArgb(46, 51, 25);
            lblTitulo.Location = new Point(30, 14);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(100, 20);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Operación y ventas";
            // 
            // lblSesion
            // 
            lblSesion.AutoSize = true;
            lblSesion.Font = new Font("Segoe UI", 9F);
            lblSesion.ForeColor = Color.FromArgb(110, 115, 88);
            lblSesion.Location = new Point(33, 56);
            lblSesion.Name = "lblSesion";
            lblSesion.Size = new Size(100, 20);
            lblSesion.TabIndex = 1;
            lblSesion.Text = "Usuario: - | Rol: - | Sesión: -";
            // 
            // pnlEncabezado
            // 
            pnlEncabezado.BackColor = Color.FromArgb(244, 241, 228);
            pnlEncabezado.Dock = DockStyle.Top;
            pnlEncabezado.Location = new Point(0, 0);
            pnlEncabezado.Name = "pnlEncabezado";
            pnlEncabezado.Size = new Size(930, 88);
            pnlEncabezado.TabIndex = 1;
            pnlEncabezado.Controls.Add(lblTitulo);
            pnlEncabezado.Controls.Add(lblSesion);
            // 
            // lblCatalogoTitulo
            // 
            lblCatalogoTitulo.AutoSize = true;
            lblCatalogoTitulo.Font = new Font("Georgia", 13F, FontStyle.Bold);
            lblCatalogoTitulo.ForeColor = Color.FromArgb(46, 51, 25);
            lblCatalogoTitulo.Location = new Point(22, 16);
            lblCatalogoTitulo.Name = "lblCatalogoTitulo";
            lblCatalogoTitulo.Size = new Size(100, 20);
            lblCatalogoTitulo.TabIndex = 0;
            lblCatalogoTitulo.Text = "Catálogo de productos";
            // 
            // lblOrigen
            // 
            lblOrigen.AutoSize = true;
            lblOrigen.Font = new Font("Segoe UI", 9F);
            lblOrigen.ForeColor = Color.FromArgb(110, 115, 88);
            lblOrigen.Location = new Point(24, 46);
            lblOrigen.Name = "lblOrigen";
            lblOrigen.Size = new Size(100, 20);
            lblOrigen.TabIndex = 1;
            lblOrigen.Text = "Origen:";
            // 
            // dgvProductos
            // 
            dgvProductos.AllowUserToAddRows = false;
            dgvProductos.AllowUserToDeleteRows = false;
            dgvProductos.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvProductos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProductos.BackgroundColor = Color.White;
            dgvProductos.BorderStyle = BorderStyle.None;
            dgvProductos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProductos.Location = new Point(22, 76);
            dgvProductos.MultiSelect = false;
            dgvProductos.Name = "dgvProductos";
            dgvProductos.ReadOnly = true;
            dgvProductos.RowHeadersVisible = false;
            dgvProductos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProductos.Size = new Size(838, 274);
            dgvProductos.TabIndex = 2;
            dgvProductos.CellClick += dgvProductos_CellClick;
            // 
            // tarjetaCatalogo
            // 
            tarjetaCatalogo.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tarjetaCatalogo.BackColor = Color.White;
            tarjetaCatalogo.Location = new Point(20, 16);
            tarjetaCatalogo.Name = "tarjetaCatalogo";
            tarjetaCatalogo.Size = new Size(882, 372);
            tarjetaCatalogo.TabIndex = 0;
            tarjetaCatalogo.Controls.Add(lblCatalogoTitulo);
            tarjetaCatalogo.Controls.Add(lblOrigen);
            tarjetaCatalogo.Controls.Add(dgvProductos);
            // 
            // lblVentaTitulo
            // 
            lblVentaTitulo.AutoSize = true;
            lblVentaTitulo.Font = new Font("Georgia", 13F, FontStyle.Bold);
            lblVentaTitulo.ForeColor = Color.FromArgb(46, 51, 25);
            lblVentaTitulo.Location = new Point(22, 16);
            lblVentaTitulo.Name = "lblVentaTitulo";
            lblVentaTitulo.Size = new Size(100, 20);
            lblVentaTitulo.TabIndex = 0;
            lblVentaTitulo.Text = "Registrar venta";
            // 
            // lblIdProducto
            // 
            lblIdProducto.AutoSize = true;
            lblIdProducto.Font = new Font("Segoe UI", 9F);
            lblIdProducto.ForeColor = Color.FromArgb(110, 115, 88);
            lblIdProducto.Location = new Point(24, 58);
            lblIdProducto.Name = "lblIdProducto";
            lblIdProducto.Size = new Size(100, 20);
            lblIdProducto.TabIndex = 1;
            lblIdProducto.Text = "ID del producto";
            // 
            // txtIdProducto
            // 
            txtIdProducto.BorderStyle = BorderStyle.FixedSingle;
            txtIdProducto.Font = new Font("Segoe UI", 11F);
            txtIdProducto.Location = new Point(24, 80);
            txtIdProducto.Name = "txtIdProducto";
            txtIdProducto.Size = new Size(130, 27);
            txtIdProducto.TabIndex = 2;
            // 
            // lblCantidad
            // 
            lblCantidad.AutoSize = true;
            lblCantidad.Font = new Font("Segoe UI", 9F);
            lblCantidad.ForeColor = Color.FromArgb(110, 115, 88);
            lblCantidad.Location = new Point(184, 58);
            lblCantidad.Name = "lblCantidad";
            lblCantidad.Size = new Size(100, 20);
            lblCantidad.TabIndex = 3;
            lblCantidad.Text = "Cantidad";
            // 
            // numCantidad
            // 
            numCantidad.BorderStyle = BorderStyle.FixedSingle;
            numCantidad.Font = new Font("Segoe UI", 11F);
            numCantidad.Location = new Point(184, 80);
            numCantidad.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            numCantidad.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numCantidad.Name = "numCantidad";
            numCantidad.Size = new Size(110, 27);
            numCantidad.TabIndex = 4;
            numCantidad.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // btnVender
            // 
            btnVender.Font = new Font("Segoe UI Semibold", 10.5F);
            btnVender.Location = new Point(330, 70);
            btnVender.Name = "btnVender";
            btnVender.Size = new Size(210, 46);
            btnVender.TabIndex = 5;
            btnVender.Text = "Registrar venta";
            btnVender.Click += btnVender_Click;
            // 
            // lblVentaAyuda
            // 
            lblVentaAyuda.Font = new Font("Segoe UI", 9F);
            lblVentaAyuda.ForeColor = Color.FromArgb(110, 115, 88);
            lblVentaAyuda.Location = new Point(570, 74);
            lblVentaAyuda.Name = "lblVentaAyuda";
            lblVentaAyuda.Size = new Size(290, 40);
            lblVentaAyuda.TabIndex = 6;
            lblVentaAyuda.Text = "Toca una fila de la tabla para llenar el ID automáticamente.";
            // 
            // grpVenta
            // 
            grpVenta.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            grpVenta.BackColor = Color.White;
            grpVenta.Location = new Point(20, 400);
            grpVenta.Name = "grpVenta";
            grpVenta.Size = new Size(882, 160);
            grpVenta.TabIndex = 1;
            grpVenta.Controls.Add(lblVentaTitulo);
            grpVenta.Controls.Add(lblIdProducto);
            grpVenta.Controls.Add(txtIdProducto);
            grpVenta.Controls.Add(lblCantidad);
            grpVenta.Controls.Add(numCantidad);
            grpVenta.Controls.Add(btnVender);
            grpVenta.Controls.Add(lblVentaAyuda);
            // 
            // tabOperacion
            // 
            tabOperacion.BackColor = Color.FromArgb(244, 241, 228);
            tabOperacion.Location = new Point(4, 24);
            tabOperacion.Name = "tabOperacion";
            tabOperacion.Size = new Size(922, 604);
            tabOperacion.TabIndex = 0;
            tabOperacion.Text = "Operación y ventas";
            tabOperacion.Controls.Add(tarjetaCatalogo);
            tabOperacion.Controls.Add(grpVenta);
            // 
            // lblGestionTitulo
            // 
            lblGestionTitulo.AutoSize = true;
            lblGestionTitulo.Font = new Font("Georgia", 13F, FontStyle.Bold);
            lblGestionTitulo.ForeColor = Color.FromArgb(46, 51, 25);
            lblGestionTitulo.Location = new Point(22, 14);
            lblGestionTitulo.Name = "lblGestionTitulo";
            lblGestionTitulo.Size = new Size(100, 20);
            lblGestionTitulo.TabIndex = 0;
            lblGestionTitulo.Text = "Producto a modificar";
            // 
            // lblIdGestion
            // 
            lblIdGestion.AutoSize = true;
            lblIdGestion.Font = new Font("Segoe UI", 9F);
            lblIdGestion.ForeColor = Color.FromArgb(110, 115, 88);
            lblIdGestion.Location = new Point(24, 50);
            lblIdGestion.Name = "lblIdGestion";
            lblIdGestion.Size = new Size(100, 20);
            lblIdGestion.TabIndex = 1;
            lblIdGestion.Text = "ID del producto";
            // 
            // txtIdGestion
            // 
            txtIdGestion.BorderStyle = BorderStyle.FixedSingle;
            txtIdGestion.Font = new Font("Segoe UI", 11F);
            txtIdGestion.Location = new Point(24, 72);
            txtIdGestion.Name = "txtIdGestion";
            txtIdGestion.Size = new Size(130, 27);
            txtIdGestion.TabIndex = 2;
            // 
            // lblAyudaGestion
            // 
            lblAyudaGestion.Font = new Font("Segoe UI", 9F);
            lblAyudaGestion.ForeColor = Color.FromArgb(110, 115, 88);
            lblAyudaGestion.Location = new Point(184, 76);
            lblAyudaGestion.Name = "lblAyudaGestion";
            lblAyudaGestion.Size = new Size(500, 20);
            lblAyudaGestion.TabIndex = 3;
            lblAyudaGestion.Text = "Toca una fila en Operación y ventas o escribe el ID.";
            // 
            // tarjetaId
            // 
            tarjetaId.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            tarjetaId.BackColor = Color.White;
            tarjetaId.Location = new Point(20, 16);
            tarjetaId.Name = "tarjetaId";
            tarjetaId.Size = new Size(882, 116);
            tarjetaId.TabIndex = 0;
            tarjetaId.Controls.Add(lblGestionTitulo);
            tarjetaId.Controls.Add(lblIdGestion);
            tarjetaId.Controls.Add(txtIdGestion);
            tarjetaId.Controls.Add(lblAyudaGestion);
            // 
            // lblPrecioTitulo
            // 
            lblPrecioTitulo.AutoSize = true;
            lblPrecioTitulo.Font = new Font("Georgia", 13F, FontStyle.Bold);
            lblPrecioTitulo.ForeColor = Color.FromArgb(46, 51, 25);
            lblPrecioTitulo.Location = new Point(22, 16);
            lblPrecioTitulo.Name = "lblPrecioTitulo";
            lblPrecioTitulo.Size = new Size(100, 20);
            lblPrecioTitulo.TabIndex = 0;
            lblPrecioTitulo.Text = "Cambio de precio";
            // 
            // lblPrecioRol
            // 
            lblPrecioRol.AutoSize = true;
            lblPrecioRol.Font = new Font("Segoe UI", 9F);
            lblPrecioRol.ForeColor = Color.FromArgb(110, 115, 88);
            lblPrecioRol.Location = new Point(24, 46);
            lblPrecioRol.Name = "lblPrecioRol";
            lblPrecioRol.Size = new Size(100, 20);
            lblPrecioRol.TabIndex = 1;
            lblPrecioRol.Text = "Solo DUENO";
            // 
            // txtNuevoPrecio
            // 
            txtNuevoPrecio.BorderStyle = BorderStyle.FixedSingle;
            txtNuevoPrecio.Font = new Font("Segoe UI", 11F);
            txtNuevoPrecio.Location = new Point(24, 86);
            txtNuevoPrecio.Name = "txtNuevoPrecio";
            txtNuevoPrecio.PlaceholderText = "Nuevo precio";
            txtNuevoPrecio.Size = new Size(170, 27);
            txtNuevoPrecio.TabIndex = 2;
            // 
            // btnCambiarPrecio
            // 
            btnCambiarPrecio.Font = new Font("Segoe UI Semibold", 10.5F);
            btnCambiarPrecio.Location = new Point(214, 78);
            btnCambiarPrecio.Name = "btnCambiarPrecio";
            btnCambiarPrecio.Size = new Size(190, 44);
            btnCambiarPrecio.TabIndex = 3;
            btnCambiarPrecio.Text = "Cambiar precio";
            btnCambiarPrecio.Click += btnCambiarPrecio_Click;
            // 
            // lblNotaPrecio
            // 
            lblNotaPrecio.Font = new Font("Segoe UI", 9F);
            lblNotaPrecio.ForeColor = Color.FromArgb(110, 115, 88);
            lblNotaPrecio.Location = new Point(24, 142);
            lblNotaPrecio.Name = "lblNotaPrecio";
            lblNotaPrecio.Size = new Size(380, 44);
            lblNotaPrecio.TabIndex = 4;
            lblNotaPrecio.Text = "Al guardar, TRG_PROD_AUD_AFTER registra el cambio en MS_BITACORA.";
            // 
            // grpPrecio
            // 
            grpPrecio.BackColor = Color.White;
            grpPrecio.Location = new Point(20, 148);
            grpPrecio.Name = "grpPrecio";
            grpPrecio.Size = new Size(432, 204);
            grpPrecio.TabIndex = 1;
            grpPrecio.Controls.Add(lblPrecioTitulo);
            grpPrecio.Controls.Add(lblPrecioRol);
            grpPrecio.Controls.Add(txtNuevoPrecio);
            grpPrecio.Controls.Add(btnCambiarPrecio);
            grpPrecio.Controls.Add(lblNotaPrecio);
            // 
            // lblStockTitulo
            // 
            lblStockTitulo.AutoSize = true;
            lblStockTitulo.Font = new Font("Georgia", 13F, FontStyle.Bold);
            lblStockTitulo.ForeColor = Color.FromArgb(46, 51, 25);
            lblStockTitulo.Location = new Point(22, 16);
            lblStockTitulo.Name = "lblStockTitulo";
            lblStockTitulo.Size = new Size(100, 20);
            lblStockTitulo.TabIndex = 0;
            lblStockTitulo.Text = "Ajuste de existencia";
            // 
            // lblStockRol
            // 
            lblStockRol.AutoSize = true;
            lblStockRol.Font = new Font("Segoe UI", 9F);
            lblStockRol.ForeColor = Color.FromArgb(110, 115, 88);
            lblStockRol.Location = new Point(24, 46);
            lblStockRol.Name = "lblStockRol";
            lblStockRol.Size = new Size(100, 20);
            lblStockRol.TabIndex = 1;
            lblStockRol.Text = "JEFE_PISO y DUENO";
            // 
            // numExistencia
            // 
            numExistencia.BorderStyle = BorderStyle.FixedSingle;
            numExistencia.Font = new Font("Segoe UI", 11F);
            numExistencia.Location = new Point(24, 86);
            numExistencia.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            numExistencia.Minimum = new decimal(new int[] { 1, 0, 0, int.MinValue });
            numExistencia.Name = "numExistencia";
            numExistencia.Size = new Size(130, 27);
            numExistencia.TabIndex = 2;
            numExistencia.Value = new decimal(new int[] { 10, 0, 0, 0 });
            // 
            // btnAjustarStock
            // 
            btnAjustarStock.Font = new Font("Segoe UI Semibold", 10.5F);
            btnAjustarStock.Location = new Point(214, 78);
            btnAjustarStock.Name = "btnAjustarStock";
            btnAjustarStock.Size = new Size(190, 44);
            btnAjustarStock.TabIndex = 3;
            btnAjustarStock.Text = "Ajustar stock";
            btnAjustarStock.Click += btnAjustarStock_Click;
            // 
            // lblNotaStock
            // 
            lblNotaStock.Font = new Font("Segoe UI", 9F);
            lblNotaStock.ForeColor = Color.FromArgb(110, 115, 88);
            lblNotaStock.Location = new Point(24, 142);
            lblNotaStock.Name = "lblNotaStock";
            lblNotaStock.Size = new Size(380, 44);
            lblNotaStock.TabIndex = 4;
            lblNotaStock.Text = "Si pones -1, el trigger TRG_PROD_NO_NEGATIVO lo bloquea.";
            // 
            // grpStock
            // 
            grpStock.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            grpStock.BackColor = Color.White;
            grpStock.Location = new Point(470, 148);
            grpStock.Name = "grpStock";
            grpStock.Size = new Size(432, 204);
            grpStock.TabIndex = 2;
            grpStock.Controls.Add(lblStockTitulo);
            grpStock.Controls.Add(lblStockRol);
            grpStock.Controls.Add(numExistencia);
            grpStock.Controls.Add(btnAjustarStock);
            grpStock.Controls.Add(lblNotaStock);
            // 
            // tabGestion
            // 
            tabGestion.BackColor = Color.FromArgb(244, 241, 228);
            tabGestion.Location = new Point(4, 24);
            tabGestion.Name = "tabGestion";
            tabGestion.Size = new Size(922, 604);
            tabGestion.TabIndex = 1;
            tabGestion.Text = "Precios y existencias";
            tabGestion.Controls.Add(tarjetaId);
            tabGestion.Controls.Add(grpPrecio);
            tabGestion.Controls.Add(grpStock);
            // 
            // lblReportesTitulo
            // 
            lblReportesTitulo.AutoSize = true;
            lblReportesTitulo.Font = new Font("Georgia", 13F, FontStyle.Bold);
            lblReportesTitulo.ForeColor = Color.FromArgb(46, 51, 25);
            lblReportesTitulo.Location = new Point(22, 14);
            lblReportesTitulo.Name = "lblReportesTitulo";
            lblReportesTitulo.Size = new Size(100, 20);
            lblReportesTitulo.TabIndex = 0;
            lblReportesTitulo.Text = "Consultas y reportes";
            // 
            // lblReportesNota
            // 
            lblReportesNota.AutoSize = true;
            lblReportesNota.Font = new Font("Segoe UI", 9F);
            lblReportesNota.ForeColor = Color.FromArgb(110, 115, 88);
            lblReportesNota.Location = new Point(24, 44);
            lblReportesNota.Name = "lblReportesNota";
            lblReportesNota.Size = new Size(100, 20);
            lblReportesNota.TabIndex = 1;
            lblReportesNota.Text = "JOIN, subconsulta y bitácora de auditoría.";
            // 
            // btnHistorial
            // 
            btnHistorial.Font = new Font("Segoe UI Semibold", 10F);
            btnHistorial.Location = new Point(24, 74);
            btnHistorial.Name = "btnHistorial";
            btnHistorial.Size = new Size(220, 42);
            btnHistorial.TabIndex = 2;
            btnHistorial.Text = "Historial de ventas";
            btnHistorial.Click += btnHistorial_Click;
            // 
            // btnStockBajo
            // 
            btnStockBajo.Font = new Font("Segoe UI Semibold", 10F);
            btnStockBajo.Location = new Point(256, 74);
            btnStockBajo.Name = "btnStockBajo";
            btnStockBajo.Size = new Size(240, 42);
            btnStockBajo.TabIndex = 3;
            btnStockBajo.Text = "Stock bajo el promedio";
            btnStockBajo.Click += btnStockBajo_Click;
            // 
            // btnBitacora
            // 
            btnBitacora.Font = new Font("Segoe UI Semibold", 10F);
            btnBitacora.Location = new Point(508, 74);
            btnBitacora.Name = "btnBitacora";
            btnBitacora.Size = new Size(240, 42);
            btnBitacora.TabIndex = 4;
            btnBitacora.Text = "Bitácora y permisos";
            btnBitacora.Click += btnBitacora_Click;
            // 
            // dgvReportes
            // 
            dgvReportes.AllowUserToAddRows = false;
            dgvReportes.AllowUserToDeleteRows = false;
            dgvReportes.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvReportes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvReportes.BackgroundColor = Color.White;
            dgvReportes.BorderStyle = BorderStyle.None;
            dgvReportes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvReportes.Location = new Point(22, 132);
            dgvReportes.Name = "dgvReportes";
            dgvReportes.ReadOnly = true;
            dgvReportes.RowHeadersVisible = false;
            dgvReportes.Size = new Size(838, 386);
            dgvReportes.TabIndex = 5;
            // 
            // tarjetaReportes
            // 
            tarjetaReportes.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tarjetaReportes.BackColor = Color.White;
            tarjetaReportes.Location = new Point(20, 16);
            tarjetaReportes.Name = "tarjetaReportes";
            tarjetaReportes.Size = new Size(882, 544);
            tarjetaReportes.TabIndex = 0;
            tarjetaReportes.Controls.Add(lblReportesTitulo);
            tarjetaReportes.Controls.Add(lblReportesNota);
            tarjetaReportes.Controls.Add(btnHistorial);
            tarjetaReportes.Controls.Add(btnStockBajo);
            tarjetaReportes.Controls.Add(btnBitacora);
            tarjetaReportes.Controls.Add(dgvReportes);
            // 
            // tabConsultas
            // 
            tabConsultas.BackColor = Color.FromArgb(244, 241, 228);
            tabConsultas.Location = new Point(4, 24);
            tabConsultas.Name = "tabConsultas";
            tabConsultas.Size = new Size(922, 604);
            tabConsultas.TabIndex = 2;
            tabConsultas.Text = "Consultas y bitácora";
            tabConsultas.Controls.Add(tarjetaReportes);
            // 
            // tabControl1
            // 
            tabControl1.Dock = DockStyle.Fill;
            tabControl1.Location = new Point(0, 88);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(930, 632);
            tabControl1.TabIndex = 0;
            tabControl1.Controls.Add(tabOperacion);
            tabControl1.Controls.Add(tabGestion);
            tabControl1.Controls.Add(tabConsultas);
            // 
            // pnlContenido
            // 
            pnlContenido.BackColor = Color.FromArgb(244, 241, 228);
            pnlContenido.Dock = DockStyle.Fill;
            pnlContenido.Location = new Point(250, 0);
            pnlContenido.Name = "pnlContenido";
            pnlContenido.Size = new Size(930, 720);
            pnlContenido.TabIndex = 0;
            pnlContenido.Controls.Add(tabControl1);
            pnlContenido.Controls.Add(pnlEncabezado);
            // 
            // FormPrincipal
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(244, 241, 228);
            ClientSize = new Size(1180, 720);
            Controls.Add(pnlContenido);
            Controls.Add(pnlSidebar);
            MinimumSize = new Size(1040, 680);
            Name = "FormPrincipal";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "MiniSuper - Sistema de ventas";
            Load += FormPrincipal_Load;
            pnlSidebar.ResumeLayout(false);
            pnlEncabezado.ResumeLayout(false);
            tarjetaCatalogo.ResumeLayout(false);
            grpVenta.ResumeLayout(false);
            tabOperacion.ResumeLayout(false);
            tarjetaId.ResumeLayout(false);
            grpPrecio.ResumeLayout(false);
            grpStock.ResumeLayout(false);
            tabGestion.ResumeLayout(false);
            tarjetaReportes.ResumeLayout(false);
            tabConsultas.ResumeLayout(false);
            tabControl1.ResumeLayout(false);
            pnlContenido.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvProductos).EndInit();
            ((System.ComponentModel.ISupportInitialize)numCantidad).EndInit();
            ((System.ComponentModel.ISupportInitialize)numExistencia).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvReportes).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label lblMarca;
        private Label lblSubMarca;
        private AvatarCircular avatarUsuario;
        private Label lblUsuarioSide;
        private Label lblRolSide;
        private Label lblMenu;
        private BotonOlivo btnNavOperacion;
        private BotonOlivo btnNavGestion;
        private BotonOlivo btnNavConsultas;
        private BotonOlivo btnCerrarSesion;
        private PanelDecorado pnlSidebar;
        private Label lblTitulo;
        private Label lblSesion;
        private Panel pnlEncabezado;
        private Label lblCatalogoTitulo;
        private Label lblOrigen;
        private DataGridView dgvProductos;
        private TarjetaPanel tarjetaCatalogo;
        private Label lblVentaTitulo;
        private Label lblIdProducto;
        private TextBox txtIdProducto;
        private Label lblCantidad;
        private NumericUpDown numCantidad;
        private BotonOlivo btnVender;
        private Label lblVentaAyuda;
        private TarjetaPanel grpVenta;
        private TabPage tabOperacion;
        private Label lblGestionTitulo;
        private Label lblIdGestion;
        private TextBox txtIdGestion;
        private Label lblAyudaGestion;
        private TarjetaPanel tarjetaId;
        private Label lblPrecioTitulo;
        private Label lblPrecioRol;
        private TextBox txtNuevoPrecio;
        private BotonOlivo btnCambiarPrecio;
        private Label lblNotaPrecio;
        private TarjetaPanel grpPrecio;
        private Label lblStockTitulo;
        private Label lblStockRol;
        private NumericUpDown numExistencia;
        private BotonOlivo btnAjustarStock;
        private Label lblNotaStock;
        private TarjetaPanel grpStock;
        private TabPage tabGestion;
        private Label lblReportesTitulo;
        private Label lblReportesNota;
        private BotonOlivo btnHistorial;
        private BotonOlivo btnStockBajo;
        private BotonOlivo btnBitacora;
        private DataGridView dgvReportes;
        private TarjetaPanel tarjetaReportes;
        private TabPage tabConsultas;
        private TabsOcultas tabControl1;
        private Panel pnlContenido;
    }
}
