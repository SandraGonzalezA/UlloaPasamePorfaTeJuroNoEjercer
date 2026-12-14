using MiniSuper;
using Oracle.ManagedDataAccess.Client;

namespace SistemaVentas;

public partial class FormLogin : Form
{
    public FormLogin()
    {
        InitializeComponent();
    }

    private void FormLogin_Load(object sender, EventArgs e)
    {
        if (cmbUsuario.Items.Count > 0) cmbUsuario.SelectedIndex = 0;
    }

    private void btnIngresar_Click(object sender, EventArgs e)
    {
        lblMensaje.ForeColor = Color.DimGray;
        lblMensaje.Text = "";
        string usuarioApp = cmbUsuario.Text;

        try
        {
            using (var conn = ConexionOracle.CrearConexion())
            {
                conn.Open();
                const string sql =
                    @"SELECT u.id_usuario, u.usuario_app, r.nombre_rol
                        FROM MS_USUARIOS u
                        JOIN MS_ROLES r ON u.id_rol = r.id_rol
                       WHERE u.usuario_app = :p_usuario
                         AND u.activo = 1";

                using (var cmd = new OracleCommand(sql, conn))
                {
                    cmd.BindByName = true;
                    cmd.Parameters.Add("p_usuario", OracleDbType.Varchar2).Value = usuarioApp;

                    using (var rd = cmd.ExecuteReader())
                    {
                        if (!rd.Read())
                        {
                            lblMensaje.ForeColor = Color.Firebrick;
                            lblMensaje.Text = "Usuario inactivo o no encontrado.";
                            return;
                        }

                        int idUsuario = Convert.ToInt32(rd["id_usuario"]);
                        string nombreRol = rd["nombre_rol"].ToString();
                        string sesId = $"SES-{DateTime.Now:yyyyMMddHHmmss}-{usuarioApp}";

                        var principal = new FormPrincipal(idUsuario, usuarioApp, nombreRol, sesId);
                        principal.FormClosed += (s, args) =>
                        {
                            if (principal.CerroSesion)
                            {
                                lblMensaje.Text = "";
                                Show();
                            }
                            else
                            {
                                Close();
                            }
                        };
                        Hide();
                        principal.Show();
                    }
                }
            }
        }
        catch (Exception ex)
        {
            lblMensaje.ForeColor = Color.Firebrick;
            lblMensaje.Text = "Error de conexión: " + ex.Message;
        }
    }
}
