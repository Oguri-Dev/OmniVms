using MaterialSkin;

namespace PTZManagement.CajasMensajes
{
    public partial class frmOKCancel : MaterialSkin.Controls.MaterialForm
    {
        MaterialSkin.MaterialSkinManager skinManager;
        public frmOKCancel()
        {
            InitializeComponent();
            skinManager = MaterialSkinManager.Instance;
            skinManager.AddFormToManage(this);
            skinManager.Theme = MaterialSkinManager.Themes.LIGHT;
            skinManager.ColorScheme = new ColorScheme(Primary.Grey700, Primary.Indigo400, Primary.Lime100, Accent.Red100, TextShade.WHITE);
        }

        public string Message
        {
            get { return lblMessage.Text; }
            set { lblMessage.Text = value; }
        }

    }
}
