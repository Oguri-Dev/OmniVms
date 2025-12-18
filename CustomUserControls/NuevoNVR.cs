using PTZManagement.Clases;
using PTZManagement.ControladoresDB;
using PTZManagement.Interfaces;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Windows.Forms;

namespace PTZManagement.CustomUserControls
{


    internal partial class NuevoNVR : UserControl
    {

        List<Nvr> lista_nvr = new List<Nvr>();
        DBNVR managerNVRs = new DBNVR();
        public InterfaceNVRCrud listener;


        public NuevoNVR()
        {
            InitializeComponent();

            loadListaNVR();

            txtIPNVR.Validating += new CancelEventHandler(txtIPNVR_Validated);
        }

        private void loadListaNVR()
        {
            this.lista_nvr = managerNVRs.getNvrs();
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


        private static bool ValidaIP(string sIP)
        {
            if (String.IsNullOrWhiteSpace(sIP))
            {
                return false;
            }

            string[] splitValues = sIP.Split('.');
            if (splitValues.Length != 4)
            {
                return false;
            }

            byte tempForParsing;

            return splitValues.All(r => byte.TryParse(r, out tempForParsing));
        }

        private void guna2ImageButton1_Click(object sender, EventArgs e)
        {
            resetcontroles();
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
            else if (NombreExiste(nombreNVR))
            {
                txtNombreNVR.BorderColor = Color.Red;
                txtNombreNVR.Text = string.Empty;
                txtNombreNVR.PlaceholderForeColor = Color.Red;
                txtNombreNVR.PlaceholderText = "Nombre NVR";
                txtNombreNVR.Focus();
                return;
            }
            else if (IPExiste(ipNVR))
            {
                txtIPNVR.BorderColor = Color.Red;
                txtIPNVR.Text = string.Empty; ;
                txtIPNVR.PlaceholderForeColor = Color.Red;
                txtIPNVR.PlaceholderText = "Dirección IP ya existe";
                txtIPNVR.Focus();
                return;
            }
            else if (!ValidarDireccionIP(txtIPNVR.Text))
            {
                txtIPNVR.BorderColor = Color.Red;
                txtIPNVR.Text = string.Empty; ;
                txtIPNVR.PlaceholderForeColor = Color.Red;
                txtIPNVR.PlaceholderText = "Dirección IP inválida";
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


            var cantCanal = (int)textBoxCanal.Value;

            managerNVRs.insertNVR(nombreNVR, nombreUsuario, contrasenaUsuario, ipNVR, cantCanal);
            resetcontroles();


        }


        private bool IPExiste(string ip)
        {

            bool item = lista_nvr.Any(item => item.ip == ip);
            return item;

        }

        private bool NombreExiste(string nom)
        {

            bool item = lista_nvr.Any(item => item.nombre == nom);
            return item;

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

        private void txtIPNVR_Validated(object sender, EventArgs e)
        {
            if (!ValidarDireccionIP(txtIPNVR.Text))
            {
                txtIPNVR.BorderColor = Color.Red;
                txtIPNVR.Text = string.Empty; ;
                txtIPNVR.PlaceholderForeColor = Color.Red;
                txtIPNVR.PlaceholderText = "Dirección IP inválida";
                txtIPNVR.Focus();
                return;
            }
        }


        public bool ValidarDireccionIP(string direccionIP)
        {
            IPAddress ip;
            bool esValida = IPAddress.TryParse(direccionIP, out ip);
            return esValida;
        }
    }
}
