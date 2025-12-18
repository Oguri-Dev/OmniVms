using PTZManagement.Clases;
using PTZManagement.ControladoresDB;
using PTZManagement.Interfaces;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;


namespace PTZManagement.CustomUserControls
{
    internal partial class NuevoUsuario : UserControl
    {
        public Crud listener;
        public int idUsuario;
        public int accion;
        public string emailoriginal;
        public string usuariooriginal;

        List<TipoUsuario> lista_cargo = new List<TipoUsuario>();
        List<Usuario> lista_usuarios = new List<Usuario>();
        DBUsuario managerUsuario = new DBUsuario();
        DBUsuario managerTipoUsuario = new DBUsuario();

        public NuevoUsuario(int aa, int xx)
        {
            InitializeComponent();
            getInitialData();


            if (aa == 1 && xx != 0)
            {
                string imagePath = Path.Combine(Application.StartupPath, "images\\icons\\icons8-pencil-drawing-48.png");
                this.btnGrabarUsuario.Image = Image.FromFile(imagePath);
                btnGrabarUsuario.Text = "Editar";
                idUsuario = xx;
                accion = aa;
                carga_datos_editar(accion, idUsuario);
            }
            else
            {

                string imagePath = Path.Combine(Application.StartupPath, "images\\icons\\icons8-plus-96.png");
                this.btnGrabarUsuario.Image = Image.FromFile(imagePath);
                btnGrabarUsuario.Text = "Grabar";
                idUsuario = 0;
                accion = 0;
                loadCargoUsuario(accion, idUsuario);
            }

        }

        private void carga_datos_editar(int accion, int id)
        {
            //this.lista_cargo = managerTipoUsuario.getTipoUsuario();           
            Usuario usuario = managerUsuario.selectUsuario(id);

            txtNombreUsuario.Text = usuario.nombre;
            txtClave.Text = usuario.contrasena;
            txtClaveRepeat.Text = usuario.contrasena;
            txtEmail.Text = usuario.correo;
            int rol = usuario.idTipo;

            emailoriginal = usuario.correo;
            usuariooriginal = usuario.nombre;

            loadCargoUsuario(accion, rol);
        }

        private void btnGrabarUsuario_Click(object sender, EventArgs e)
        {
            var usuario = txtNombreUsuario.Text.ToString();
            var clave = txtClave.Text.ToString();
            var claver = txtClaveRepeat.Text.ToString();
            var correo = txtEmail.Text.ToString();
            var cargo = ((TipoUsuario)cmbNivelUsuario.SelectedValue).id;

            //validacion

            if (usuario == "" || usuario == null)
            {
                errorUsuario("Ingrese nombre de usuario");
                return;

            }
            else if (usuario.Length < 6)
            {

                errorUsuario("Tamaño mínimo 6 caracteres");
                return;

            }
            else if (usuariounico(usuario))
            {
                errorUsuario("Usuario ya existe");
                return;

            }
            else if (correo == "" || correo == null)
            {
                erroremail("Ingrese el Email");
                return;

            }
            else if (!ValidaCorreo(correo))
            {
                erroremail("Email Incorrecto");
                return;

            }
            else if (emailunico(correo))
            {

                erroremail("Email ya registrado");
                return;

            }
            else if (clave == "" || clave == null)
            {
                errorclave("Ingrese la clave");
                return;

            }
            else if (clave.Length < 6)
            {
                errorclave("Mínimo 6 caracteres");
                return;

            }
            else if (clave != claver)
            {
                errorclave("Clave no coinciden");
                return;
            }
            else if (cargo <= 0)
            {
                errorcargo();
                return;
            }


            if (accion == 1)
            {
                managerUsuario.editUsuario(idUsuario, usuario, clave, correo, cargo);
                lista_usuarios.Clear();
                lista_usuarios = managerUsuario.getListaUsuarios();
            }
            else
            {
                managerUsuario.insertUsuario(usuario, clave, correo, cargo);
                lista_usuarios.Clear();
                lista_usuarios = managerUsuario.getListaUsuarios();
            }

            resetcontroles();




        }

