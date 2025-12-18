using PTZManagement.Clases;
using PTZManagement.ControladoresDB;
using PTZManagement.Interfaces;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace PTZManagement.CustomUserControls
{
    internal partial class EditNVR : UserControl
    {
        List<Nvr> lista_nvr = new List<Nvr>();
        DBNVR managerNVR = new DBNVR();

        public InterfaceNVRCrud listener;
        string iporiginal;
        string nomOriginal;
        int idNVR;


        public EditNVR(int id)
        {
            InitializeComponent();
            carga_inicial(id);
            idNVR = id;

            txtIPNVR.Validating += new CancelEventHandler(txtIPNVR_Validating);

        }

        private void buttonGuardar_Click(object sender, EventArgs e)
        {

            var nombreNVR = txtNombreNVR.Text.Trim().ToString();
            var ipNVR = txtIPNVR.Text.Trim().ToString();
            var nombreUsuario = txtUsuarioNVR.Text.Trim().ToString();
            var contrasenaUsuario = txtPasswordNVR.Text.Trim().ToString();
            var repitContrasena = txtRepitPasswordNVR.Text.Trim().ToString();



            //validar campos
            if (nombreNVR == "" || nombreNVR == null)
            {
                txtNombreNVR.BorderColor = Color.Red;
                txtNombreNVR.PlaceholderForeColor = Color.Red;
                txtNombreNVR.PlaceholderText = "Nombre NVR";
                txtNombreNVR.Focus();
                return;
            }
            else if (NombreExiste(nombreNVR) && nomOriginal != nombreNVR)
            {
                txtNombreNVR.Text = string.Empty;
                txtNombreNVR.BorderColor = Color.Red;
                txtNombreNVR.PlaceholderForeColor = Color.Red;
                txtNombreNVR.PlaceholderText = "Nombre NVR ya existe";
                txtNombreNVR.Focus();
                return;
            }
            else if (IPExiste(ipNVR) && ipNVR != iporiginal)
            {
                txtIPNVR.BorderColor = Color.Red;
                txtIPNVR.Text = string.Empty; ;
                txtIPNVR.PlaceholderForeColor = Color.Red;
                txtIPNVR.PlaceholderText = "Dirección IP ya existe";
                txtIPNVR.Focus();
                return;
            }
            else if (nombreUsuario == "" || nombreUsuario == null)
            {
                txtUsuarioNVR.BorderColor = Color.Red;
                txtUsuarioNVR.Text = string.Empty;
                txtUsuarioNVR.PlaceholderForeColor = Color.Red;
                txtUsuarioNVR.PlaceholderText = "Nombre de Usuario";
                txtUsuarioNVR.Focus();
                return;
            }
            else if (contrasenaUsuario == "" || contrasenaUsuario == null || contrasenaUsuario != repitContrasena)
            {
                txtPasswordNVR.BorderColor = Color.Red;
                txtPasswordNVR.Text = string.Empty;
                txtPasswordNVR.PlaceholderForeColor = Color.Red;
                txtPasswordNVR.PlaceholderText = "Error Contraseña";
                txtPasswordNVR.Focus();

                txtRepitPasswordNVR.BorderColor = Color.Red;
                txtRepitPasswordNVR.Text = string.Empty;
                txtRepitPasswordNVR.PlaceholderForeColor = Color.Red;
                txtRepitPasswordNVR.PlaceholderText = "Repetir Contraseña";
                return;

            }


            var cantCanal = Convert.ToInt32(textBoxCanal.Text);
            managerNVR.updateNVR(idNVR, nombreNVR, nombreUsuario, contrasenaUsuario, ipNVR, cantCanal);

            resetcontroles();


        }

        private void carga_inicial(int idnvr)
        {
            Nvr dataNVR = managerNVR.selectNVR(idnvr);

            txtNombreNVR.Text = dataNVR.nombre;
            txtUsuarioNVR.Text = dataNVR.usuario;
            txtPasswordNVR.Text = dataNVR.password;
            txtRepitPasswordNVR.Text = dataNVR.password;
            txtIPNVR.Text = dataNVR.ip;
            textBoxCanal.Minimum = 4;
            textBoxCanal.Maximum = dataNVR.canales;
            textBoxCanal.Value = dataNVR.canales;


            iporiginal = dataNVR.ip;
            nomOriginal = dataNVR.nombre;

        }


        private bool NombreExiste(string nom)
        {
            lista_nvr.Clear();
            lista_nvr = managerNVR.getNvrs();
            bool item = lista_nvr.Any(item => item.nombre == nom);
            return item;

        }


        private void resetcontroles()
        {

            this.textBoxCanal.Value = 4;
            this.txtNombreNVR.Text = string.Empty;
            this.txtIPNVR.Text = string.Empty;
            this.txtUsuarioNVR.Text = string.Empty;
            this.txtPasswordNVR.Text = string.Empty;
            this.txtRepitPasswordNVR.Text = string.Empty;

            this.textBoxCanal.BorderColor = Color.FromArgb(32, 32, 32);
            this.txtNombreNVR.BorderColor = Color.FromArgb(32, 32, 32);
            this.txtUsuarioNVR.BorderColor = Color.FromArgb(32, 32, 32);
            this.txtIPNVR.BorderColor = Color.FromArgb(32, 32, 32);
            this.txtPasswordNVR.BorderColor = Color.FromArgb(32, 32, 32);
            this.txtRepitPasswordNVR.BorderColor = Color.FromArgb(32, 32, 32);


            listener.RecargarGridListaNVR();

        }

        private bool IPExiste(string ip)
        {
            lista_nvr.Clear();
            lista_nvr = managerNVR.getNvrs();
            bool item = lista_nvr.Any(item => item.ip == ip);
            return item;

        }



        private void guna2ImageButton1_Click(object sender, EventArgs e)
        {
            resetcontroles();
        }

        private void txtNombreNVR_TextChanged(object sender, EventArgs e)
        {
            this.txtNombreNVR.BorderColor = Color.FromArgb(32, 32, 32);
            txtNombreNVR.PlaceholderForeColor = Color.FromArgb(120, 120, 120);
            txtNombreNVR.PlaceholderText = string.Empty;
        }

        private void txtIPNVR_TextChanged(object sender, EventArgs e)
        {
            txtIPNVR.BorderColor = Color.FromArgb(32, 32, 32);
            txtIPNVR.PlaceholderForeColor = Color.FromArgb(120, 120, 120);
            txtIPNVR.PlaceholderText = string.Empty;
        }

        private void txtUsuarioNVR_TextChanged(object sender, EventArgs e)
        {
            txtUsuarioNVR.BorderColor = Color.FromArgb(32, 32, 32);
            txtUsuarioNVR.PlaceholderForeColor = Color.FromArgb(120, 120, 120);
            txtUsuarioNVR.PlaceholderText = string.Empty;
        }

        private void txtPasswordNVR_TextChanged(object sender, EventArgs e)
        {
            txtPasswordNVR.BorderColor = Color.FromArgb(32, 32, 32);
            txtPasswordNVR.PlaceholderForeColor = Color.FromArgb(120, 120, 120);
            txtPasswordNVR.PlaceholderText = string.Empty;
        }

        private void txtRepitPasswordNVR_TextChanged(object sender, EventArgs e)
        {
            txtRepitPasswordNVR.BorderColor = Color.FromArgb(32, 32, 32);
            txtRepitPasswordNVR.PlaceholderForeColor = Color.FromArgb(120, 120, 120);
            txtRepitPasswordNVR.PlaceholderText = string.Empty;
        }

        private void txtIPNVR_Validating(object sender, CancelEventArgs e)
        {
            if (!ValidarDireccionIP(txtIPNVR.Text))
            {

                txtIPNVR.BorderColor = Color.Red;
                txtIPNVR.Text = string.Empty; ;
                txtIPNVR.PlaceholderForeColor = Color.Red;
                txtIPNVR.PlaceholderText = "Dirección IP inválida";
                txtIPNVR.Focus();
            }
        }

        public bool ValidarDireccionIP(string direccionIP)
        {
            // Separar los componentes de la dirección IP en un array
            string[] componentesIP = direccionIP.Split('.');

            // Verificar si hay exactamente cuatro componentes
            if (componentesIP.Length != 4)
            {
                return false;
            }

            // Verificar que cada componente es un número válido (entre 0 y 255)
            foreach (string componente in componentesIP)
            {
                if (!byte.TryParse(componente, out byte numero))
                {
                    return false;
                }
                if (numero < 0 || numero > 255)
                {
                    return false;
                }
            }

            // Si pasó todas las validaciones, la dirección IP es válida
            return true;
        }

        private void guna2GroupBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
