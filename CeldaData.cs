using PTZManagement.Clases;
using PTZManagement.Componentes;
using PTZManagement.ControladoresDB;
using PTZManagement.Interfaces;
using System;
using System.Collections.Generic;
using System.Windows.Forms;



namespace PTZManagement
{
    partial class CeldaData : Form
    {
        public int idcelda;
        public string displaypantalla;
        public int idselected;
        public int orden;//0 nuevo registro, 1 editar
        public Timer t = new Timer();
        public DBTelemetrias manager;
        public List<Telemetria> lista_telemetria = new List<Telemetria>();
        public InterfaceTelemetria listener;
        int idtelemetriaeditar;




        public CeldaData()
        {
            InitializeComponent();


            t.Interval = 14;
            t.Tick += delegate
            {
                if (this.Height >= 750)
                {
                    t.Stop();
                }
                else
                {
                    this.Height = this.Height + 100;
                }
            };
            manager = new DBTelemetrias();





        }

        private void loadTelemetries(int idcelda, string displaypantalla)
        {
            this.dataGridView1.Rows.Clear();
            lista_telemetria = manager.getTelemetriasCelda(idcelda, displaypantalla);
            if (lista_telemetria.Count == 0)
            {
            }
            else
            {
                foreach (Telemetria t in lista_telemetria)
                {
                    string tipo = "";
                    if (t.idtipo == 1)
                    {
                        tipo = "MQTT";
                    }
                    else if (t.idtipo == 2)
                    {
                        tipo = "MODBUS";
                    }
                    else if (t.idtipo == 3)
                    {
                        tipo = "MYSQL";
                    }
                    this.dataGridView1.Rows.Add(t.id, t.nombre, tipo, t.nombrevalor, t.origen, t.ruta, "Editar", "Eliminar", "Estilo");
                }
            }
        }

        internal void loadData(int idcelda, string displaypantalla)
        {
            this.idcelda = idcelda;
            this.displaypantalla = displaypantalla;
            loadTelemetries(idcelda, displaypantalla);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            t.Start();

            this.comboBox1.SelectedIndex = -1;
            this.orden = 0;
        }

        //private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    ComboBox var_ = (ComboBox)sender;
        //    if (var_.SelectedIndex == 0)
        //    {
        //        this.textBox7.Visible = true;
        //        this.comboBox2.Visible = false;
        //        //mqtt selected
        //        this.label14.Text = "Topico IE: dingtian/relay8714/out/dovalue";
        //        this.label15.Text = "Nombre del valor del topico IE: dovalue";
        //    }
        //    else if (var_.SelectedIndex == 1)
        //    {
        //        this.textBox7.Visible = false;
        //        this.comboBox2.Visible = true;
        //        //modbus selected
        //        this.label14.Text = "Numero del registro + 12288";
        //        this.label15.Text = "Tipo de registro";
        //    }
        //    else if (var_.SelectedIndex == 2)
        //    {
        //        this.textBox7.Visible = true;
        //        this.comboBox2.Visible = false;
        //        //sql selected
        //        this.label14.Text = "";
        //        this.label15.Text = "";
        //    }
        //}

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            DataGridView sendedgrid = (DataGridView)sender;
            if (sendedgrid.Columns[e.ColumnIndex] is DataGridViewColumn && e.RowIndex >= 0)
            {
                if (sendedgrid.Columns[e.ColumnIndex].HeaderText.Equals("Editar"))
                {
                    t.Start();
                    idtelemetriaeditar = (int)sendedgrid.Rows[e.RowIndex].Cells[0].Value;
                    foreach (Telemetria telemetria in this.lista_telemetria)
                    {
                        if (telemetria.id == idtelemetriaeditar)
                        {
                            this.idselected = telemetria.id;
                            this.idcelda = telemetria.idcelda;
                            this.displaypantalla = telemetria.displaypantalla;
                            this.textBox1.Text = telemetria.nombre;
                            int idtipo = telemetria.idtipo;
                            this.comboBox1.SelectedIndex = idtipo - 1;
                            this.textBox2.Text = telemetria.usuario;
                            this.textBox3.Text = telemetria.password;
                            this.textBox4.Text = telemetria.origen;
                            this.textBox5.Text = telemetria.nombrevalor;
                            this.textBox6.Text = telemetria.ruta;
                            if (idtipo == 2)
                            {
                                //mqtt
                                int valorvariable = Int32.Parse(telemetria.nombrevariable);
                                //this.comboBox2.SelectedIndex = valorvariable - 1;
                            }
                            else
                            {
                                this.textBox7.Text = telemetria.nombrevariable;
                            }
                        }
                        this.orden = 1;
                    }
                }
                else if (sendedgrid.Columns[e.ColumnIndex].HeaderText.Equals("Eliminar"))
                {
                    //eliminar telemetria
                    int ideliminar = (int)sendedgrid.Rows[e.RowIndex].Cells[0].Value;
                    manager.deleteTelemetria(ideliminar);
                    listener.removeTelemetria(ideliminar);
                    loadTelemetries(idcelda, displaypantalla);
                }
                else if (sendedgrid.Columns[e.ColumnIndex].HeaderText.Equals("Estilo"))
                {
                    int idt = (int)sendedgrid.Rows[e.RowIndex].Cells[0].Value;
                    EditTelemetriaTheme form = new EditTelemetriaTheme();
                    form.listener = listener;
                    foreach (Telemetria t in this.lista_telemetria)
                    {
                        if (idt == t.id)
                        {
                            form.telemetria = t;
                            break;
                        }
                    }
                    form.StartPosition = FormStartPosition.Manual;
                    form.TopMost = true;
                    form.loadLabelData();
                    form.ShowDialog();

                }
            }
        }

