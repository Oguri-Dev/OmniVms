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
    internal partial class EditCamara : UserControl
    {


        List<Nvr> lista_nvr = new List<Nvr>();
        List<Camara> lista_camaras = new List<Camara>();

        List<Subcategoria> lista_jaulas = new List<Subcategoria>();
        List<Categoria> lista_lineas = new List<Categoria>();
        List<Osd> lista_osds = new List<Osd>();
        DBCamara managerCamaras = new DBCamara();
        DBOsd managerOsd = new DBOsd();
        DBNVR managerNVR = new DBNVR();

        public InterfaceCamarasCrud listener;

        public int idcamara;
        int Ecanal;
        public EditCamara(int i)
        {
            InitializeComponent();
            cargardata(i);

        }



        private void cargardata(int idcam)
        {
            idcamara = idcam;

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

            //numberCanal
            this.textBoxCanal.Value = 1;
            this.textBoxCanal.Enabled = false;

            this.textBoxNombreUsuario.Text = "";
            this.textBoxContrasenaCamara.Text = "";
            this.textBoxIPCamara.Text = "";

            this.textBoxNombreUsuario.Enabled = false;
            this.textBoxContrasenaCamara.Enabled = false;
            this.textBoxIPCamara.Enabled = false;


            //Verifico tipo dispsitivo : Camara en NVR o Camara Directa
            Camara itemCamara = lista_camaras.Find(itemCamara => itemCamara.id == idcam);
            if (itemCamara.idnvr != 0)
            {
                int indice = 0;
                this.checkBoxNVR.Checked = true;
                this.comboBoxNVR.Enabled = true;
                this.textBoxCanal.Enabled = true;

                Nvr item = lista_nvr.Find(item => item.id == itemCamara.idnvr);
                if (item != null)
                {
                    var nombre_nvr = item.nombre;
                    indice = comboBoxNVR.FindStringExact(nombre_nvr);
                }


                if (indice >= 0)
                {
                    comboBoxNVR.SelectedIndex = indice;
                }


                comboTipoCamara.SelectedIndex = itemCamara.tipo - 1;

                this.textBoxNombreCamara.Text = itemCamara.nombre;

            }
            else
            {
                this.textBoxNombreUsuario.Enabled = true;
                this.textBoxContrasenaCamara.Enabled = true;
                this.textBoxIPCamara.Enabled = true;

                comboTipoCamara.SelectedIndex = itemCamara.tipo - 1;

                this.textBoxNombreCamara.Text = itemCamara.nombre;
                this.textBoxNombreUsuario.Text = itemCamara.usuario;
                this.textBoxContrasenaCamara.Text = itemCamara.password;
                this.textBoxIPCamara.Text = itemCamara.ip;

            }

            this.textBoxCanal.Value = itemCamara.canal;
            Ecanal = itemCamara.canal;
            if (itemCamara.auto == 1)
            {
                this.guna2ToggleSwitch1.Checked = true;
            }
            else
            {
                this.guna2ToggleSwitch1.Checked = false;
            }
        }




        private void buttonGuardar_Click(object sender, EventArgs e)
        {
            grabar();
        }


        private bool checkCanal(int c, int n)
        {
            int canalnuevo = (int)textBoxCanal.Value;
            bool existe = lista_camaras.Any(item => item.idnvr == n && item.canal == c && canalnuevo != Ecanal);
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

        private void Editar(int idcam, string nomcam, string nomuser, string passuser, string ipcam, int tipocam, int idnvr, int ch, int auto)
        {
            managerCamaras.editCamara(idcam, nomcam, nomuser, passuser, ipcam, tipocam, idnvr, ch, auto);
            resetcontroles();
        }

        private void grabar()
        {
            var nombreCamara = textBoxNombreCamara.Text.ToString();
            var nombreUsuario = textBoxNombreUsuario.Text.ToString();
            var contrasenaUsuario = textBoxContrasenaCamara.Text.ToString();
            var ipCamara = textBoxIPCamara.Text.ToString();
            var tipoCamara = (comboTipoCamara.SelectedIndex + 1);
            int canal = (int)textBoxCanal.Value;
            Boolean auto = guna2ToggleSwitch1.Checked;

            if (checkBoxNVR.Checked)
            {
                //validar nombre camara
                var nvr = ((Nvr)comboBoxNVR.SelectedItem).id;
                if (nombreCamara == "" || nombreCamara == null)
                {
                    textBoxNombreCamara.BorderColor = Color.Red;
                    textBoxNombreCamara.Focus();
                    textBoxNombreCamara.PlaceholderForeColor = Color.Red;
                    textBoxNombreCamara.PlaceholderText = "Nombre de la cámara";
                    return;
                }
                else if (this.Ecanal != canal)
                {
                    if (checkCanal(canal, nvr))
                    {
                        textBoxCanal.BorderColor = Color.Red;
                        textBoxCanal.Focus();
                        return;
                    }
                }
                else if (canal == 0)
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
                Editar(idcamara, nombreCamara, "", "", "", tipoCamara, nvr, canal, automove);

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
                Editar(idcamara, nombreCamara, nombreUsuario, contrasenaUsuario, ipCamara, tipoCamara, 0, 0, automove);
            }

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
            listener.RecargarGridListaCamaras();

        }

        private void checkBoxNVR_CheckedChanged_1(object sender, EventArgs e)
        {

        }

        private void guna2ImageButton1_Click_1(object sender, EventArgs e)
        {
            resetcontroles();
        }

        private void comboBoxNVR_SelectionChangeCommitted(object sender, EventArgs e)
        {
            int idNvr = ((Nvr)comboBoxNVR.SelectedItem).id;
            Nvr nvr1 = this.lista_nvr.Find(item => item.id == idNvr);
            if (nvr1 != null)
            {
                textBoxCanal.Maximum = nvr1.canales;
            }



        }

        private void checkBoxNVR_MouseClick(object sender, MouseEventArgs e)
        {
            if (checkBoxNVR.Checked)
            {
                comboBoxNVR.Enabled = true;
                textBoxCanal.Enabled = true;

                textBoxNombreUsuario.Enabled = false;
                textBoxNombreUsuario.Text = string.Empty;
                textBoxContrasenaCamara.Enabled = false;
                textBoxContrasenaCamara.Text = string.Empty;
                textBoxIPCamara.Enabled = false;
                textBoxIPCamara.Text = string.Empty;


            }
            else
            {
                comboBoxNVR.Enabled = false;
                textBoxCanal.Enabled = false;

                textBoxNombreUsuario.Enabled = true;
                textBoxContrasenaCamara.Enabled = true;
                textBoxIPCamara.Enabled = true;
                textBoxCanal.Value = 1;


            }
        }

        private void EditCamara_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                grabar();
            }
            if (e.KeyCode == Keys.Escape)
            {
                resetcontroles();
            }
        }
    }


}
