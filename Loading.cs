using PTZManagement.ControladoresDB;
using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
namespace PTZManagement
{
    public partial class Loading : Form
    {

        public bool status = false;
        public int idUser;
        public int tipoUser;

        public Loading()
        {
            InitializeComponent();
            string imagePath = Path.Combine(Application.StartupPath, "images\\icons\\logo.ico");
            this.Icon = new Icon(imagePath);
            string rutaImagen = new DBCentro().getLogo();
            try
            {
                Image imagen = Image.FromFile(rutaImagen);
                this.pictureBox2.Image = imagen;
            }
            catch (Exception)
            {
                Image imagen = Image.FromFile("images\\logos\\logo_omni.png");
                this.pictureBox2.Image = imagen;
            }
        }
    }
}
