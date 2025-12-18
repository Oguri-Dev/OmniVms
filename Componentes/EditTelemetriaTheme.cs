using PTZManagement.Clases;
using PTZManagement.ControladoresDB;
using PTZManagement.Interfaces;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace PTZManagement.Componentes
{
    internal partial class EditTelemetriaTheme : Form
    {
        DBTelemetrias manager = new DBTelemetrias();
        public Telemetria telemetria = new Telemetria();
        ColorDialog fontcolor = new ColorDialog();
        public InterfaceTelemetria listener;
        public EditTelemetriaTheme()
        {
            InitializeComponent();
            fontcolor.AllowFullOpen = false;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            manager.updateTelemetriaEstilo(telemetria.id, telemetria.fuente, telemetria.estilo, telemetria.tamaño, telemetria.colorfuente, telemetria.colorfondo);
            var confirmResult = MessageBox.Show("Guardado Correctamente", "Success!", MessageBoxButtons.OK);
            listener.updateEstiloTelemetria(telemetria);
            this.Dispose();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int[] rgbnumber = Array.ConvertAll(telemetria.colorfuente.Split(","), int.Parse);
            Color tcolor = Color.FromArgb(rgbnumber[0], rgbnumber[1], rgbnumber[2], rgbnumber[3]);
            fontcolor.Color = tcolor;
            if (fontcolor.ShowDialog() == DialogResult.OK)
            {
                Color color = fontcolor.Color;
                string colorname = color.A + "," + color.R + "," + color.G + "," + color.B;
                this.telemetria.colorfuente = colorname;
                this.loadLabelData();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            int[] rgbnumber = Array.ConvertAll(telemetria.colorfondo.Split(","), int.Parse);
            Color tcolor = Color.FromArgb(rgbnumber[0], rgbnumber[1], rgbnumber[2], rgbnumber[3]);
            fontcolor.Color = tcolor;
            if (fontcolor.ShowDialog() == DialogResult.OK)
            {
                Color color = fontcolor.Color;
                string nn = color.Name;
                string colorname = "";

                colorname = color.A + "," + color.R + "," + color.G + "," + color.B;
                this.telemetria.colorfondo = colorname;
                this.loadLabelData();
            }
        }

        public void loadLabelData()
        {
            try
            {
                FontStyle fontStyle = new FontStyle();
                if (telemetria.estilo.Equals("Normal"))
                {
                    fontStyle = FontStyle.Regular;
                }
                else
                {
                    fontStyle = FontStyle.Bold;
                }
                Font font = new Font(telemetria.fuente, telemetria.tamaño, fontStyle);
                int[] rgbnumbersfont = Array.ConvertAll(telemetria.colorfuente.Split(","), int.Parse);
                int[] rgbnumbersback = Array.ConvertAll(telemetria.colorfondo.Split(","), int.Parse);
                Color fontcolor = Color.FromArgb(rgbnumbersfont[0], rgbnumbersfont[1], rgbnumbersfont[2], rgbnumbersfont[3]);
                Color backcolor = Color.FromArgb(rgbnumbersback[0], rgbnumbersback[1], rgbnumbersback[2], rgbnumbersback[3]);
                this.label1.Font = font;
                this.label1.ForeColor = fontcolor;
                this.label1.BackColor = backcolor;
                this.textBox1.Text = telemetria.tamaño.ToString();
                foreach (String fuentecombo in this.comboBox1.Items)
                {
                    if (fuentecombo.Equals(telemetria.fuente))
                    {
                        this.comboBox1.SelectedItem = fuentecombo;
                        break;
                    }
                }
                foreach (String estilocombo in this.comboBox2.Items)
                {
                    if (estilocombo.Equals(telemetria.estilo))
                    {
                        this.comboBox2.SelectedItem = estilocombo;
                        break;
                    }
                }
            }
            catch (Exception)
            {
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            string text = textBox1.Text;
            if (!text.Equals("") && text != null)
            {
                int tamaño = Int32.Parse(text);
                this.telemetria.tamaño = tamaño;
                this.loadLabelData();
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedfont = comboBox1.SelectedItem.ToString();
            if (!telemetria.fuente.Equals(selectedfont))
            {
                telemetria.fuente = selectedfont;
            }
            this.loadLabelData();
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedstyle = comboBox2.SelectedItem.ToString();
            if (!telemetria.estilo.Equals(selectedstyle))
            {
                telemetria.estilo = selectedstyle;
            }
            this.loadLabelData();
        }
    }
}
