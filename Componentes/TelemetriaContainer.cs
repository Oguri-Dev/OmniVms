using Guna.UI2.WinForms;
using PTZManagement.ControladoresDB;
using PTZManagement.Interfaces;
using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace PTZManagement.Componentes
{
    internal class TelemetriaContainer
    {
        public InterfaceTelemetria listener;

        public int idcelda;
        public string displaypantalla;

        public Panel pnlcontenedor;
        public Panel pnlbotones;
        public Panel oldpanel;
        Guna2Button buttonhide;
        Guna2Button buttonconfig;
        public Guna2Button buttonoverlay = new Guna2Button();
        Boolean componentadded = false;
        public Boolean updatebox;

        DBTelemetrias manager;

        public TelemetriaContainer()
        {
            pnlcontenedor = new Panel();
            pnlcontenedor.BackColor = Color.FromArgb(255, 32, 32, 32);
            pnlcontenedor.Dock = DockStyle.Bottom;
            pnlcontenedor.Padding = new Padding(60, 5, 5, 5);
            pnlcontenedor.Height = 80;

            pnlbotones = new Panel();
            pnlbotones.Dock = DockStyle.Right;
            pnlbotones.Width = 140;
            pnlbotones.Padding = new Padding(5, 5, 5, 5);

            oldpanel = new Panel();
            oldpanel.Dock = DockStyle.Fill;
            oldpanel.BackColor = Color.FromArgb(255, 32, 32, 32);
            oldpanel.AllowDrop = true;
            oldpanel.DragDrop += onDragOnDropBottomPanel;
            oldpanel.MouseClick += onmouseClickBottom;
            oldpanel.DragEnter += onDragEnterBottomMenu;
            oldpanel.SizeChanged += PanelSizeChanged;

            //panel.DragOver += Panel_DragOver;
            buttonhide = new Guna2Button();
            buttonhide.Click += onClickHide;
            buttonhide.Cursor = Cursors.Hand;
            string imagePath = Path.Combine(Application.StartupPath, "images\\icons\\icons8-chevron-left-100.png");
            buttonhide.Image = Image.FromFile(imagePath);
            buttonhide.ImageSize = new Size(20, 20);
            buttonhide.Size = new Size(40, 40);
            buttonhide.BackColor = Color.FromArgb(32, 32, 32);
            buttonhide.FillColor = Color.FromArgb(48, 48, 48);
            buttonhide.BorderColor = Color.FromArgb(56, 56, 56);
            buttonhide.BorderThickness = 1;
            buttonhide.BorderRadius = 5;
            string imagePath1 = Path.Combine(Application.StartupPath, "images\\icons\\icons8-chevron-left-100 (1).png");
            buttonhide.HoverState.Image = Image.FromFile(imagePath1);
            buttonhide.Location = new Point(pnlbotones.Width - 50, pnlbotones.Height / 2 - buttonhide.Height / 2);
            //buttonhide.Dock= DockStyle.Right;

            buttonconfig = new Guna2Button();
            buttonconfig.Click += onClickConfigure;
            buttonconfig.Cursor = Cursors.Hand;
            string imagePath2 = Path.Combine(Application.StartupPath, "images\\icons\\icons8-administrative-tools-96.png");
            buttonconfig.Image = Image.FromFile(imagePath2);
            buttonconfig.ImageSize = new Size(20, 20);
            buttonconfig.Size = new Size(40, 40);
            buttonconfig.BackColor = Color.FromArgb(32, 32, 32);
            buttonconfig.FillColor = Color.FromArgb(48, 48, 48);
            buttonconfig.BorderColor = Color.FromArgb(56, 56, 56);
            buttonconfig.BorderThickness = 1;
            buttonconfig.BorderRadius = 5;
            string imagePath3 = Path.Combine(Application.StartupPath, "images\\icons\\icons8-administrative-tools-96 (1).png");
            buttonconfig.HoverState.Image = Image.FromFile(imagePath3);
            buttonconfig.Location = new Point(buttonhide.Location.X - 50, pnlbotones.Height / 2 - buttonhide.Height / 2);
            // buttonconfig.Dock = DockStyle.Left;

            pnlbotones.Controls.Add(buttonhide);
            pnlbotones.Controls.Add(buttonconfig);

            pnlcontenedor.Controls.Add(oldpanel);
            pnlcontenedor.Controls.Add(pnlbotones);

            //buttonoverlay = new Button();
            //buttonoverlay.Size = new Size(100, 50);
            //buttonoverlay.Visible = false;
            //buttonoverlay.MaximumSize = new Size(100, 50);
            //buttonoverlay.Text = "T";
            //buttonoverlay.BackColor = Color.Black;
            //buttonoverlay.Click += onClickTelemetria;
            //buttonoverlay.Dock = DockStyle.Bottom;
            //buttonoverlay.AutoSize = true;
            //buttonoverlay.AutoSizeMode = AutoSizeMode.GrowAndShrink;

            buttonoverlay.Text = string.Empty;
            buttonoverlay.Dock = DockStyle.Bottom;
            buttonoverlay.MaximumSize = new Size(60, 50);
            buttonoverlay.Size = new Size(60, 50);
            buttonoverlay.BackColor = Color.FromArgb(32, 32, 32);
            buttonoverlay.FillColor = Color.FromArgb(48, 48, 48);
            buttonoverlay.BorderColor = Color.FromArgb(56, 56, 56);
            buttonoverlay.BorderThickness = 1;
            string imagePath4 = Path.Combine(Application.StartupPath, "images\\icons\\icons8-chevron-right-100.png");
            buttonoverlay.Image = Image.FromFile(imagePath4);
            buttonoverlay.ImageSize = new Size(20, 20);
            buttonoverlay.Click += onClickTelemetria;

            string imagePath5 = Path.Combine(Application.StartupPath, "images\\icons\\icons8-chevron-right-100 (1).png");
            buttonoverlay.HoverState.Image = Image.FromFile(imagePath5);
            buttonoverlay.Cursor = Cursors.Hand;

            manager = new DBTelemetrias();
        }

        private void Panel_DragOver(object sender, DragEventArgs e)
        {

        }

        private void PanelSizeChanged(object sender, EventArgs e)
        {
            //panel.Location = new System.Drawing.Point(this.pictureBox.Width - buttonmenu.Size.Width - 10, this.pictureBox.Height - button.Height - 40);
        }

        private void onDragEnterBottomMenu(object sender, DragEventArgs e)
        {
            e.Effect = DragDropEffects.Copy;
        }

        private void onmouseClickBottom(object sender, MouseEventArgs e)
        {
        }

        internal void añadirTelemetria(Label telemetria, int xpercentage, int ypercentage)
        {
            int w = this.oldpanel.Width;
            int h = this.oldpanel.Height;
            int xposition = w * xpercentage / 100;
            int yposition = h * ypercentage / 100;
            telemetria.Location = new System.Drawing.Point(xposition, yposition);
            this.oldpanel.Controls.Add(telemetria);
        }

        private void onDragOnDropBottomPanel(object sender, DragEventArgs e)
        {
            try
            {
                var pos = this.oldpanel.PointToClient(Cursor.Position);
                Point p = new(pos.X, pos.Y);
                listener.adjustTelemetria(p);
            }
            catch (Exception)
            {
            }
        }

        private void onClickConfigure(object sender, EventArgs e)
        {
            CeldaData modal = new CeldaData()
            {
                TopMost = true
            };
            modal.listener = this.listener;
            modal.loadData(this.idcelda, this.displaypantalla);
            modal.Show();
        }

        private void onClickTelemetria(object sender, EventArgs e)
        {
            showTelemetria();
        }

        private void onClickHide(object sender, EventArgs e)
        {
            hideTelemetrie();
        }

        public void hideTelemetrie()
        {
            try
            {
                if (!componentadded)
                {
                    this.pnlcontenedor.Parent.Controls.Add(buttonoverlay);
                    componentadded = true;
                }
                buttonoverlay.Visible = true;
                buttonoverlay.BringToFront();
                //calcula posicion del botton 
                int parentheight = pnlcontenedor.Parent.Height;
                int parentwidth = pnlcontenedor.Parent.Width;
                buttonoverlay.Location = new Point(parentwidth - buttonoverlay.Width - 5, parentheight - buttonoverlay.Height - 5);
                this.pnlcontenedor.Visible = false;
                this.manager.updateEstadoTelemetria(this.idcelda, this.displaypantalla, 0);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error:" + ex.Message);
            }
        }

        public void showTelemetria()
        {
            this.pnlcontenedor.Visible = true;
            buttonoverlay.Visible = false;
            this.updatebox = true;
            this.manager.updateEstadoTelemetria(this.idcelda, this.displaypantalla, 1);
        }

        public void setSize(Size size)
        {
            int width = size.Width;
            int height = size.Height;

            double por = height * 0.15;
            pnlcontenedor.Height = (int)por;
        }
    }
}
