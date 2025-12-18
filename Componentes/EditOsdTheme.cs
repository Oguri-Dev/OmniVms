using PTZManagement.Clases;
using PTZManagement.ControladoresDB;
using PTZManagement.Interfaces;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace PTZManagement.Componentes
{
    internal partial class EditOsdTheme : Form
    {
        public InterfaceCeldaCamara listener;

        public Osd osd = new Osd();
        ColorDialog fontcolor = new ColorDialog();
        FontDialog fontDlg = new FontDialog();
        DBOsd manager = new DBOsd();
        string fuente = "";

        Font font;
        public EditOsdTheme()
        {
            InitializeComponent();
            fontcolor.AllowFullOpen = false;
            fontDlg.ShowEffects = false;
            font = this.label1.Font;
            //this.label1 = new NoPaddingLabel();
        }

        public void loadLabelData()
        {
            try
            {
                FontStyle fontStyle = new FontStyle();
                if (osd.estilo.Equals("Normal"))
                {
                    fontStyle = FontStyle.Regular;
                }
                else
                {
                    fontStyle = FontStyle.Bold;
                }
                Font font = new Font(osd.fuente, osd.tamaño, fontStyle);
                int[] rgbnumbersfont = Array.ConvertAll(osd.colorfuente.Split(","), int.Parse);
                int[] rgbnumbersback = Array.ConvertAll(osd.colorfondo.Split(","), int.Parse);
                Color fontcolor = Color.FromArgb(rgbnumbersfont[0], rgbnumbersfont[1], rgbnumbersfont[2], rgbnumbersfont[3]);
                Color backcolor = Color.FromArgb(rgbnumbersback[0], rgbnumbersback[1], rgbnumbersback[2], rgbnumbersback[3]);
                this.font = font;
                this.label1.Font = font;
                this.label1.ForeColor = fontcolor;
                this.label1.BackColor = backcolor;
                this.textBox1.Text = osd.tamaño.ToString();
                this.label1.Text = osd.texto;
                foreach (String fuentecombo in this.comboBox1.Items)
                {
                    if (fuentecombo.Equals(osd.fuente))
                    {
                        this.comboBox1.SelectedItem = fuentecombo;
                        break;
                    }
                }
                foreach (String estilocombo in this.comboBox2.Items)
                {
                    if (estilocombo.Equals(osd.estilo))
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

        private void button1_Click(object sender, EventArgs e)
        {
            int[] rgbnumber = Array.ConvertAll(osd.colorfuente.Split(","), int.Parse);
            Color tcolor = Color.FromArgb(rgbnumber[0], rgbnumber[1], rgbnumber[2], rgbnumber[3]);
            fontcolor.Color = tcolor;
            if (fontcolor.ShowDialog() == DialogResult.OK)
            {
                Color color = fontcolor.Color;
                string colorname = color.A + "," + color.R + "," + color.G + "," + color.B;
                this.osd.colorfuente = colorname;
                this.loadLabelData();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            int[] rgbnumber = Array.ConvertAll(osd.colorfondo.Split(","), int.Parse);
            Color tcolor = Color.FromArgb(rgbnumber[0], rgbnumber[1], rgbnumber[2], rgbnumber[3]);
            fontcolor.Color = tcolor;
            if (fontcolor.ShowDialog() == DialogResult.OK)
            {
                Color color = fontcolor.Color;
                string nn = color.Name;
                string colorname = "";

                colorname = color.A + "," + color.R + "," + color.G + "," + color.B;
                this.osd.colorfondo = colorname;
                this.loadLabelData();
            }
        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            manager.updateOsd(osd.id, osd.texto, osd.activo, osd.x, osd.y, osd.fuente, osd.estilo, osd.tamaño, osd.colorfuente, osd.colorfondo);
            var confirmResult = MessageBox.Show("Guardado Correctamente", "Success!", MessageBoxButtons.OK);
            this.Dispose();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            string text = textBox1.Text;
            if (!text.Equals("") && text != null)
            {
                int tamaño = Int32.Parse(text);
                this.osd.tamaño = tamaño;
                this.loadLabelData();
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedfont = comboBox1.SelectedItem.ToString();
            if (!osd.fuente.Equals(selectedfont))
            {
                osd.fuente = selectedfont;
            }
            this.loadLabelData();
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedstyle = comboBox2.SelectedItem.ToString();
            if (!osd.estilo.Equals(selectedstyle))
            {
                osd.estilo = selectedstyle;
            }
            this.loadLabelData();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }


    }
}
