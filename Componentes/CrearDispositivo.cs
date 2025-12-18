using PTZManagement.ControladoresDB;
using PTZManagement.Interfaces;
using System;
using System.Linq;
using System.Windows.Forms;

namespace PTZManagement.Componentes
{
    internal partial class CrearDispositivo : Form
    {
        DBDispositivos manager = new DBDispositivos();
        InterfaceDispositivos listener;

        public CrearDispositivo(InterfaceDispositivos listener)
        {
            this.listener = listener;
            InitializeComponent();
            this.label3.Visible = false;
            this.label4.Visible = false;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string nombre = this.textBox1.Text;
            string ip = this.textBox2.Text;
            if (!nombre.Equals(""))
            {
                if (ValidaIP(ip))
                {
                    manager.insertDispositivo(ip, nombre);
                    this.listener.recargarInterfazDispositivos();
                    this.Dispose();
                }
                else
                {
                    this.label4.Visible = true;
                }
            }
            else
            {
                this.label3.Visible = true;
            }
        }

        private bool ValidaIP(string ip)
        {
            if (String.IsNullOrWhiteSpace(ip))
            {
                return false;
            }
            string[] splitValues = ip.Split('.');
            if (splitValues.Length != 4)
            {
                return false;
            }
            byte tempForParsing;
            return splitValues.All(r => byte.TryParse(r, out tempForParsing));
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
