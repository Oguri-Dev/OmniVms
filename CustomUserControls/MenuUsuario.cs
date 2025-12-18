using PTZManagement.Interfaces;
using System;
using System.Windows.Forms;

namespace PTZManagement.CustomUserControls
{
    public partial class MenuUsuario : UserControl
    {

        public InterfaceSesion Listener;

        public MenuUsuario()
        {
            InitializeComponent();



        }

        private void guna2TileButton2_Click(object sender, EventArgs e)
        {
            Listener.Cerrarsesion();


        }
    }
}
