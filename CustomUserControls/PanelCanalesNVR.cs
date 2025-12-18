using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace PTZManagement.CustomUserControls
{
    public partial class PanelCanalesNVR : UserControl
    {
        public int idnvr { get; set; }
        public string nombre { get; set; }
        public string estado { get; set; }
        public int numero { get; set; }


        public PanelCanalesNVR()
        {
            InitializeComponent();
            this.nombre = "null";
            this.estado = "";
            this.numero = 0;
            this.idnvr = 0;

            lblNumero.ReadOnly = true;
            lblNombrecanal.ReadOnly = true;
            lblEstado.ReadOnly = true;

        }



        internal void setData(string bre, string ado, int ero)
        {


            if (ado.Equals("vacio"))
            {
                if (bre == "null")
                {
                    string imageVacio = Path.Combine(Application.StartupPath, "images\\icons\\icons8-web-camera-96 (2).png");
                    pic.Image = Image.FromFile(imageVacio);
                    lblNumero.ForeColor = Color.FromArgb(65, 65, 65);
                    lblEstado.ForeColor = Color.FromArgb(65, 65, 65);
                    lblNombrecanal.ForeColor = Color.FromArgb(65, 65, 65);
                    lblEstado.Text = "-";
                    lblNombrecanal.Text = "-";
                    lblNumero.Text = "Canal:" + ero;
                    this.nombre = bre;
                }
                else
                {
                    string imageOffline = Path.Combine(Application.StartupPath, "images\\icons\\icons8-web-camera-96 (3).png");
                    this.pic.Image = Image.FromFile(imageOffline);
                    this.lblNumero.ForeColor = Color.OrangeRed;
                    this.lblEstado.ForeColor = Color.OrangeRed;
                    this.lblNombrecanal.ForeColor = Color.OrangeRed;
                    this.lblEstado.Text = "Offline";
                    this.lblNumero.Text = "Canal:" + ero;
                    this.lblNombrecanal.Text = bre + " Canal Eliminado";
                    this.nombre = bre;
                }

            }
            else if (ado.Equals("online"))
            {
                if (bre != "null")
                {
                    string imageOnline = Path.Combine(Application.StartupPath, "images\\icons\\icons8-web-camera-96.png");
                    this.pic.Image = Image.FromFile(imageOnline);
                    this.lblNumero.ForeColor = Color.MediumSeaGreen;
                    this.lblEstado.ForeColor = Color.MediumSeaGreen;
                    this.lblNombrecanal.ForeColor = Color.MediumSeaGreen;
                    this.lblEstado.Text = "Online";
                    this.lblNumero.Text = "Canal:" + ero;
                    this.lblNombrecanal.Text = bre;
                    this.nombre = bre;
                }
                else
                {
                    string imageOnline = Path.Combine(Application.StartupPath, "images\\icons\\icons8-web-camera-96 (2).png");
                    this.pic.Image = Image.FromFile(imageOnline);
                    this.lblNumero.ForeColor = Color.BlueViolet;
                    this.lblEstado.ForeColor = Color.BlueViolet;
                    this.lblNombrecanal.ForeColor = Color.BlueViolet;
                    this.lblEstado.Text = "Online";
                    this.lblNumero.Text = "Canal:" + ero;
                    this.lblNombrecanal.Text = "Cámara sin categoria";
                    this.nombre = bre;
                }


            }
            else
            {
                if (bre != "null")
                {
                    string imageOffline = Path.Combine(Application.StartupPath, "images\\icons\\icons8-web-camera-96 (3).png");
                    this.pic.Image = Image.FromFile(imageOffline);
                    this.lblNumero.ForeColor = Color.Red;
                    this.lblEstado.ForeColor = Color.Red;
                    this.lblNombrecanal.ForeColor = Color.Red;
                    this.lblEstado.Text = "Offline";
                    this.lblNumero.Text = "Canal:" + ero;
                    this.lblNombrecanal.Text = bre;
                    this.nombre = bre;
                }
                else
                {
                    string imageOffline = Path.Combine(Application.StartupPath, "images\\icons\\icons8-web-camera-96 (2).png");
                    this.pic.Image = Image.FromFile(imageOffline);
                    lblNumero.ForeColor = Color.FromArgb(65, 65, 65);
                    lblEstado.ForeColor = Color.FromArgb(65, 65, 65);
                    lblNombrecanal.ForeColor = Color.FromArgb(65, 65, 65);
                    this.lblEstado.Text = "Offline";
                    this.lblNumero.Text = "Canal:" + ero;
                    this.lblNombrecanal.Text = "-";
                    this.nombre = bre;
                }
            }



        }
    }



}
