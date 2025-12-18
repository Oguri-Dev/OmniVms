using Guna.UI2.WinForms;
using PTZManagement.Clases;
using PTZManagement.ControladoresDB;
using PTZManagement.Interfaces;
using System;
using System.Drawing;
using System.IO;
using System.Net;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace PTZManagement.Componentes
{
    internal class Dispositivo
    {
        DBDispositivos managerDispositivos = new DBDispositivos();

        public InterfaceDispositivos Listener;

        public int id;
        public int tipo;
        public string ip;
        public string nombre;

        public Boolean estado;
        public Panel background;

        public Boolean init;
        int ping = -1;

        public Panel left;
        public Panel left2;
        public Panel fill;
        public Panel right;
        public Panel right2;
        public Panel btn;

        public PictureBox pic;
        public Label lblNombre;
        public Label lblms;
        public Label lblestado;
        public Label lblip;

        public Guna2ImageButton btnEliminar;
        public Guna2ImageButton btnModificar;
        public Guna2ImageButton btnGrabar;

        public Guna2TextBox txtNombre;
        public Guna2TextBox txtIp;

        int modificando = 0;

        public Dispositivo()
        {
            try
            {
                background = new Panel();
                background.Padding = new Padding(5);
                background.Dock = DockStyle.Top;
                background.BackColor = Color.FromArgb(32, 32, 32);
                background.Width = 500;
                background.Height = 90;


                //paneles

                left = new Panel();
                left.Dock = DockStyle.Left;
                left.Padding = new Padding(5, 5, 5, 5);
                left.BackColor = Color.FromArgb(35, 35, 35);
                left.Width = 70;

                left2 = new Panel();
                left2.Dock = DockStyle.Left;
                left2.Padding = new Padding(0, 0, 5, 0);
                left2.BackColor = Color.FromArgb(35, 35, 35);
                left2.Width = 130;

                right2 = new Panel();
                right2.Dock = DockStyle.Left;
                right2.Padding = new Padding(0, 0, 5, 0);
                right2.BackColor = Color.FromArgb(35, 35, 35);
                right2.Width = 180;

                fill = new Panel();
                fill.Dock = DockStyle.Fill;
                fill.Padding = new Padding(0, 0, 5, 0);
                fill.BackColor = Color.FromArgb(35, 35, 35);
                fill.Width = 200;

                right = new Panel();
                right.Dock = DockStyle.Right;
                right.Padding = new Padding(0, 0, 5, 0);
                right.BackColor = Color.FromArgb(35, 35, 35);
                right.Width = 80;

                btn = new Panel();
                btn.Dock = DockStyle.Right;
                btn.Padding = new Padding(0, 0, 5, 0);
                btn.BackColor = Color.FromArgb(35, 35, 35);
                btn.Width = 100;

                //Objetos internos

                pic = new PictureBox();
                pic.Size = new Size(60, 60);
                pic.SizeMode = PictureBoxSizeMode.Zoom;
                string imagePath = Path.Combine(Application.StartupPath, "images\\icons\\icons8-server-syncing-loop.png");
                pic.Image = Image.FromFile(imagePath);
                pic.Dock = DockStyle.Fill;

                left.Controls.Add(pic);

                lblestado = new Label();
                lblestado.Dock = DockStyle.Fill;
                lblestado.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                lblestado.ForeColor = Color.RoyalBlue;
                lblestado.Text = "Conectando...";
                lblestado.TextAlign = ContentAlignment.MiddleLeft;
                left2.Controls.Add(lblestado);

                txtNombre = new Guna2TextBox();
                txtNombre.Dock = DockStyle.Left;
                txtNombre.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                txtNombre.ForeColor = Color.RoyalBlue;
                txtNombre.Text = this.nombre;
                txtNombre.TextAlign = HorizontalAlignment.Left;
                txtNombre.ReadOnly = true;
                txtNombre.FillColor = Color.FromArgb(35, 35, 35);
                txtNombre.Style = Guna.UI2.WinForms.Enums.TextBoxStyle.Material;
                txtNombre.BorderColor = Color.FromArgb(35, 35, 35);

                fill.Controls.Add(txtNombre);

                lblms = new Label();
                lblms.Dock = DockStyle.Fill;
                lblms.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                lblms.ForeColor = Color.RoyalBlue;
                lblms.Text = "-";
                lblms.TextAlign = ContentAlignment.MiddleLeft;

                right.Controls.Add(lblms);

                txtIp = new Guna2TextBox();
                txtIp.Dock = DockStyle.Fill;
                txtIp.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                txtIp.ForeColor = Color.RoyalBlue;
                txtIp.Text = this.ip;
                txtIp.TextAlign = HorizontalAlignment.Left;
                txtIp.ReadOnly = true;
                txtIp.FillColor = Color.FromArgb(35, 35, 35);
                txtIp.Style = Guna.UI2.WinForms.Enums.TextBoxStyle.Material;
                txtIp.BorderColor = Color.FromArgb(35, 35, 35);

                right2.Controls.Add(txtIp);

                background.Controls.Add(fill);
                background.Controls.Add(right2);
                background.Controls.Add(right);
                background.Controls.Add(btn);
                background.Controls.Add(left2);
                background.Controls.Add(left);

                btnEliminar = new Guna2ImageButton();
                string imagePath2 = Path.Combine(Application.StartupPath, "images\\icons\\icons8-remove.png");
                btnEliminar.Image = Image.FromFile(imagePath2);
                btnEliminar.Size = new Size(33, 33);
                btnEliminar.ImageSize = new Size(30, 30);
                btnEliminar.Dock = DockStyle.Right;
                string imagePath4 = Path.Combine(Application.StartupPath, "images\\icons\\icons8-remove-files.png");
                btnEliminar.HoverState.Image = Image.FromFile(imagePath4);
                btnEliminar.HoverState.ImageSize = new Size(33, 33);
                btnEliminar.Click += MsjElimnar;
                btnEliminar.Visible = true;

                btnModificar = new Guna2ImageButton();
                string imagePath3 = Path.Combine(Application.StartupPath, "images\\icons\\icons8-internal-settings.png");
                btnModificar.Image = Image.FromFile(imagePath3);
                btnModificar.Size = new Size(33, 33);
                btnModificar.ImageSize = new Size(30, 30);
                btnModificar.Dock = DockStyle.Right;
                string imagePath5 = Path.Combine(Application.StartupPath, "images\\icons\\icons8-internal-settings-and.png");
                btnModificar.HoverState.Image = Image.FromFile(imagePath5);
                btnModificar.HoverState.ImageSize = new Size(33, 33);
                btnModificar.Click += MsjModificar;
                btnModificar.Visible = true;


                btnGrabar = new Guna2ImageButton();
                string imagePath6 = Path.Combine(Application.StartupPath, "images\\icons\\icons8-add.png");
                btnGrabar.Image = Image.FromFile(imagePath6);
                btnGrabar.ImageSize = new Size(30, 30);
                btnGrabar.Size = new Size(33, 33);
                btnGrabar.Dock = DockStyle.Right;
                string imagePath7 = Path.Combine(Application.StartupPath, "images\\icons\\icons8-add-more.png");
                btnGrabar.HoverState.Image = Image.FromFile(imagePath7);
                btnGrabar.HoverState.ImageSize = new Size(33, 33);
                btnGrabar.Click += MsjGrabar;
                btnGrabar.Visible = false;

                btn.Controls.Add(btnEliminar);
                btn.Controls.Add(btnModificar);
                btn.Controls.Add(btnGrabar);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        internal void setConnected()
        {
            try
            {
                //this.background.BackColor = Color.Green;
                String p = "" + this.ping;
                if (ping == 0)
                {
                    p = "<1";
                }
                Color conec = Color.MediumSeaGreen;

                this.lblms.Text = p + "ms";
                this.lblms.ForeColor = conec;
                this.txtIp.BorderColor = Color.FromArgb(35, 35, 35);
                this.lblestado.Text = "Contectado";
                this.lblestado.ForeColor = conec;
                this.txtNombre.Text = this.nombre;
                this.txtIp.Text = this.ip;

                pic.Image.Dispose();
                string imagePath = Path.Combine(Application.StartupPath, "images\\icons\\icons8-server-checked.png");
                pic.Image = Image.FromFile(imagePath);

                estado = true;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        internal void setDisconnected()
        {
            try
            {
                if (estado || !init)
                {
                    Color conec = Color.FromArgb(48, 48, 48);

                    this.txtIp.ForeColor = conec;
                    this.txtIp.BorderColor = Color.DarkRed;

                    this.txtNombre.ForeColor = conec;
                    this.txtNombre.BorderColor = Color.DarkRed;

                    this.lblestado.Text = "Desconectado";
                    this.lblestado.ForeColor = conec;

                    this.txtNombre.Text = this.nombre;
                    this.txtIp.Text = this.ip;

                    pic.Image.Dispose();
                    string imagePath = Path.Combine(Application.StartupPath, "images\\icons\\icons8-offline-server.png");
                    pic.Image = Image.FromFile(imagePath);

                    btnModificar.Visible = true;
                    btnEliminar.Visible = true;

                    estado = false;
                    init = true;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        internal void setPing(int ping)
        {
            try
            {
                if (modificando == 0)
                {
                    if (this.ping != ping)
                    {
                        this.ping = ping;
                        if (ping < 0)
                        {
                            this.setDisconnected();
                        }
                        else
                        {
                            if (ping >= 0)
                            {
                                this.setConnected();
                            }
                        }
                    }
                    else
                    {
                        if (ping < 0)
                        {
                            this.setDisconnected();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        private void MsjElimnar(object sender, EventArgs e)
        {
            if (MaterialMessageBox.Show("Esta Seguro de eliminar este equipo " + this.nombre, "Eliminar equipo IP:  " + this.ip, MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                //ejecutar la eliminacion del dispo y actualizar lista
                managerDispositivos.deleteDispositivo(this.id);
                this.Listener.recargarInterfazDispositivos();
            }
        }

        private void MsjModificar(object sender, EventArgs e)
        {
            modificando = 1;
            this.txtIp.ReadOnly = false;
            this.txtIp.ForeColor = Color.Silver;
            this.txtIp.BorderColor = Color.FromArgb(0, 113, 197);

            this.txtNombre.ReadOnly = false;
            this.txtNombre.ForeColor = Color.Silver;
            this.txtNombre.BorderColor = Color.FromArgb(0, 113, 197);

            this.btnModificar.Visible = false;
            this.btnGrabar.Visible = true;
        }

        private void MsjGrabar(object sender, EventArgs e)
        {

            string iptxt = txtIp.Text;
            string nombretxt = txtNombre.Text;
            //grabar
            if (!String.IsNullOrWhiteSpace(iptxt))
            {
                Regex.Replace(iptxt, @"\s+", String.Empty);

                if (!CheckIPValid(iptxt))
                {
                    MessageBox.Show("Ingrese IP Valida", "Error", MessageBoxButtons.OK);
                }
                else
                {
                    if (!String.IsNullOrWhiteSpace(nombretxt))
                    {
                        managerDispositivos.updateDispositivo(this.id, txtIp.Text, txtNombre.Text);
                        modificando = 0;
                        this.Listener.recargarInterfazDispositivos();
                    }
                    else
                    {
                        MessageBox.Show("Ingrese el nombre del dispositivo", "Error", MessageBoxButtons.OK);
                    }
                }
            }
            else
            {
                if (MaterialMessageBox.Show("* Campos Obligatorios", "Rellene todos los campos del Dispositivo  ", MessageBoxButtons.OK) == DialogResult.OK)
                {
                }
            }
        }

        public static bool CheckIPValid(string strIP)
        {
            IPAddress result = null;
            return
                !String.IsNullOrEmpty(strIP) &&
                IPAddress.TryParse(strIP, out result);
        }
    }
}
