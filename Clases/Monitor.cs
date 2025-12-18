using System.Windows.Forms;

namespace PTZManagement.Clases
{
    public class Monitor
    {
        Screen screen;

        public Monitor()
        {
            screen = Screen.PrimaryScreen;
        }
    }
}
