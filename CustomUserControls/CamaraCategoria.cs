using Guna.UI2.WinForms;
using PTZManagement.Interfaces;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace PTZManagement.CustomUserControls
{
    internal partial class CamaraCategoria : UserControl
    {
        public int idcamara;
        // public int idcategoria;
        public int estado;
        public string nombrecamara = "";
        Guna2TileButton btn = new Guna2TileButton();
        int totalconexiones = 0;

        public ContextMenuStrip contextMenuStrip = new();
        public ToolStripMenuItem maximizarCamara = new();
        public ToolStripMenuItem cerrarStreams = new();
        public ToolStripMenuItem mostrarptz = new();

        public InterfaceManagePantallas listener;

        public CamaraCategoria(Boolean ptz)
        {
            InitializeComponent();
            btn.BorderRadius = 7;
            btn.BackColor = Color.Transparent;
            btn.Size = new Size(100, 100);

            btn.Dock = DockStyle.Left;
            btn.ForeColor = Color.White;
            btn.TextTransform = Guna.UI2.WinForms.Enums.TextTransform.UpperCase;
            btn.TextAlign = HorizontalAlignment.Center;
            btn.Cursor = Cursors.Hand;
            btn.BorderThickness = 2;
            btn.BorderStyle = System.Drawing.Drawing2D.DashStyle.Solid;
            btn.FillColor = Color.FromArgb(32, 32, 32);
            btn.Text = nombrecamara;
            btn.BorderColor = Color.FromArgb(15, 15, 15);
            btn.MouseClick += identificarCelda;
            this.Controls.Add(btn);

            btn.ContextMenuStrip = contextMenuStrip;
            maximizarCamara.Text = "Maximizar";
            maximizarCamara.MouseUp += MaximizeCamaras;

            cerrarStreams.Text = "Cerrar Streams";
            cerrarStreams.MouseUp += cerraStreamsCamara;

            mostrarptz.Text = "Usar Ptz";
            mostrarptz.MouseUp += mostrarPtzCamaraOnline;

            contextMenuStrip.Items.Add(maximizarCamara);
            contextMenuStrip.Items.Add(cerrarStreams);
            if (ptz)
            {
                contextMenuStrip.Items.Add(mostrarptz);
            }
        }

        private void mostrarPtzCamaraOnline(object sender, MouseEventArgs e)
        {
            listener.mostrarPtz(idcamara);
        }

        private void cerraStreamsCamara(object sender, MouseEventArgs e)
        {
            listener.cerrarStreamsCamara(idcamara);
        }

        private void identificarCelda(object sender, MouseEventArgs e)
        {
            listener.IdentificarCelda(idcamara);
        }

        private void MaximizeCamaras(object sender, MouseEventArgs e)
        {
            listener.maximizarCamara(idcamara);
        }

        public void setEstado(int estado)
        {
            if (this.estado != estado)
            {
                if (estado == 1)
                {
                    btn.BorderColor = Color.MediumSeaGreen;
                }
                else if (estado > 1)
                {
                    btn.BorderColor = Color.FromArgb(0, 113, 197);
                }
                else
                {
                    btn.BorderColor = Color.FromArgb(32, 32, 32);
                }
                this.estado = estado;
            }
        }

        internal void setNombre(string nombre)
        {
            if (!this.nombrecamara.Equals(nombre))
            {
                this.nombrecamara = nombre;
                this.btn.Text = nombre;
            }
        }

        internal void setTotalConexiones(int countercamaras)
        {
            if (totalconexiones != countercamaras)
            {
                this.btn.Text = this.nombrecamara + " (" + countercamaras + ")";
                this.totalconexiones = countercamaras;
            }

            if (countercamaras == 1)
            {
                btn.BorderColor = Color.FromArgb(0, 113, 197);
            }
            else if (countercamaras > 1)
            {
                btn.BorderColor = Color.Chocolate;
            }
            else
            {
                btn.BorderColor = Color.FromArgb(32, 32, 32);
            }
        }
    }
}

