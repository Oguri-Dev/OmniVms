using System.Windows.Forms;

namespace PTZManagement.CustomUserControls
{
    public partial class Creacionpanelcamaras : UserControl
    {

        public int idSubcategoria;


        public Creacionpanelcamaras()
        {
            InitializeComponent();
        }


        internal void setNombre(string nombre)
        {
            this.lblSubcat.Text = nombre;
        }

        private void pnlFlow_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}