        //private void button4_Click(object sender, EventArgs e)
        //{
        //    this.Height = 382;
        //}

        //public void button3_Click(object sender, EventArgs e)
        //{
        //    if (this.orden == 0)
        //    {
        //        Telemetria telemetria = new Telemetria();
        //        telemetria.displaypantalla = this.displaypantalla;
        //        telemetria.idcelda = this.idcelda;
        //        telemetria.nombre = this.textBox1.Text;
        //        telemetria.idtipo = this.comboBox1.SelectedIndex + 1;
        //        telemetria.usuario = this.textBox2.Text;
        //        telemetria.password = this.textBox3.Text;
        //        telemetria.origen = this.textBox4.Text;
        //        telemetria.nombrevalor = this.textBox5.Text;
        //        telemetria.ruta = this.textBox6.Text;
        //        string nombrevariable;
        //        if (this.comboBox1.SelectedIndex + 1 == 2)
        //        {
        //            int n = this.comboBox2.SelectedIndex + 1;
        //            nombrevariable = n + "";
        //        }
        //        else
        //        {
        //            nombrevariable = this.textBox7.Text;
        //        }
        //        telemetria.nombrevariable = nombrevariable;
        //        telemetria.xpercentage = 50;
        //        this.manager.guardarTelemetria(telemetria);
        //        loadTelemetries(this.idcelda, this.displaypantalla);
        //        this.listener.addTelemetriaTomain(lista_telemetria[this.lista_telemetria.Count - 1]);
        //        this.Height = 382;
        //    }
        //    else
        //    {
        //        Telemetria telemetria = new Telemetria();
        //        telemetria.displaypantalla = this.displaypantalla;
        //        telemetria.idcelda = this.idcelda;
        //        telemetria.nombre = this.textBox1.Text;
        //        telemetria.idtipo = this.comboBox1.SelectedIndex + 1;
        //        telemetria.usuario = this.textBox2.Text;
        //        telemetria.password = this.textBox3.Text;
        //        telemetria.origen = this.textBox4.Text;
        //        telemetria.nombrevalor = this.textBox5.Text;
        //        telemetria.ruta = this.textBox6.Text;
        //        telemetria.xpercentage = 50;

        //        string nombrevariable;
        //        if (this.comboBox1.SelectedIndex + 1 == 2)
        //        {
        //            int n = this.comboBox2.SelectedIndex + 1;
        //            nombrevariable = n + "";
        //        }
        //        else
        //        {
        //            nombrevariable = this.textBox7.Text;
        //        }
        //        telemetria.nombrevariable = nombrevariable;
        //        telemetria.id = idtelemetriaeditar;
        //        this.manager.updateTelemetria(telemetria);
        //        loadTelemetries(this.idcelda, this.displaypantalla);
        //        this.listener.editTelemetria(telemetria);
        //        this.Height = 382;
        //    }
        //}


        //public void dataMysql()
        //{

        //    //Conexión a la base de datos
        //    string connectionString = "server=NombreDeServidor;user=Usuario;password=Contraseña;database=NombreDeBaseDeDatos;";
        //    using MySqlConnection conexion = new MySqlConnection(connectionString);

        //    //Abrimos la conexión
        //    conexion.Open();

        //    //Obtenemos la acción seleccionada por el usuario en el ComboBox
        //    string accionSeleccionada = comboBoxAccion.SelectedItem.ToString();

        //    //Consulta a realizar
        //    string consulta = "";
        //    switch (accionSeleccionada)
        //    {
        //        case "Seleccionar":
        //            consulta = "SELECT * FROM nombreTabla WHERE campo = @valor";
        //            break;
        //        case "Actualizar":
        //            consulta = "UPDATE nombreTabla SET campo = @valorNuevo WHERE campo = @valorAnterior";
        //            break;
        //        case "Eliminar":
        //            consulta = "DELETE FROM nombreTabla WHERE campo = @valor";
        //            break;
        //        default:
        //            MessageBox.Show("Debe seleccionar una acción válida.");
        //            return;
        //    }

        //    //Creamos un objeto MySqlCommand con la consulta y la conexión
        //    using MySqlCommand comando = new MySqlCommand(consulta, conexion);

        //    //Asignamos valores a los parámetros de la consulta según la acción seleccionada
        //    switch (accionSeleccionada)
        //    {
        //        case "Seleccionar":
        //        case "Eliminar":
        //            comando.Parameters.AddWithValue("@valor", "valorBuscado");
        //            break;
        //        case "Actualizar":
        //            comando.Parameters.AddWithValue("@valorAnterior", "valorAnterior");
        //            comando.Parameters.AddWithValue("@valorNuevo", "valorNuevo");
        //            break;
        //    }

        //    //Ejecutamos la consulta y almacenamos el resultado en un objeto MySqlDataReader
        //    using MySqlDataReader resultado = comando.ExecuteReader();

        //    //Recorremos el resultado y lo mostramos en la consola
        //    while (resultado.Read())
        //    {
        //        Console.WriteLine(resultado.GetString(0));
        //    }

        //    //Cerramos la conexión
        //    conexion.Close();
        //}

        //public void LecturaModbusTCP()
        //{

        //}

        //private void guna2Panel3_Paint(object sender, PaintEventArgs e)
        //{

        //}
    }
}


