using PTZManagement.Clases;
using PTZManagement.ControladoresDB;
using PTZManagement.Interfaces;
using System;
using System.Drawing;
using System.Management;
using System.Windows.Forms;

namespace PTZManagement.CustomUserControls
{
    internal partial class CrudCentro : UserControl
    {
        public InterfaceCentro listener;

        Centro centro = new Centro();
        DBCentro manager = new DBCentro();
        public int tipoUsuario = 0;
        public CrudCentro()
        {
            InitializeComponent();

        }

        internal void loadData()
        {
            centro = manager.getCentro();

            this.txtNombreCentro.Text = centro.nombre;
            this.cmbTamJaulas.SelectedIndex = centro.tamaniojaula - 1;
            this.cmbCamJaulas.SelectedIndex = centro.camarasporjaula - 1;
            this.textFecha.Value = centro.fechaapertura;
            this.txtJefeCentro.Text = centro.jefecentro;
            this.txtUbicacion.Text = centro.ubicacion;
            this.txtFono.Text = centro.fono;
            this.txtemail.Text = centro.email;
            this.txtNombreMod100.Text = centro.modulo1;
            this.LineasMod100.Value = centro.lineasmodulo1;
            this.JaulasMod100.Value = centro.jaulasmodulos1;
            this.txtNombreMod200.Text = centro.modulo2;
            this.LineasMod200.Value = centro.lineasmodulo2;
            this.JaulasMod200.Value = centro.jaulasmodulos2;
            this.txtLogo.Text = centro.logo;

            String seriadb = centro.serial;

            String serialPC = "";

            string query = "SELECT * FROM Win32_Processor";
            ManagementObjectSearcher searcher = new ManagementObjectSearcher(query);
            ManagementObjectCollection collection = searcher.Get();
            foreach (ManagementObject obj in collection)
            {
                serialPC = obj["ProcessorId"].ToString();
                break;
            }


            if (tipoUsuario == 1)
            {
                this.pnlSerial.Visible = true;
                this.lblSerial.Text = serialPC;

                if (seriadb != "")
                {
                    this.txtNumeroSerie.Text = seriadb;
                }

            }


            //cargar logo

            try
            {
                Image imagen = Image.FromFile(centro.logo);
                this.pictureBox1.Image = imagen;
            }
            catch (Exception)
            {
                Image imagen = Image.FromFile("images\\logos\\logo_omni.png");
                this.pictureBox1.Image = imagen;

            }



            deshabilitarcontroles();
            this.panel1.Visible = false;
            this.button1.Text = "Actualizar";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (this.button2.Visible)
            {
                UpdateCentro();
                deshabilitarcontroles();
                this.panel1.Visible = false;
                this.button1.Text = "Actualizar";
            }
            else
            {
                habilitarcontroles();
                this.panel1.Visible = true;
                this.button1.Text = "Guardar";
            }
        }

        private void UpdateCentro()
        {


            centro.nombre = this.txtNombreCentro.Text;
            centro.tamaniojaula = Convert.ToInt32(cmbTamJaulas.SelectedIndex + 1);
            centro.camarasporjaula = Convert.ToInt32(cmbCamJaulas.SelectedIndex + 1);
            centro.fechaapertura = textFecha.Value;

            centro.jefecentro = this.txtJefeCentro.Text;
            centro.ubicacion = this.txtUbicacion.Text;
            centro.fono = this.txtFono.Text;
            centro.email = this.txtemail.Text;
            centro.modulo1 = this.txtNombreMod100.Text;

            centro.lineasmodulo1 = (int)LineasMod100.Value;
            centro.jaulasmodulos1 = (int)JaulasMod100.Value;
            centro.modulo2 = this.txtNombreMod200.Text;
            centro.lineasmodulo2 = (int)LineasMod200.Value;
            centro.jaulasmodulos2 = (int)JaulasMod200.Value;
            centro.serial = txtNumeroSerie.Text;
            centro.logo = this.txtLogo.Text;

            manager.updateCentro(centro);

            this.pictureBox1.Image = null;
            Image imagen = Image.FromFile(this.txtLogo.Text);
            this.pictureBox1.Image = imagen;


            listener.updateDataCentro(centro);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.txtNombreCentro.Text = centro.nombre;
            this.cmbTamJaulas.SelectedIndex = centro.tamaniojaula - 1;
            this.cmbCamJaulas.SelectedIndex = centro.camarasporjaula - 1;
            this.textFecha.Value = centro.fechaapertura;
            this.txtJefeCentro.Text = centro.jefecentro;
            this.txtUbicacion.Text = centro.ubicacion;
            this.txtFono.Text = centro.fono;
            this.txtemail.Text = centro.email;
            this.txtNombreMod100.Text = centro.modulo1;
            this.LineasMod100.Value = centro.lineasmodulo1;
            this.JaulasMod100.Value = centro.jaulasmodulos1;
            this.txtNombreMod200.Text = centro.modulo2;
            this.LineasMod200.Value = centro.lineasmodulo2;
            this.JaulasMod200.Value = centro.jaulasmodulos2;
            this.txtNumeroSerie.Text = centro.serial;

            this.panel1.Visible = false;
            deshabilitarcontroles();
            this.button1.Text = "Actualizar";

        }



        private void deshabilitarcontroles()
        {
            this.txtNombreCentro.Enabled = false;
            this.txtJefeCentro.Enabled = false;
            this.txtemail.Enabled = false;
            this.txtFono.Enabled = false;
            this.txtNombreMod100.Enabled = false;
            this.txtNombreMod200.Enabled = false;
            this.txtUbicacion.Enabled = false;
            this.cmbCamJaulas.Enabled = false;
            this.cmbTamJaulas.Enabled = false;
            this.JaulasMod100.Enabled = false;
            this.JaulasMod200.Enabled = false;
            this.LineasMod100.Enabled = false;
            this.LineasMod200.Enabled = false;
            this.textFecha.Enabled = false;
            this.txtNumeroSerie.Enabled = false;
            this.guna2ImageButton1.Enabled = false;
            this.guna2GroupBox1.Enabled = false;
        }

        private void habilitarcontroles()
        {
            this.txtNombreCentro.Enabled = true;
            this.txtJefeCentro.Enabled = true;
            this.txtemail.Enabled = true;
            this.txtFono.Enabled = true;
            this.txtNombreMod100.Enabled = true;
            this.txtNombreMod200.Enabled = true;
            this.txtUbicacion.Enabled = true;
            this.cmbCamJaulas.Enabled = true;
            this.cmbTamJaulas.Enabled = true;
            this.JaulasMod100.Enabled = true;
            this.JaulasMod200.Enabled = true;
            this.LineasMod200.Enabled = true;
            this.LineasMod100.Enabled = true;
            this.textFecha.Enabled = true;
            this.txtNumeroSerie.Enabled = true;
            this.guna2ImageButton1.Enabled = true;
            this.guna2GroupBox1.Enabled = true;
        }

        private void guna2ImageButton1_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Archivos de imagen (*.jpg, *.jpeg, *.png, *.bmp)|*.jpg;*.jpeg;*.png;*.bmp";
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                // Almacenar la ruta de la imagen seleccionada
                string rutaImagen = openFileDialog.FileName;
                this.txtLogo.Text = rutaImagen;

            }
        }

        private void CrudCentro_Load(object sender, EventArgs e)
        {
            //loadingForm loadingForm = new loadingForm();
            //loadingForm.ShowDialog();
            loadData();
            //loadingForm.Hide();
        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void cmbCamJaulas_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label19_Click(object sender, EventArgs e)
        {

        }
    }
}