        private void errorUsuario(string msj)
        {
            txtNombreUsuario.BorderColor = Color.Red;
            txtNombreUsuario.PlaceholderForeColor = Color.Red;
            txtNombreUsuario.PlaceholderText = msj;
            txtNombreUsuario.Text = "";
            txtNombreUsuario.Focus();
        }

        private void erroremail(string msj)
        {
            txtEmail.BorderColor = Color.Red;
            txtEmail.PlaceholderForeColor = Color.Red;
            txtEmail.PlaceholderText = msj;
            txtEmail.Text = "";
            txtEmail.Focus();
        }

        private void errorclave(string msj)
        {
            txtClave.BorderColor = Color.Red;
            txtClave.PlaceholderForeColor = Color.Red;
            txtClave.PlaceholderText = msj;
            txtClave.Text = "";
            txtClave.Focus();

            txtClaveRepeat.BorderColor = Color.Red;
            txtClaveRepeat.PlaceholderForeColor = Color.Red;
            txtClaveRepeat.PlaceholderText = msj;
            txtClaveRepeat.Text = "";
        }

        private void errorcargo()
        {
            cmbNivelUsuario.BorderColor = Color.Red;
            txtNombreUsuario.Focus();
        }

        private bool usuariounico(string usuario)
        {
            bool existe = false;

            if (accion == 0)
            {
                existe = lista_usuarios.Any(existe => existe.nombre == usuario);
            }
            else
            {
                existe = lista_usuarios.Any(existe => existe.nombre == usuario && usuario != usuariooriginal);
            }


            return existe;

        }

        private bool emailunico(string email)
        {
            bool existe = false;

            if (accion == 0)
            {
                existe = lista_usuarios.Any(existe => existe.correo == email);
            }
            else
            {
                existe = lista_usuarios.Any(existe => existe.correo == email && email != emailoriginal);
            }


            return existe;

        }

        private void getInitialData()
        {

            this.lista_cargo = managerTipoUsuario.getTipoUsuario();
            this.lista_usuarios = managerUsuario.getListaUsuarios();


        }

        private void loadCargoUsuario(int a, int rol)
        {

            this.cmbNivelUsuario.DataSource = this.lista_cargo;
            this.cmbNivelUsuario.DisplayMember = "nombre";


            if (a == 1)
            {
                Usuario item = lista_usuarios.Find(item => item.idTipo == rol);
                var nombre_rol = item.nombre;
                int indice = cmbNivelUsuario.FindStringExact(nombre_rol);

                if (indice >= 0)
                {
                    cmbNivelUsuario.SelectedIndex = indice;
                }
            }
            else
            {
                this.cmbNivelUsuario.SelectedIndex = -1;
            }

        }

        private void resetcontroles()
        {

            this.cmbNivelUsuario.SelectedIndex = 0;
            this.txtNombreUsuario.Text = string.Empty;
            this.txtEmail.Text = string.Empty;
            this.txtClave.Text = string.Empty;
            this.txtClaveRepeat.Text = string.Empty;


            this.cmbNivelUsuario.BorderColor = Color.FromArgb(32, 32, 32);
            this.txtNombreUsuario.BorderColor = Color.FromArgb(32, 32, 32);
            this.txtEmail.BorderColor = Color.FromArgb(32, 32, 32);
            this.txtClave.BorderColor = Color.FromArgb(32, 32, 32);
            this.txtClaveRepeat.BorderColor = Color.FromArgb(32, 32, 32);

            listener.RecargarGridListaUsuarios();
        }

        private void guna2TileButton1_Click(object sender, EventArgs e)
        {
            resetcontroles();
        }



        public bool ValidaCorreo(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            try
            {
                // Use the built-in .NET regular expression for email validation
                var regex = new Regex(@"^([\w\.\-]+)@([\w\-]+)((\.(\w){2,3})+)$");
                return regex.IsMatch(email);
            }
            catch (RegexMatchTimeoutException)
            {
                return false;
            }
        }

    }
}
