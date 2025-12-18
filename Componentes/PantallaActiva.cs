
using Guna.UI2.WinForms;
using PTZManagement.Interfaces;
using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace PTZManagement.Componentes
{
    internal class PantallaActiva
    {
        // public int id;
        public int boundx;
        public int boundy;
        public int ejecucion;
        //public Panel innerpanel;
        //public Panel panel;
        public Label label;
        //public Label activo;
        public bool selected;
        public string displaypantalla;
        public int width;
        public int height;

        // public Guna2TextBox txtTitulo;
        public Guna2TextBox txtInfo;

        //public PictureBox picBorde;
        public PictureBox picDisplay;

        public Guna2Panel pnlContenedor;
        public Guna2Panel pnlContenedorprev;

        InterfaceCeldaCamara listener;
        internal bool primaria;


        public PantallaActiva(InterfaceCeldaCamara listener)
        {
            // innerpanel = new Panel();
            // innerpanel.BackColor = System.Drawing.Color.Gray;
            // innerpanel.Dock = DockStyle.Fill;
            // innerpanel.Padding = new Padding(5);

            // panel = new Panel();
            // panel.BackColor = System.Drawing.Color.Black;

            // //panel.Controls.Add(label);

            // label = new Label();
            // label.Dock = DockStyle.Top;
            // label.ForeColor = System.Drawing.Color.White;
            // label.Text = "texto de prueba";

            //// activo = new Label();
            // //activo.Dock = DockStyle.Bottom;
            // //innerpanel.Controls.Add(label);
            //// panel.Controls.Add(innerpanel);
            // //innerpanel.MouseClick += panelClick;
            // ////////////////////////
            // ///


            pnlContenedorprev = new Guna2Panel();
            pnlContenedorprev.Size = new Size(550, 400);
            pnlContenedorprev.MinimumSize = new Size(500, 350);
            pnlContenedorprev.MaximumSize = new Size(600, 450);
            pnlContenedorprev.Size = new Size(550, 400);
            pnlContenedorprev.BackColor = Color.FromArgb(32, 32, 32);
            pnlContenedorprev.FillColor = Color.FromArgb(32, 32, 32);
            pnlContenedorprev.Location = new Point(10, 10);
            //pnlContenedorprev.BorderColor = Color.FromArgb(20,20,20);
            pnlContenedorprev.Padding = new Padding(15);
            pnlContenedorprev.BorderRadius = 15;

            //pnlContenedorprev.BorderThickness = 2;


            pnlContenedor = new Guna2Panel();
            string imagePath = Path.Combine(Application.StartupPath, "images\\logos\\omnivms-a.png");
            pnlContenedor.BackgroundImage = Image.FromFile(imagePath);
            pnlContenedor.BackgroundImageLayout = ImageLayout.Center;
            pnlContenedor.BackColor = Color.FromArgb(32, 32, 32);

            pnlContenedor.BorderRadius = 15;
            pnlContenedor.BorderThickness = 2;
            pnlContenedor.BorderColor = Color.FromArgb(20, 20, 20);
            pnlContenedor.Padding = new Padding(10);
            pnlContenedor.Size = new Size(530, 370);
            pnlContenedor.MouseClick += panelClick;
            pnlContenedor.Cursor = Cursors.Hand;

            pnlContenedorprev.Controls.Add(pnlContenedor);


            picDisplay = new PictureBox();
            string imagePath2 = Path.Combine(Application.StartupPath, "images\\icons\\icons8-hdmi-cable-90 (1).png");
            picDisplay.Image = Image.FromFile(imagePath2);
            picDisplay.SizeMode = PictureBoxSizeMode.Zoom;
            picDisplay.Size = new Size(80, 50);
            picDisplay.Location = new Point(55, 40);
            picDisplay.Anchor = AnchorStyles.Left | AnchorStyles.Top;



            //txtTitulo = new Guna2TextBox();
            //txtTitulo.BackColor = Color.FromArgb(32, 32, 32);
            //txtTitulo.FillColor = Color.FromArgb(32, 32, 32);
            //txtTitulo.BorderColor = Color.FromArgb(32, 32, 32);
            //txtTitulo.Font = new Font("Segoe UI Semibold", 16, FontStyle.Bold);
            //txtTitulo.ForeColor = Color.FromArgb(125, 137, 149);
            //txtTitulo.Location = new Point(picDisplay.Location.X + picDisplay.Width + 10, 45);


            label = new Label();
            label.BackColor = Color.Transparent;
            label.Font = new Font("Segoe UI Semibold", 16, FontStyle.Bold);
            label.ForeColor = Color.FromArgb(125, 137, 149);
            label.Location = new Point(picDisplay.Location.X + picDisplay.Width + 10, picDisplay.Location.Y + 10);
            label.AutoSize = true;

            txtInfo = new Guna2TextBox();
            txtInfo.BackColor = Color.FromArgb(32, 32, 32);
            txtInfo.FillColor = Color.FromArgb(32, 32, 32);
            txtInfo.BorderColor = Color.FromArgb(32, 32, 32);
            txtInfo.Font = new Font("Segoe UI Semibold", 10, FontStyle.Bold);
            txtInfo.ForeColor = Color.FromArgb(125, 137, 149);
            txtInfo.Multiline = true;
            txtInfo.Dock = DockStyle.Bottom;
            txtInfo.Height = 100;
            txtInfo.ReadOnly = true;
            txtInfo.Style = Guna.UI2.WinForms.Enums.TextBoxStyle.Material;
            txtInfo.Cursor = Cursors.Default;


            pnlContenedor.Controls.Add(txtInfo);
            pnlContenedor.Controls.Add(picDisplay);
            pnlContenedor.Controls.Add(label);



            this.listener = listener;
        }

        private void panelClick(object sender, MouseEventArgs e)
        {

            this.listener.pantallaActivaSelected(displaypantalla);
        }

        internal void setSelected()
        {
            if (this.ejecucion == 1)
            {
                pnlContenedor.BorderColor = Color.BlueViolet;
            }
            else
            {
                pnlContenedor.BorderColor = Color.MediumSeaGreen;
            }

            this.selected = true;
        }

        internal void setDeselected()
        {

            if (this.ejecucion == 0)
            {

                pnlContenedor.BorderColor = Color.FromArgb(20, 20, 20);
            }
            this.selected = false;
        }

        internal void mainSelected()
        {

            pnlContenedor.BorderColor = Color.FromArgb(0, 113, 197);
            this.selected = true;
        }

        internal void buildLabel()
        {

            string activa;
            if (this.ejecucion == 1)
            {
                activa = "Visualizando";
                string imagePath3 = Path.Combine(Application.StartupPath, "images\\icons\\icons8-hdmi-cable-90.png");
                picDisplay.Image = Image.FromFile(imagePath3);
                txtInfo.ForeColor = Color.FromArgb(0, 113, 197);
                if (primaria)
                {
                    pnlContenedor.BorderColor = Color.FromArgb(0, 113, 197);
                }
                else
                {
                    pnlContenedor.BorderColor = Color.BlueViolet;
                }

            }
            else
            {
                activa = "Desactivada";
                string imagePath4 = Path.Combine(Application.StartupPath, "images\\icons\\icons8-hdmi-cable-90 (1).png");
                picDisplay.Image = Image.FromFile(imagePath4);
                txtInfo.ForeColor = Color.FromArgb(125, 137, 149);
                pnlContenedor.BorderColor = Color.FromArgb(20, 20, 20);
            }
            string prioridad;
            if (this.primaria)
            {
                prioridad = "Principal";
            }
            else
            {
                prioridad = "Auxiliar";
            }

            this.label.Text = "Conexión Fisica:" + this.displaypantalla;
            this.txtInfo.Text = "Resolución: " + this.width + "p X " + this.height + "p" + Environment.NewLine;
            this.txtInfo.Text += "Estado: " + activa + Environment.NewLine;
            this.txtInfo.Text += "Prioridad: " + prioridad + Environment.NewLine;


        }
    }
}
