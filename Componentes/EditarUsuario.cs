using PTZManagement.Clases;
using PTZManagement.ControladoresDB;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace PTZManagement.Componentes
{
    public partial class EditarUsuario : Form
    {
        List<TipoUsuario> lista_cargo = new List<TipoUsuario>();
        List<Usuario> lista_usuarios = new List<Usuario>();
        DBUsuario managerUsuario = new DBUsuario();
        DBUsuario managerTipoUsuario = new DBUsuario();
        Int32 Id;
        public EditarUsuario(Main principal, int id)
        {
            InitializeComponent();
            getInitialData(id);
        }
        public delegate void UpdateDelagate(Object sender, UpdateEventArgs e);
        public event UpdateDelagate UpdateEventHandle;

        public class UpdateEventArgs : EventArgs
        {
            public string Data { get; set; }
        }

        protected void Editar()
        {
            UpdateEventArgs args = new UpdateEventArgs();
            UpdateEventHandle.Invoke(this, args);
        }

        private void buttonGuardar_Click(object sender, EventArgs e)
        {
            var nombreUsuario = textBoxNombreUsuario.Text.ToString();
            var contrasenaUsuario = textBoxContrasenaUsuario.Text.ToString();
            var contrasenaUsuario2 = textBoxContrasenaUsuario2.Text.ToString();
            var correo = textBoxCorreoUsuario.Text.ToString();
            var cargo = Convert.ToInt32(comboBoxTipoUsuario.SelectedValue);

            if (ValidaCorreo(correo) && (contrasenaUsuario == contrasenaUsuario2) && (nombreUsuario != "" || nombreUsuario != null) && cargo != 0)
            {
                managerUsuario.editUsuario(Id, nombreUsuario, contrasenaUsuario, correo, cargo);
                MessageBox.Show("Se ha editado correctamente");
                Editar();
                this.Hide();
            }
            else
            {
                if (nombreUsuario == "" || nombreUsuario == null)
                {
                    MessageBox.Show("Por favor ingrese un nombre de usuario válido");
                }
                else
                {
                    if (contrasenaUsuario != contrasenaUsuario2)
                    {
                        MessageBox.Show("Las contraseñas no coinciden, intente nuevamente");
                    }
                    else
                    {
                        if (!ValidaCorreo(correo))
                        {
                            MessageBox.Show("La dirección de correo no es válida");
                        }
                        else
                        {
                            if (cargo == 0)
                            {
                                MessageBox.Show("Por favor seleccione un cargo al usuario");
                            }
                        }

                    }

                }


            }
        }
        private void getInitialData(int id)
        {
            this.lista_cargo = managerTipoUsuario.getTipoUsuario();
            Id = id;
            Usuario usuario = managerUsuario.selectUsuario(id);
            textBoxNombreUsuario.Text = usuario.nombre;
            textBoxContrasenaUsuario.Text = usuario.contrasena;
            textBoxContrasenaUsuario2.Text = usuario.contrasena;
            textBoxCorreoUsuario.Text = usuario.correo;
            loadCargoUsuario(usuario.idTipo);
        }


        private void loadCargoUsuario(int idTipo)
        {
            this.comboBoxTipoUsuario.DataSource = this.lista_cargo;
            this.comboBoxTipoUsuario.DisplayMember = "descripcion";
            this.comboBoxTipoUsuario.ValueMember = "id";
            this.comboBoxTipoUsuario.SelectedIndex = (idTipo - 1);
        }

        private static bool ValidaCorreo(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
            }
            catch
            {
                return false;
            }
            return true;
        }
    }
}
