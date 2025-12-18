using Guna.UI2.WinForms;
using PTZManagement.Clases;
using PTZManagement.ControladoresDB;
using PTZManagement.Interfaces;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace PTZManagement.CustomUserControls
{
    internal partial class CreacionGrillas : UserControl
    {
        InterfaceManagePantallas listener;
        DBGrilla manager = new DBGrilla();
        List<Grilla> lista_grillasdb = new List<Grilla>();
        List<Grilla> lista_grillasembededdb = new List<Grilla>();
        List<Celda> lista_celdasdb = new List<Celda>();
        List<ConexionGrillaEmbededCelda> lista_conexion_grillas_embeded = new List<ConexionGrillaEmbededCelda>();
        int idgrillaselected = 0;
        Boolean deletemode;

        public CreacionGrillas(InterfaceManagePantallas listener)
        {
            this.listener = listener;
            InitializeComponent();
            loadGrillas();
        }
        Point xyRectangle;
        Point endxYRectangle;
        Rectangle rect;
        Point initPoint;
        Point endPoint;
        bool creating;
        bool selecting;
        List<Celda> celdas = new List<Celda>();

        private void loadGrillas()
        {
            this.lista_grillasdb = manager.getGrillas();
            this.lista_grillasembededdb = manager.getGrillasEmbeded();
            this.lista_celdasdb = manager.getCeldas();
            this.lista_conexion_grillas_embeded = manager.getConexionGrillasEmbeded();
            this.comboBox1.DataSource = lista_grillasdb;
            this.comboBox1.DisplayMember = "nombre";
            this.comboBox1.SelectedIndex = -1;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            SetDoubleBuffered(this.tableLayoutPanel1);
            NumRow.Value = 2;
            NumCol.Value = 2;
        }

        private void MainGrid_Paint(object sender, PaintEventArgs e)
        {
            if (this.rect != null)
            {
                e.Graphics.DrawRectangle(Pens.SteelBlue, GetRect());
            }
        }

        private Rectangle GetRect()
        {
            rect = new Rectangle();
            rect.X = Math.Min(xyRectangle.X, endxYRectangle.X);
            rect.Y = Math.Min(xyRectangle.Y, endxYRectangle.Y);
            rect.Width = Math.Abs(xyRectangle.X - endxYRectangle.X);
            rect.Height = Math.Abs(xyRectangle.Y - endxYRectangle.Y);
            return rect;
        }

        private void MainGrid_MouseMove(object sender, MouseEventArgs e)
        {
            if (this.selecting)
            {
                this.endxYRectangle = e.Location;
                Refresh();
            }
        }

        private void MainGrid_MouseDown(object sender, MouseEventArgs e)
        {
            selecting = true;
            this.xyRectangle = e.Location;
            if (this.creating)
            {
                this.initPoint = e.Location;
            }
        }

        private void MainGrid_MouseUp(object sender, MouseEventArgs e)
        {
            selecting = false;
            this.xyRectangle = new Point(-1, -1);
            this.endxYRectangle = new Point(-1, -1);
            //testTLP(tableLayoutPanel1, e.Location);
            if (creating)
            {
                this.endPoint = e.Location;
                //calculo de ubicacion en rows y cols
                int nrows = this.tableLayoutPanel1.RowCount;
                int ncols = this.tableLayoutPanel1.ColumnCount;
                int gridheight = this.tableLayoutPanel1.Height;
                int gridwidth = this.tableLayoutPanel1.Width;
                var cellheight = gridheight / nrows;
                var cellwidth = gridwidth / ncols;
                //primero se obtiene la celda inicial
                int panelcol = 0;
                int panelcolspan = 0;

                for (int i = 0; i < ncols; i++)
                {
                    //columna inicio
                    if (this.initPoint.X >= cellwidth * (i) && this.initPoint.X <= cellwidth * (i + 1))
                    {
                        panelcol = i;
                    }
                    if (this.endPoint.X >= cellwidth * (i) && this.endPoint.X <= cellwidth * (i + 1))
                    {
                        int panelcolfin = i;
                        panelcolspan = panelcolfin - panelcol;
                    }
                }
                int panelrow = 0;
                int panelrowspan = 0;
                for (int i = 0; i < nrows; i++)
                {
                    //fila inicio
                    if (this.initPoint.Y >= cellheight * (i) && this.initPoint.Y <= cellheight * (i + 1))
                    {
                        panelrow = i;
                    }
                    if (this.endPoint.Y >= cellheight * (i) && this.endPoint.Y <= cellheight * (i + 1))
                    {
                        int panelrowfin = i;
                        panelrowspan = panelrowfin - panelrow;
                    }
                }
                Celda celda = new Celda(null);
                celda.createMode = true;
                celda.rowspan = panelrowspan + 1;
                celda.colspan = panelcolspan + 1;
                celda.rowini = panelrow;
                celda.colini = panelcol;
                celda.addInnerGridControls();
                this.celdas.Add(celda);
                this.tableLayoutPanel1.Controls.Add(celdas[celdas.Count - 1].panel, panelcol, panelrow);
                this.tableLayoutPanel1.SetColumnSpan(celdas[celdas.Count - 1].panel, panelcolspan + 1);
                this.tableLayoutPanel1.SetRowSpan(celdas[celdas.Count - 1].panel, panelrowspan + 1);
            }
            creating = false;
            tableLayoutPanel1.Invalidate();
            tableLayoutPanel1.Refresh();
            this.btnCelda.Text = "Crear Celda";
        }

        public static void SetDoubleBuffered(Control c)
        {
            if (SystemInformation.TerminalServerSession)
            {
                return;
            }
            System.Reflection.PropertyInfo aProp = typeof(Control).GetProperty("DoubleBuffered",
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            aProp.SetValue(c, true, null);
        }

        private void tableLayoutPanel1_CellPaint(object sender, TableLayoutCellPaintEventArgs e)
        {
        }

        private void ajustarGrilla()
        {
            if (this.deletemode)
            {
                this.btnCelda.Enabled = false;
                this.btnGrabar.Enabled = false;
            }
            else
            {
                this.btnCelda.Enabled = true;
                this.btnGrabar.Enabled = true;
            }
            try
            {
                this.tableLayoutPanel1.RowStyles.Clear();
                this.tableLayoutPanel1.ColumnStyles.Clear();
                int cols = (int)NumCol.Value;
                int rows = (int)NumRow.Value;
                this.tableLayoutPanel1.ColumnCount = cols;
                this.tableLayoutPanel1.RowCount = rows;
                for (int i = 0; i < cols; i++)
                {
                    this.tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100 / cols));
                }
                for (int i = 0; i < rows; i++)
                {
                    this.tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100 / rows));
                }
            }
            catch (Exception)
            {
                Console.WriteLine("Error ajustando grilla");
            }
        }

        private void NumCol_ValueChanged(object sender, EventArgs e)
        {
            ajustarGrilla();
        }

        private void NumRow_ValueChanged(object sender, EventArgs e)
        {
            ajustarGrilla();
        }

        private void btnCelda_Click(object sender, EventArgs e)
        {
            if (!creating)
            {
                creating = true;
                this.btnCelda.Text = "Cancelar";
            }
            else
            {
                this.btnCelda.Text = "Crear Celda";
                creating = false;
            }
        }

        private void btnGrabar_Click(object sender, EventArgs e)
        {
            string nombre = this.txtNombre.Text;

            if (!grilla_unica(nombre))
            {
                if (!nombre.Equals("") && nombre != null)
                {
                    Grilla grilla = new Grilla();
                    grilla.nombre = this.txtNombre.Text;
                    grilla.filas = (int)NumRow.Value;
                    grilla.columnas = (int)NumCol.Value;
                    grilla.embeded = 0;
                    this.manager.crearGrilla(grilla);
                    int idlastgrilla = manager.getLastGrilla();
                    //da orden a las celdas y elimina las que no pertenecen a la grilla
                    List<Celda> mimeList = new List<Celda>();
                    for (int rows = 0; rows < this.tableLayoutPanel1.RowCount; rows++)
                    {
                        for (int cols = 0; cols < this.tableLayoutPanel1.ColumnCount; cols++)
                        {
                            var itemInCell = this.tableLayoutPanel1.GetControlFromPosition(cols, rows);
                            if (itemInCell == null)
                            {
                                Celda celda = new Celda(null);
                                celda.rowspan = 0;
                                celda.colspan = 0;
                                celda.colini = cols;
                                celda.rowini = rows;
                                celda.idgrilla = idlastgrilla;
                                Console.WriteLine("empty cell");
                                mimeList.Add(celda);
                            }
                            else
                            {
                                foreach (Celda celda in this.celdas)
                                {
                                    if (celda.valid)
                                    {
                                        if (itemInCell == celda.panel)
                                        {
                                            Console.WriteLine("Panel found");
                                            //save panel
                                            if (!celda.addedtomime)
                                            {
                                                celda.idgrilla = idlastgrilla;
                                                celda.addedtomime = true;
                                                mimeList.Add(celda);
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                    int prioridad = 1;
                    //save celdas in bd
                    Boolean created = false;
                    foreach (Celda celda in mimeList)
                    {
                        if (celda.gridcreated)
                        {
                            celda.iscuadrante = 1;
                            this.manager.crearCelda(celda);
                            //creacion subgrilla
                            TableLayoutPanel grid = celda.grid;
                            Grilla subgrilla = new Grilla();
                            subgrilla.columnas = grid.ColumnCount;
                            subgrilla.filas = grid.RowCount;
                            subgrilla.embeded = 1;
                            subgrilla.nombre = "EmbededGrid";
                            manager.crearGrilla(subgrilla);
                            int idsubgrilla = manager.getLastGrilla();
                            int idlastcelda = manager.getLastCelda();
                            int rows = grid.RowCount;
                            int cols = grid.ColumnCount;
                            //crea celdas de subgrilla
                            for (int i = 0; i < rows; i++)
                            {
                                for (int ii = 0; ii < cols; ii++)
                                {
                                    Celda subcelda = new Celda(null);
                                    subcelda.rowini = i;
                                    subcelda.colini = ii;
                                    subcelda.idgrilla = idsubgrilla;
                                    subcelda.prioridad = prioridad;
                                    manager.crearCelda(subcelda);
                                    prioridad++;
                                }
                            }
                            created = manager.createConectionEmbededGrid(idlastcelda, idsubgrilla);
                        }
                        else
                        {
                            celda.prioridad = prioridad;
                            this.manager.crearCelda(celda);
                            prioridad++;
                        }
                    }
                    listener.notifyNewGridCreated();
                    this.deletemode = false;
                    this.idgrillaselected = -1;
                    loadGrillas();
                    ajustarGrilla();

                    Guna2MessageDialog guna = new Guna2MessageDialog();
                    guna.Buttons = MessageDialogButtons.OK;
                    guna.Icon = MessageDialogIcon.Information;
                    guna.Text = "La nueva Grilla " + this.txtNombre.Text;
                    guna.Caption = "Registro Exitoso!";
                    guna.Style = MessageDialogStyle.Dark;


                    if (guna.Show() == DialogResult.OK)
                    {
                        txtNombre.Text = "";
                        NumCol.Value = 2;
                        NumRow.Value = 2;

                        txtNombre.BorderColor = Color.FromArgb(0, 113, 197);
                        txtNombre.PlaceholderForeColor = Color.WhiteSmoke;
                        txtNombre.Text = "";
                        txtNombre.PlaceholderText = "";
                        txtNombre.Focus();

                        return;
                    }


                }
                else
                {
                    // var confirmResult = MessageBox.Show("Debe ingresar un nombre.", "Error!", MessageBoxButtons.OK);

                    txtNombre.BorderColor = Color.Red;
                    txtNombre.PlaceholderForeColor = Color.Red;
                    txtNombre.Text = "";
                    txtNombre.PlaceholderText = "Nombre de la Grilla";
                    txtNombre.Focus();


                }
            }
            else
            {
                txtNombre.BorderColor = Color.Red;
                txtNombre.PlaceholderForeColor = Color.Red;
                txtNombre.Text = "";
                txtNombre.PlaceholderText = "Grilla ya existe";
                txtNombre.Focus();
            }

        }

        private bool grilla_unica(string nombre_grilla)
        {
            // Osd osd = this.lista_osd.Find(item => item.id == idosd);
            bool existe = lista_grillasdb.Any(item => item.nombre == nombre_grilla);
            return existe;
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            reset();
        }

        private void reset()
        {
            this.celdas.Clear();
            this.tableLayoutPanel1.Controls.Clear();
            this.deletemode = false;
            ajustarGrilla();
            loadGrillas();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (this.comboBox1.SelectedValue != null)
            {

                Guna2MessageDialog guna = new Guna2MessageDialog();
                guna.Buttons = MessageDialogButtons.YesNo;
                guna.Icon = MessageDialogIcon.Warning;
                guna.Text = "¿Desea eliminar esta Grilla?";
                guna.Caption = "Confirmación";
                guna.Style = MessageDialogStyle.Dark;



                if (guna.Show() == DialogResult.Yes)
                {
                    this.manager.deleteGrilla(this.idgrillaselected);
                    this.manager.deleteCeldasGrilla(this.idgrillaselected);


                    this.ajustarGrilla();
                    this.listener.notifyNewGridCreated();

                    //var data = dataGridViewCamaras.Rows[e.RowIndex].DataBoundItem;
                    //dataGridViewCamaras.Rows.RemoveAt(e.RowIndex);
                    //Console.WriteLine(lista_camaras);
                    reset();
                    return;
                }



            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void configureGrilla()
        {
            this.tableLayoutPanel1.Controls.Clear();
            this.tableLayoutPanel1.RowStyles.Clear();
            this.tableLayoutPanel1.ColumnStyles.Clear();
            int columnas = 0;
            int filas = 0;

            foreach (Grilla grilla in this.lista_grillasdb)
            {
                if (grilla.id == this.idgrillaselected)
                {
                    columnas = grilla.columnas;
                    filas = grilla.filas;

                }
            }
            this.tableLayoutPanel1.ColumnCount = columnas;
            this.tableLayoutPanel1.RowCount = filas;
            this.tableLayoutPanel1.AllowDrop = true;
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            for (int i = 0; i < columnas; i++)
            {
                float percentage = 100 / columnas;
                this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, percentage));
            }
            for (int i = 0; i < filas; i++)
            {
                float percentage = 100 / filas;
                this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, percentage));
            }
        }

        private void loadFrames()
        {
            foreach (Celda celda in this.lista_celdasdb)
            {
                if (celda.idgrilla == this.idgrillaselected)
                {
                    celda.createMode = true;

                    tableLayoutPanel1.Controls.Add(celda.panel, celda.colini, celda.rowini);
                    if (celda.colspan > 0)
                    {
                        this.tableLayoutPanel1.SetColumnSpan(celda.panel, celda.colspan);
                    }
                    if (celda.rowspan > 0)
                    {
                        this.tableLayoutPanel1.SetRowSpan(celda.panel, celda.rowspan);
                    }

                    //verifica si la celda tiene una sub grilla
                    if (celda.iscuadrante == 1)
                    {
                        celda.panel.BackColor = Color.FromArgb(5, 5, 5);

                        foreach (ConexionGrillaEmbededCelda conexion in this.lista_conexion_grillas_embeded)
                        {
                            if (conexion.idcelda == celda.id)
                            {
                                foreach (Grilla embededgrid in this.lista_grillasembededdb)
                                {
                                    if (conexion.idgrilla == embededgrid.id)
                                    {
                                        //creacion grilla interna o cuadrante
                                        celda.panel.Padding = new Padding(8);

                                        //metodo donde se construye la subgrilla

                                        embededgrid.buildGridOnCreate();
                                        celda.panel.Controls.Add(embededgrid.grid);
                                        //se agregan celdas a la subgrilla
                                        foreach (Celda innercelda in this.lista_celdasdb)
                                        {

                                            if (innercelda.idgrilla == embededgrid.id)
                                            {
                                                innercelda.createMode = true;
                                                embededgrid.grid.Controls.Add(innercelda.panel, innercelda.colini, innercelda.rowini);
                                                innercelda.panel.BringToFront();

                                            }
                                        }


                                    }
                                }


                            }
                        }
                    }



                }
            }
        }

        private void comboBox1_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                if (this.comboBox1.SelectedValue != null)
                {
                    this.idgrillaselected = ((Grilla)comboBox1.SelectedItem).id;
                    configureGrilla();
                    loadFrames();
                    deletemode = true;
                    this.btnCelda.Enabled = false;
                    this.btnGrabar.Enabled = false;
                }
                else
                {
                    this.btnCelda.Enabled = true;
                    this.btnGrabar.Enabled = true;
                }
            }
            catch (Exception)
            {
                Console.WriteLine("Load initial grid crud");
            }
        }
    }
}
