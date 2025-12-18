using PTZManagement.Clases;
using PTZManagement.ControladoresDB;
using PTZManagement.Interfaces;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace PTZManagement.CustomUserControls
{
    internal partial class NuevaCamara : UserControl
    {


        //List<Camara> lista_camaras = new List<Camara>();
        List<Nvr> lista_nvr = new List<Nvr>();
        List<Camara> lista_camaras = new List<Camara>();
        //List<int> lista_canales = new List<int>();
        List<Subcategoria> lista_jaulas = new List<Subcategoria>();
        List<Categoria> lista_lineas = new List<Categoria>();
        List<Osd> lista_osds = new List<Osd>();
        DBCamara managerCamaras = new DBCamara();
        DBOsd managerOsd = new DBOsd();
        DBNVR managerNVR = new DBNVR();

        public InterfaceCamarasCrud listener;


        public NuevaCamara()
        {
            InitializeComponent();
            carga_incial();
        }

        public void carga_incial()
        {
            //cargamos elementos combos y numberupdown
            lista_nvr.Clear();
            lista_camaras.Clear();

            this.lista_nvr = managerNVR.getNvrs();
            this.lista_camaras = managerCamaras.getCamaras();

            this.checkBoxNVR.Enabled = true;
            this.checkBoxNVR.Checked = false;

            //ComboNVR

            this.comboBoxNVR.DataSource = this.lista_nvr;
            this.comboBoxNVR.DisplayMember = "nombre";
            this.comboBoxNVR.Enabled = false;

            //ComboTipoCam

            this.comboTipoCamara.Items.Add("PTZ");
            this.comboTipoCamara.Items.Add("Normal");

            ////numberCanal
            //this.textBoxCanal.Value = 1;
            //this.textBoxCanal.Enabled = false;

            //this.textBoxNombreUsuario.Text = "";
            //this.textBoxContrasenaCamara.Text = "";
            //this.textBoxIPCamara.Text = "";

            //this.textBoxNombreUsuario.Enabled = false;
            //this.textBoxContrasenaCamara.Enabled = false;
            //this.textBoxIPCamara.Enabled = false;


            ////se carga controles por default

            //this.checkBoxNVR.Checked = true;
            //this.comboBoxNVR.Enabled = true;
            //this.textBoxCanal.Enabled = true;

            //this.textBoxCanal.Value = 1;

        }




        private void buttonGuardar_Click(object sender, EventArgs e)
        {
            verificar();
        }

        private void verificar()
        {
            var nombreCamara = textBoxNombreCamara.Text.ToString();
            var nombreUsuario = textBoxNombreUsuario.Text.ToString();
            var contrasenaUsuario = textBoxContrasenaCamara.Text.ToString();
            var ipCamara = textBoxIPCamara.Text.ToString();
            var tipoCamara = (comboTipoCamara.SelectedIndex + 1);
            Boolean auto = guna2ToggleSwitch1.Checked;
            if (checkBoxNVR.Checked)
            {
                //validar nombre camara
                var nvr = ((Nvr)comboBoxNVR.SelectedItem).id;
                int canal = (int)textBoxCanal.Value;

                if (nombreCamara == "" || nombreCamara == null)
                {
                    textBoxNombreCamara.BorderColor = Color.Red;
                    textBoxNombreCamara.Focus();
                    textBoxNombreCamara.PlaceholderForeColor = Color.Red;
                    textBoxNombreCamara.PlaceholderText = "Nombre de la cámara";

                    return;

                }
                else if (checkCanal(canal, nvr) || canal == 0)
                {

                    textBoxCanal.BorderColor = Color.Red;
                    textBoxCanal.Focus();
                    return;


                }
                int automove = 0;
                if (auto)
                {
                    automove = 1;
                }
                Grabar(nombreCamara, "", "", "", tipoCamara, nvr, canal, automove);
            }
            else
            {

                if (nombreCamara == "" || nombreCamara == null)
                {
                    textBoxNombreCamara.BackColor = Color.Red;
                    textBoxNombreCamara.Focus();
                    textBoxNombreCamara.PlaceholderForeColor = Color.Red;
                    textBoxNombreCamara.PlaceholderText = "Nombre de la cámara";
                    return;
                }
                else if (nombreUsuario == "" || nombreUsuario == null)
                {
                    textBoxNombreUsuario.BackColor = Color.Red;
                    textBoxNombreUsuario.Focus();
                    textBoxNombreUsuario.PlaceholderForeColor = Color.Red;
                    textBoxNombreUsuario.PlaceholderText = "Nombre de Usuario";
                    return;
                }
                else if (contrasenaUsuario == "")
                {
                    textBoxContrasenaCamara.BackColor = Color.Red;
                    textBoxContrasenaCamara.Focus();
                    textBoxContrasenaCamara.PlaceholderForeColor = Color.Red;
                    textBoxContrasenaCamara.PlaceholderText = "Contraseña";
                    return;
                }
                else if (!ValidaIP(ipCamara) || checkIP(ipCamara))
                {
                    textBoxIPCamara.BackColor = Color.Red;
                    textBoxIPCamara.Focus();
                    textBoxIPCamara.PlaceholderForeColor = Color.Red;
                    textBoxIPCamara.PlaceholderText = "Rirección IP";
                    return;
                }
                else if (tipoCamara == 0)
                {
                    comboTipoCamara.BackColor = Color.Red;
                    comboTipoCamara.Focus();
                    return;
                }
                int automove = 0;
                if (auto)
                {
                    automove = 1;
                }
                Grabar(nombreCamara, nombreUsuario, contrasenaUsuario, ipCamara, tipoCamara, 0, 0, automove);
            }
        }

        private bool checkCanal(int canal, int idnvr)
        {
            bool existe = lista_camaras.Any(item => item.idnvr == idnvr && item.canal == canal);
            return existe;
        }

        private bool checkIP(string ip)
        {
            bool existe = lista_camaras.Any(item => item.ip == ip);
            return existe;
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

        private void Grabar(string nomcam, string nomuser, string passuser, string ipcam, int tipocam, int idnvr, int ch, int auto)
        {
            managerCamaras.insertCamara(nomcam, nomuser, passuser, ipcam, tipocam, idnvr, ch, auto);
            var ultimaCamara = managerCamaras.getLastCamara();
            for (int i = 0; i < 5; i++)
            {
                if (i == 0)
                {
                    managerOsd.insertOsd(ultimaCamara.nombre, ultimaCamara.id, false, 0, 0);
                }
                else
                {
                    managerOsd.insertOsd(" ", ultimaCamara.id, false, 0, 0);
                }
            }

            resetcontroles();

        }

        private void resetcontroles()
        {
            this.checkBoxNVR.Checked = true;
            this.comboBoxNVR.SelectedIndex = 0;
            this.comboTipoCamara.SelectedIndex = 0;
            this.textBoxCanal.Value = 1;
            this.textBoxNombreCamara.Text = string.Empty;
            this.textBoxContrasenaCamara.Text = string.Empty;
            this.textBoxIPCamara.Text = string.Empty;
            this.textBoxNombreUsuario.Text = string.Empty;


            this.comboBoxNVR.BorderColor = Color.FromArgb(32, 32, 32);
            this.comboTipoCamara.BorderColor = Color.FromArgb(32, 32, 32);
            this.textBoxCanal.BorderColor = Color.FromArgb(32, 32, 32);
            this.textBoxNombreCamara.BorderColor = Color.FromArgb(32, 32, 32);
            this.textBoxContrasenaCamara.BorderColor = Color.FromArgb(32, 32, 32);
            this.textBoxIPCamara.BorderColor = Color.FromArgb(32, 32, 32);
            this.textBoxNombreUsuario.BorderColor = Color.FromArgb(32, 32, 32);

            textBoxNombreUsuario.Enabled = false;
            textBoxContrasenaCamara.Enabled = false;
            textBoxIPCamara.Enabled = false;

            listener.RecargarGridListaCamaras();
        }

        private void checkBoxNVR_CheckedChanged_1(object sender, EventArgs e)
        {
            if (checkBoxNVR.Checked)
            {
                comboBoxNVR.Enabled = true;
                textBoxCanal.Enabled = true;

                textBoxNombreUsuario.Enabled = false;
                textBoxContrasenaCamara.Enabled = false;
                textBoxIPCamara.Enabled = false;
            }
            else
            {
                comboBoxNVR.Enabled = false;
                textBoxCanal.Enabled = false;

                textBoxNombreUsuario.Enabled = true;
                textBoxContrasenaCamara.Enabled = true;
                textBoxIPCamara.Enabled = true;

            }
        }

        private void guna2ImageButton1_Click(object sender, EventArgs e)
        {
            resetcontroles();
        }

        private void comboBoxNVR_SelectionChangeCommitted(object sender, EventArgs e)
        {

            int idNvr = ((Nvr)comboBoxNVR.SelectedItem).id;

            Nvr nvr1 = this.lista_nvr.Find(item => item.id == idNvr);

            textBoxCanal.Maximum = nvr1.canales;

        }

        private void buttonGuardar_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                verificar();
            }
            if (e.KeyCode == Keys.Escape)
            {
                resetcontroles();
            }
        }

        private void guna2GroupBox1_Click(object sender, EventArgs e)
        {

        }
    }


}
