
using Newtonsoft.Json.Linq;
using PTZManagement.ControladoresDB;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace PTZManagement.Clases
{
    internal class Telemetria
    {
        public int id;
        public int idcelda;
        public string displaypantalla;
        public int idtipo;
        public string origen;
        public string nombrevalor;
        public string ruta;
        public string nombrevariable;
        public string usuario;
        public string password;
        public string nombre;
        public int xpercentage;
        public int ypercentage;
        public int estado;

        public Label textotelemetria = new Label();
        public Boolean added;
        public Boolean connected;
        public Boolean subbed = false;
        public Boolean ismoving;
        public string rawvalue;
        Point pointPicked;
        DBTelemetrias manager = new DBTelemetrias();
        public int countertosave = -1;
        int counterofdata;

        public string fuente;
        public int tamaño;
        public string colorfuente;
        public string colorfondo;
        public string estilo;


        public Telemetria()
        {
            //telemetria.Size = new System.Drawing.Size(200, 35);
            //telemetria.Text.PadLeft(0);
            textotelemetria.AutoSize = true;
            //lemetria.FlatStyle = FlatStyle.System;
            textotelemetria.Font = new Font("Segoe UI", 14F);
            textotelemetria.ForeColor = Color.WhiteSmoke;
            textotelemetria.BackColor = Color.FromArgb(32, 32, 32);
            //telemetria.BackColor=System.Drawing.SystemColors.ButtonHighlight;
            textotelemetria.Text = "Connecting...";
            textotelemetria.MouseDown += new System.Windows.Forms.MouseEventHandler(this.onMouseDown);
            //elemetria.BackColor = System.Drawing.SystemColors.MenuHighlight;
        }

        private void autosizedLabel(object sender, EventArgs e)
        {
            textotelemetria.Refresh();
        }

        private void onMouseDown(object sender, MouseEventArgs e)
        {
            //Bitmap bmp = new Bitmap(this.telemetria.Width, this.telemetria.Height);
            //telemetria.DrawToBitmap(bmp, new Rectangle(Point.Empty, bmp.Size));
            ////optionally define a transparent color
            //bmp.MakeTransparent(Color.White);

            //Cursor cur = new Cursor(bmp.GetHicon());
            //Cursor.Current = cur;

            pointPicked = textotelemetria.PointToClient(Cursor.Position);
            this.ismoving = true;
            if (e.Button == MouseButtons.Left)
            {
                this.textotelemetria.DoDragDrop(this.textotelemetria, DragDropEffects.Copy);
            }
        }

        public void setDataTelemetria(string data)
        {
            Boolean notjson = false;
            try
            {
                dynamic json = JObject.Parse(data);
                try
                {
                    string v = json[nombrevariable];
                    rawvalue = v;
                    textotelemetria.Text = nombrevalor + ": " + rawvalue;
                }
                catch (Exception)
                {
                    textotelemetria.Text = "Error";
                }
            }
            catch (Exception)
            {
                notjson = true;
            }
            if (notjson)
            {
                rawvalue = data;
                textotelemetria.Text = nombrevalor + ": " + rawvalue;
            }
            counterofdata++;
        }

        internal void renameHeader()
        {
            textotelemetria.Text = nombrevalor + ": " + rawvalue;
        }

        internal void errorMessage()
        {
            textotelemetria.Text = "Error Conexion";
        }

        internal void setDataTelemetriaOff()
        {
            textotelemetria.Text = nombrevalor;
        }

        internal void adjustPosition(Point pos)
        {
            if (pos.X > (textotelemetria.Parent.Width - 180))
            {
                pos.X = textotelemetria.Parent.Width - 160;
            }
            if (pos.Y > textotelemetria.Parent.Height - 35)
            {
                pos.Y = textotelemetria.Parent.Height - 30;
            }
            //calculate percentage
            int parentheight = this.textotelemetria.Parent.Height;
            int parentwidth = this.textotelemetria.Parent.Width;

            int newx = pos.X - this.pointPicked.X;
            int newy = pos.Y - this.pointPicked.Y;

            int xpercentage = (newx * 100) / parentwidth;
            int ypercentage = (newy * 100) / parentheight;
            manager.updatePosicionTelemetria(this.id, xpercentage, ypercentage);
            this.textotelemetria.Location = new Point(pos.X - this.pointPicked.X, pos.Y - this.pointPicked.Y);
            ismoving = false;
        }

        internal void increaseCounterToSave()
        {
            if (this.countertosave == -1)
            {

            }
        }

        internal void updateGraphics(Telemetria telemetria)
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
            this.textotelemetria.Font = font;

            int[] rgbnumbersfont = Array.ConvertAll(telemetria.colorfuente.Split(","), int.Parse);
            int[] rgbnumbersback = Array.ConvertAll(telemetria.colorfondo.Split(","), int.Parse);
            Color fontcolor = Color.FromArgb(rgbnumbersfont[0], rgbnumbersfont[1], rgbnumbersfont[2], rgbnumbersfont[3]);
            Color backcolor = Color.FromArgb(rgbnumbersback[0], rgbnumbersback[1], rgbnumbersback[2], rgbnumbersback[3]);
            this.textotelemetria.ForeColor = fontcolor;
            this.textotelemetria.BackColor = backcolor;
            this.textotelemetria.Refresh();
        }

        internal void buildTelemetria()
        {
            FontStyle fontStyle = new FontStyle();
            if (estilo.Equals("Normal"))
            {
                fontStyle = FontStyle.Regular;
            }
            else
            {
                fontStyle = FontStyle.Bold;
            }
            Font font = new Font(fuente, tamaño, fontStyle);
            this.textotelemetria.Font = font;

            int[] rgbnumbersfont = Array.ConvertAll(colorfuente.Split(","), int.Parse);
            int[] rgbnumbersback = Array.ConvertAll(colorfondo.Split(","), int.Parse);
            Color fontcolor = Color.FromArgb(rgbnumbersfont[0], rgbnumbersfont[1], rgbnumbersfont[2], rgbnumbersfont[3]);
            Color backcolor = Color.FromArgb(rgbnumbersback[0], rgbnumbersback[1], rgbnumbersback[2], rgbnumbersback[3]);
            this.textotelemetria.ForeColor = fontcolor;
            this.textotelemetria.BackColor = backcolor;
        }
    }
}
