using Guna.UI2.WinForms;
using PTZManagement.Interfaces;
using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace PTZManagement.Clases
{
    internal class Celda
    {
        public int id;
        public int idgrilla;
        public int prioridad;
        public int colini;
        public int rowini;
        public int colspan;
        public int rowspan;
        public int selected;
        public Guna2Panel panel;
        public InterfaceCeldaCamara listener;
        public InterfacePtz listenerptz;
        public int iscuadrante;
        public Boolean addedtomime;
        public Boolean createMode;
        public Boolean gridcreated;
        public Boolean valid;
        public string displaypantalla;
         



        Panel bottompanel = new Panel();
        Panel top1;
        Panel top2;
        Panel botton1;
        Guna2ImageButton creargrilla = new Guna2ImageButton();
        Guna2ImageButton quitarframe = new Guna2ImageButton();
        Guna2ImageButton addgrid = new Guna2ImageButton();

        Label lblcolumnas = new Label();
        Label lblfilas = new Label();

        Guna2NumericUpDown txtcolumnas = new Guna2NumericUpDown();
        Guna2NumericUpDown txtfilas = new Guna2NumericUpDown();
        Guna2NumericUpDown colx = new Guna2NumericUpDown();
        Guna2NumericUpDown rowx = new Guna2NumericUpDown();
        PictureBox pictureBox1;
        PictureBox pictureBox2;
        Panel num1;
        Panel num2;

        public TableLayoutPanel grid = new TableLayoutPanel();

        public Boolean hastelemetrie = false;
        public Boolean hasreproductor = false;

        Button buttonTelemetria = new Button();

        public Panel fakeback = new Panel();
        public Celda(InterfacePtz listenerptz)
        {
            this.listenerptz = listenerptz;
            panel = new Guna2Panel();
            panel.AllowDrop = true;
            panel.Click += panelSelected;
            panel.DragEnter += panelDragEnter;
            panel.DragDrop += panel_DragDrop;
            panel.EnableDoubleBuferring();
            panel.MouseHover += celdaHover;
            panel.ForeColor = Color.FromArgb(20, 20, 20);
            panel.Dock = DockStyle.Fill;
            panel.Location = new Point(1, 1);
            panel.BackColor = Color.FromArgb(20, 20, 20);
            panel.Name = "panel" + this.id;
            panel.Cursor = Cursors.Hand;
            panel.BorderColor = Color.FromArgb(32, 32, 32);
            panel.BorderThickness = 1;
            panel.Padding = new Padding(2);

            fakeback.BackColor = Color.FromArgb(20, 20, 20);
            fakeback.Padding = new Padding(2);
            fakeback.Dock = DockStyle.Fill;
            fakeback.DragDrop += panel_DragDrop;
            fakeback.ForeColor = Color.AliceBlue;

            fakeback.Visible = false;
            panel.Controls.Add(fakeback);

            bottompanel.ForeColor = Color.DarkRed;
            bottompanel.Dock = DockStyle.Bottom;
            bottompanel.Height = 100;
            bottompanel.BackColor = Color.FromArgb(20, 20, 20);

            //componentes
            top1 = new Panel();
            top1.Dock = DockStyle.Top;
            top1.BackColor = Color.FromArgb(20, 20, 20);
            top1.Size = new Size(100, 70);


            quitarframe.Click += quitarFrame;
            string imagePath = Path.Combine(Application.StartupPath, "images\\icons\\icons8-macos-close-90.png");
            quitarframe.Image = Image.FromFile(imagePath);
            quitarframe.ImageSize = new Size(45, 45);
            quitarframe.Size = new Size(64, 64);

            string imagePath2 = Path.Combine(Application.StartupPath, "images\\icons\\icons8-macos-close-90 (1).png");
            quitarframe.HoverState.Image = Image.FromFile(imagePath2);
            quitarframe.HoverState.ImageSize = new Size(47, 47);
            quitarframe.BackColor = Color.FromArgb(20, 20, 20);
            quitarframe.Cursor = Cursors.Hand;
            quitarframe.Dock = DockStyle.Right;

            top1.Controls.Add(quitarframe);

            top2 = new Panel();
            top2.Dock = DockStyle.Top;
            top2.BackColor = Color.FromArgb(20, 20, 20);
            top2.Size = new Size(100, 70);

            creargrilla.Click += crearGrilla;
            string imagePath3 = Path.Combine(Application.StartupPath, "images\\icons\\icons8-insert-table-96.png");
            creargrilla.Image = Image.FromFile(imagePath3);
            creargrilla.ImageSize = new Size(45, 45);
            creargrilla.Size = new Size(64, 64);

            string imagePath4 = Path.Combine(Application.StartupPath, "images\\icons\\icons8-insert-table-96 (1).png");
            creargrilla.HoverState.Image = Image.FromFile(imagePath4);
            creargrilla.HoverState.ImageSize = new Size(47, 47);
            creargrilla.BackColor = Color.FromArgb(20, 20, 20);
            creargrilla.Cursor = Cursors.Hand;
            creargrilla.Dock = DockStyle.Right;

            pictureBox1 = new PictureBox();
            string imagePath5 = Path.Combine(Application.StartupPath, "images\\icons\\icons8-add-column-96.png");
            pictureBox1.Image = Image.FromFile(imagePath5);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.Dock = DockStyle.Left;
            pictureBox1.Visible = false;

            num1 = new Panel();
            num1.Size = new Size(200, 70);
            num1.Dock = DockStyle.Left;
            num1.Padding = new Padding(10);
            num1.Visible = false;

            colx = new Guna2NumericUpDown();
            colx.Minimum = 1;
            colx.Maximum = 8;
            colx.Value = 2;
            colx.Width = 40;
            colx.Dock = DockStyle.Fill;

            num1.Controls.Add(colx);

            pictureBox2 = new PictureBox();
            string imagePath6 = Path.Combine(Application.StartupPath, "images\\icons\\icons8-add-row-96.png");
            pictureBox2.Image = Image.FromFile(imagePath6);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.Dock = DockStyle.Left;
            pictureBox2.Visible = false;

            num2 = new Panel();
            num2.Size = new Size(200, 70);
            num2.Dock = DockStyle.Left;
            num2.Padding = new Padding(10);
            num2.Visible = false;

            rowx = new Guna2NumericUpDown();
            rowx.Minimum = 1;
            rowx.Maximum = 8;
            rowx.Value = 2;
            rowx.Width = 40;
            rowx.Dock = DockStyle.Fill;

            num2.Controls.Add(rowx);

            top2.Controls.Add(num2);
            top2.Controls.Add(pictureBox2);
            top2.Controls.Add(num1);
            top2.Controls.Add(pictureBox1);
            top2.Controls.Add(creargrilla);

            botton1 = new Panel();
            botton1.Dock = DockStyle.Bottom;
            botton1.BackColor = Color.FromArgb(20, 20, 20);
            botton1.Size = new Size(100, 70);

            addgrid.Click += crearInnerGrilla;
            string imagePath7 = Path.Combine(Application.StartupPath, "images\\icons\\icons8-plus-96.png");
            addgrid.Image = Image.FromFile(imagePath7);
            addgrid.ImageSize = new Size(45, 45);
            addgrid.Size = new Size(64, 64);

            string imagePath8 = Path.Combine(Application.StartupPath, "images\\icons\\icons8-plus-96 (1).png");
            addgrid.HoverState.Image = Image.FromFile(imagePath8);
            addgrid.HoverState.ImageSize = new Size(47, 47);
            addgrid.BackColor = Color.FromArgb(20, 20, 20);
            addgrid.Cursor = Cursors.Hand;
            addgrid.Dock = DockStyle.Right;

            botton1.Controls.Add(addgrid);
            botton1.Visible = false;

            panel.Controls.Add(botton1);

            this.valid = true;

            buttonTelemetria.Text = "Telemetria";
            buttonTelemetria.Location = new Point(this.panel.Width - buttonTelemetria.Width + 3, this.panel.Height - this.buttonTelemetria.Height - 3);
        }

        private void fakeBlackHover(object sender, EventArgs e)
        {
            if (!createMode)
            {
                this.listener.hideOtherCamerasControls(this.id);
            }
        }
        private void celdaHover(object sender, EventArgs e)
        {
            if (!createMode)
            {
                this.listener.hideOtherCamerasControls(0);
            }

        }

        private void crearInnerGrilla(object sender, EventArgs e)
        {
            try
            {
                int cols = (int)colx.Value;
                int rows = (int)rowx.Value;

                panel.Controls.Clear();

                grid.CellBorderStyle = System.Windows.Forms.TableLayoutPanelCellBorderStyle.Single;
                grid.BackColor = Color.FromArgb(10, 10, 10);
                grid.ColumnCount = cols;
                grid.RowCount = rows;
                grid.Dock = DockStyle.Fill;


                for (int i = 0; i < cols; i++)
                {
                    grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100 / cols));
                }
                for (int i = 0; i < rows; i++)
                {
                    grid.RowStyles.Add(new RowStyle(SizeType.Percent, 100 / rows));
                }
                this.panel.Controls.Add(grid);


                top2.Visible = false;
                botton1.Visible = false;
                this.panel.Controls.Add(top1);
                this.panel.Controls.Add(this.bottompanel);

                //grid.BringToFront();
                gridcreated = true;
            }
            catch (Exception)
            {
            }
        }

        private void crearGrilla(object sender, EventArgs e)
        {
            //this.lblcolumnas.Visible = true;
            //this.lblfilas.Visible = true;
            //this.txtcolumnas.Visible = true;
            //this.txtfilas.Visible = true;

            num2.Visible = true;
            pictureBox2.Visible = true;
            num1.Visible = true;
            pictureBox1.Visible = true;
            this.botton1.Visible = true;
        }

        private void quitarFrame(object sender, EventArgs e)
        {
            this.valid = false;
            this.panel.Parent.Controls.Remove(this.panel);
        }

        private void panelDragEnter(object sender, DragEventArgs e)
        {
            if (!createMode)
            {
                e.Effect = DragDropEffects.Move;
            }
        }

        private void panel_DragDrop(object sender, DragEventArgs e)
        {
            if (!createMode)
            {
                if (this.iscuadrante == 0)
                {
                    try
                    {
                        TreeNode c = e.Data.GetData(e.Data.GetFormats()[0]) as TreeNode;
                        if (c != null)
                        {
                            int tag = (int)c.Tag;
                            listener.createNewReproductor(prioridad, tag);
                            hasreproductor = true;
                            this.fakeback.Visible = false;
                        }
                    }
                    catch (Exception)
                    {
                    }
                }
            }
        }

        private void panelSelected(object sender, EventArgs e)
        {
            if (!createMode)
            {
                this.listener.setFocusFromMaximized();
                if (this.iscuadrante == 0)
                {
                    if (!hasreproductor)
                    {
                        fakeback.Visible = true;
                        selected = 1;
                        listenerptz.PaintCelda(id, 0, this.displaypantalla);
                    }
                }
            }
        }

        public void deseleccionarcelda()
        {
            this.panel.Padding = new Padding(0);
        }


        internal void addInnerGridControls()
        {
            this.panel.Controls.Add(this.top2);
            this.panel.Controls.Add(this.top1);
        }
    }
}
