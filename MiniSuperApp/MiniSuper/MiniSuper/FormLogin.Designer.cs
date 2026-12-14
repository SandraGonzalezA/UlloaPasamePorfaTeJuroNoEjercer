namespace SistemaVentas
{
    partial class FormLogin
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
            pnlMarca = new PanelDecorado();
            lblMarca = new Label();
            pnlLinea = new Panel();
            lblLema = new Label();
            pnlFormulario = new Panel();
            tarjetaLogin = new TarjetaPanel();
            lblBienvenida = new Label();
            lblIndicacion = new Label();
            lblUsuario = new Label();
            cmbUsuario = new ComboBox();
            btnIngresar = new BotonOlivo();
            lblMensaje = new Label();
            pnlMarca.SuspendLayout();
            pnlFormulario.SuspendLayout();
            tarjetaLogin.SuspendLayout();
            SuspendLayout();
            // 
            // pnlMarca
            // 
            pnlMarca.BackColor = Color.FromArgb(59, 68, 34);
            pnlMarca.CirculoInferior = true;
            pnlMarca.ColorCirculos = Color.FromArgb(24, 255, 255, 255);
            pnlMarca.Controls.Add(lblMarca);
            pnlMarca.Controls.Add(pnlLinea);
            pnlMarca.Controls.Add(lblLema);
            pnlMarca.Dock = DockStyle.Left;
            pnlMarca.Location = new Point(0, 0);
            pnlMarca.Name = "pnlMarca";
            pnlMarca.Size = new Size(320, 470);
            pnlMarca.TabIndex = 1;
            // 
            // lblMarca
            // 
            lblMarca.AutoSize = true;
            lblMarca.BackColor = Color.Transparent;
            lblMarca.Font = new Font("Georgia", 30F, FontStyle.Bold);
            lblMarca.ForeColor = Color.FromArgb(244, 241, 228);
            lblMarca.Location = new Point(34, 140);
            lblMarca.Name = "lblMarca";
            lblMarca.Size = new Size(200, 48);
            lblMarca.TabIndex = 0;
            lblMarca.Text = "MiniSuper";
            // 
            // pnlLinea
            // 
            pnlLinea.BackColor = Color.FromArgb(181, 191, 130);
            pnlLinea.Location = new Point(40, 204);
            pnlLinea.Name = "pnlLinea";
            pnlLinea.Size = new Size(56, 4);
            pnlLinea.TabIndex = 1;
            // 
            // lblLema
            // 
            lblLema.AutoSize = true;
            lblLema.BackColor = Color.Transparent;
            lblLema.Font = new Font("Segoe UI", 12F);
            lblLema.ForeColor = Color.FromArgb(181, 191, 130);
            lblLema.Location = new Point(38, 224);
            lblLema.Name = "lblLema";
            lblLema.Size = new Size(160, 42);
            lblLema.TabIndex = 2;
            lblLema.Text = "Control de ventas\r\ne inventario";
            // 
            // pnlFormulario
            // 
            pnlFormulario.BackColor = Color.FromArgb(244, 241, 228);
            pnlFormulario.Controls.Add(tarjetaLogin);
            pnlFormulario.Dock = DockStyle.Fill;
            pnlFormulario.Location = new Point(320, 0);
            pnlFormulario.Name = "pnlFormulario";
            pnlFormulario.Size = new Size(460, 470);
            pnlFormulario.TabIndex = 0;
            // 
            // tarjetaLogin
            // 
            tarjetaLogin.BackColor = Color.White;
            tarjetaLogin.ColorBorde = Color.FromArgb(221, 216, 188);
            tarjetaLogin.Controls.Add(lblBienvenida);
            tarjetaLogin.Controls.Add(lblIndicacion);
            tarjetaLogin.Controls.Add(lblUsuario);
            tarjetaLogin.Controls.Add(cmbUsuario);
            tarjetaLogin.Controls.Add(btnIngresar);
            tarjetaLogin.Controls.Add(lblMensaje);
            tarjetaLogin.Location = new Point(30, 50);
            tarjetaLogin.Name = "tarjetaLogin";
            tarjetaLogin.Radio = 18;
            tarjetaLogin.Size = new Size(400, 370);
            tarjetaLogin.TabIndex = 0;
            // 
            // lblBienvenida
            // 
            lblBienvenida.AutoSize = true;
            lblBienvenida.Font = new Font("Georgia", 20F, FontStyle.Bold);
            lblBienvenida.ForeColor = Color.FromArgb(46, 51, 25);
            lblBienvenida.Location = new Point(28, 28);
            lblBienvenida.Name = "lblBienvenida";
            lblBienvenida.Size = new Size(160, 32);
            lblBienvenida.TabIndex = 0;
            lblBienvenida.Text = "Bienvenido";
            // 
            // lblIndicacion
            // 
            lblIndicacion.AutoSize = true;
            lblIndicacion.Font = new Font("Segoe UI", 9.5F);
            lblIndicacion.ForeColor = Color.FromArgb(110, 115, 88);
            lblIndicacion.Location = new Point(30, 68);
            lblIndicacion.Name = "lblIndicacion";
            lblIndicacion.Size = new Size(200, 17);
            lblIndicacion.TabIndex = 1;
            lblIndicacion.Text = "Elige tu usuario para continuar";
            // 
            // lblUsuario
            // 
            lblUsuario.AutoSize = true;
            lblUsuario.Font = new Font("Segoe UI Semibold", 9.5F);
            lblUsuario.ForeColor = Color.FromArgb(46, 51, 25);
            lblUsuario.Location = new Point(30, 118);
            lblUsuario.Name = "lblUsuario";
            lblUsuario.Size = new Size(160, 17);
            lblUsuario.TabIndex = 2;
            lblUsuario.Text = "Usuario de la aplicación:";
            // 
            // cmbUsuario
            // 
            cmbUsuario.BackColor = Color.White;
            cmbUsuario.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbUsuario.FlatStyle = FlatStyle.Flat;
            cmbUsuario.Font = new Font("Segoe UI", 11F);
            cmbUsuario.ForeColor = Color.FromArgb(46, 51, 25);
            cmbUsuario.FormattingEnabled = true;
            cmbUsuario.Items.AddRange(new object[] { "cajero_prueba", "jp_prueba", "dueno_prueba" });
            cmbUsuario.Location = new Point(30, 142);
            cmbUsuario.Name = "cmbUsuario";
            cmbUsuario.Size = new Size(340, 28);
            cmbUsuario.TabIndex = 3;
            // 
            // btnIngresar
            // 
            btnIngresar.Font = new Font("Segoe UI Semibold", 11F);
            btnIngresar.Location = new Point(30, 198);
            btnIngresar.Name = "btnIngresar";
            btnIngresar.Radio = 12;
            btnIngresar.Size = new Size(340, 48);
            btnIngresar.TabIndex = 4;
            btnIngresar.Text = "Ingresar";
            btnIngresar.Click += btnIngresar_Click;
            // 
            // lblMensaje
            // 
            lblMensaje.Font = new Font("Segoe UI", 9.5F);
            lblMensaje.ForeColor = Color.DimGray;
            lblMensaje.Location = new Point(30, 268);
            lblMensaje.Name = "lblMensaje";
            lblMensaje.Size = new Size(340, 70);
            lblMensaje.TabIndex = 5;
            lblMensaje.TextAlign = ContentAlignment.TopCenter;
            // 
            // FormLogin
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(244, 241, 228);
            ClientSize = new Size(780, 470);
            Controls.Add(pnlFormulario);
            Controls.Add(pnlMarca);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "MiniSuper - Inicio de sesión";
            Load += FormLogin_Load;
            pnlMarca.ResumeLayout(false);
            pnlMarca.PerformLayout();
            pnlFormulario.ResumeLayout(false);
            tarjetaLogin.ResumeLayout(false);
            tarjetaLogin.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private PanelDecorado pnlMarca;
        private Label lblMarca;
        private Panel pnlLinea;
        private Label lblLema;
        private Panel pnlFormulario;
        private TarjetaPanel tarjetaLogin;
        private Label lblBienvenida;
        private Label lblIndicacion;
        private Label lblUsuario;
        private ComboBox cmbUsuario;
        private BotonOlivo btnIngresar;
        private Label lblMensaje;
    }
}
