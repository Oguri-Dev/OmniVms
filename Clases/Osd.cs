using System;
using System.Drawing;
using System.Windows.Forms;

namespace PTZManagement.Clases
{
    internal class Osd
    {
        public int id { get; set; }
        public string texto { get; set; }
        public int id_camara { get; set; }
        public bool activo { get; set; }
        public int x { get; set; }
        public int y { get; set; }

        public int width = 1080;
        public int height = 720;
        public string fuente = "";
        public string estilo = "";
        public int tamaño = 0;
        public string colorfuente = "";
        public string colorfondo = "";
        public Label label = new Label();
        Point pointPicked;
        public bool ismoving;
        public bool createmode;

        public Osd()
        {
            this.label.Text = texto;
            this.label.Visible = false;
            this.label.AutoSize = true;
            this.label.BackColor = Color.Transparent;
            this.label.Parent = this.label.Parent;
            this.label.MouseDown += mousedown;


        }

        private void mousedown(object sender, MouseEventArgs e)
        {
            if (createmode)
            {
                pointPicked = label.PointToClient(Cursor.Position);
                this.ismoving = true;
                if (e.Button == MouseButtons.Left)
                {
                    this.label.DoDragDrop(this.label, DragDropEffects.Copy);
                }
            }
        }

        internal float getOsdXPercentage()
        {
            float percentage = 0;

            float parentx = this.width;
            float posicionx = x;
            percentage = (posicionx * 100) / parentx;

            return percentage;
        }

        internal float getOsdYPercentage()
        {
            float percentage = 0;
            float parenty = this.height;
            float posiciony = y;
            percentage = (posiciony * 100) / parenty;

            return percentage;
        }

        internal void buildLabel()
        {
            this.label.Text = texto;
            this.label.Visible = this.activo;
            this.label.AutoSize = true;
            int[] rgbnumber = Array.ConvertAll(colorfuente.Split(","), int.Parse);
            int[] rgbnumbe2 = Array.ConvertAll(colorfondo.Split(","), int.Parse);
            Color tcolor = Color.FromArgb(rgbnumber[0], rgbnumber[1], rgbnumber[2], rgbnumber[3]);
            Color fcolor = Color.FromArgb(rgbnumbe2[0], rgbnumbe2[1], rgbnumbe2[2], rgbnumbe2[3]);
            //label.BackColor = Color.Transparent;
            this.label.BackColor = fcolor;
            this.label.ForeColor = tcolor;
            this.label.Location = new Point(this.x, this.y);
            FontStyle fontStyle = new FontStyle();
            if (this.estilo.Equals("Normal"))
            {
                fontStyle = FontStyle.Regular;
            }
            else
            {
                fontStyle = FontStyle.Bold;
            }
            int fontsize = this.tamaño;
            Font font = new Font(new FontFamily(this.fuente), fontsize, fontStyle);
            this.label.Font = font;
        }
    }
}