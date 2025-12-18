using PTZManagement.Clases;
using PTZManagement.ControladoresDB;
using PTZManagement.Interfaces;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Management;
using System.Net.Mail;
using System.Text.RegularExpressions;
using System.Windows.Forms;
//using System.Threading;

namespace PTZManagement
{
    public partial class Login : Form, InterfaceSesion
    {
        Screen[] screens;
        public static int tipousuario;
        List<Usuario> lista_usuarios = new List<Usuario>();
        DBUsuario managerUsuario = new DBUsuario();
        public int idUsuario = 0;
        Main main;

        public Login()
        {
            InitializeComponent();

            screens = Screen.AllScreens;
            foreach (var screenItem in screens)
            {
                var result = Convert.ToInt32(Regex.Replace(screenItem.DeviceName, "[^0-9]", ""));
                Console.WriteLine(result);
                var index = Convert.ToInt32(Regex.Replace(Screen.FromControl(this).DeviceName, "[^0-9]", ""));
                if (result == index)
                {
                    Console.WriteLine("  This is the current screen");
                }
            }
            Screen screen = Screen.FromControl(this);
            //centrar objetos
            this.Resize += new EventHandler(loginResize);
        }

        private void loginResize(object sender, EventArgs e)
        {
            pnlLogin.Location = new Point(pnlFill.Width / 2 - pnlLogin.Width / 2, pnlFill.Height / 2 - pnlLogin.Height / 2 - 150);
            txtClock.Location = new Point(pnlHead.Width / 2 - txtClock.Width / 2, 7);
            pnlMSJ.Size = new Size(this.Width, this.Height);
            pnlInteriorMSJ.Location = new Point(pnlMSJ.Width / 2 - pnlInteriorMSJ.Width / 2, pnlMSJ.Height / 2 - pnlInteriorMSJ.Height / 2 - 150);

        }

        private float GetScalingFactor()
        {
            using (Graphics g = this.CreateGraphics())
            {
                // Obtenemos los DPI actuales del dispositivo
                float dpiX = g.DpiX;
                float dpiY = g.DpiY;

                // El DPI estándar es 96, por lo que el factor de escala es el DPI actual dividido por 96
                float scaleFactorX = dpiX / 96.0f;
                float scaleFactorY = dpiY / 96.0f;

                // Devolvemos el factor de escala promedio para X e Y
                return (scaleFactorX + scaleFactorY) / 2.0f;
            }
        }

        //permite minimizar desde barra de tarea
        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.Style |= 0x20000; // <--- Minimize borderless form from taskbar
                return cp;
            }
        }

        private Boolean validateLicencia()
        {
            Boolean licencia = false;
            try
            {
                String serialNumber = "";
                string query = "SELECT * FROM Win32_Processor";
                ManagementObjectSearcher searcher = new ManagementObjectSearcher(query);
                ManagementObjectCollection collection = searcher.Get();
                foreach (ManagementObject obj in collection)
                {
                    serialNumber = obj["ProcessorId"].ToString();
                }
                if (serialNumber.Equals(new DBCentro().getSerial()))
                {
                    licencia = true;
                }
            }
            catch (Exception)
            {
                Console.WriteLine("Error Validacion Licencia");
            }
            return licencia;
        }

        private void Login_Load(object sender, EventArgs e)
        {
            timer1.Enabled = true;
            //System.Diagnostics.Debugger.Break();
            cargaUsuarios();
            txtClave.Focus();
        }
        string fullName = "";
        string correo = "";

        //validar formato de email
        static bool validarEmail(string email)
        {
            try
            {
                new MailAddress(email);
                return true;
            }
            catch (FormatException)
            {
                return false;
            }
        }

        //msj de error
        public void mensajespopuperror(string txt, string titulo)
        {
            if (MaterialMessageBox.Show(txt, titulo, MessageBoxButtons.OK) == DialogResult.OK)
            {
            }
        }

        //mensaje de confirmacion
        public void mensajespopupok(string txt, string titulo)
        {
            if (MaterialMessageBox.Show(txt, titulo, MessageBoxButtons.OKCancel) == DialogResult.Continue)
            {
                this.txtClave.Focus();
                resetcajas();
                this.pnlAyuda.Visible = false;
            }
        }

        //envia email con datos del formulario
        public void enviarMail()
        {
            cmbCAso.BorderColor = Color.FromArgb(29, 110, 57);
            txtEmail.BorderColor = Color.FromArgb(29, 110, 57);
            txtnombre.BorderColor = Color.FromArgb(29, 110, 57);
            txtFono.BorderColor = Color.FromArgb(29, 110, 57);
            txtMsj.BorderColor = Color.FromArgb(29, 110, 57);

            string caso = cmbCAso.Text.Trim();
            string email = txtEmail.Text.Trim();
            string nombre = txtnombre.Text.Trim();
            string fono = txtFono.Text.Trim();
            string msj = txtMsj.Text.Trim();

            var centro = new DBCentro().getCentro().nombre;

            string mensaje = "<h4>Se ha enviado un mensaje desde la estación de trabajo del centro " + centro + " </h4>";
            mensaje += "<br><b> Usuario: " + nombre + "</b>";
            mensaje += "<br><b> Email: " + email + " </b>";
            mensaje += "<br><b> Fono: " + fono + " </b>";
            mensaje += "<br><br><br>" + msj;
            mensaje += "<br><br><br> <b>Realizar contacto a la brevedad</b>";

            Mail oMail = new Mail(email, "soporte@omnifish.cl, jbarrientos@omnifish.cl", mensaje, caso, null);
            //y enviamos
            if (oMail.enviaMail())
            {
                mensajespopupok("Gracias por contactarnos", "Mensaje Enviado");
                Console.Write("se envio el correo");
            }
            else
            {
                Console.Write("no se envio el correo: " + oMail.error);
                mensajespopuperror("error en el envío", "Vuelva a intentarlo mas tarde");
            }
        }

        //limpiar cajas del formulario ayuda
        public void resetcajas()
        {
            //reestabler bordesd e cajas de texto
            cmbCAso.BorderColor = Color.FromArgb(48, 48, 48);
            txtEmail.BorderColor = Color.FromArgb(48, 48, 48);
            txtnombre.BorderColor = Color.FromArgb(48, 48, 48);
            txtFono.BorderColor = Color.FromArgb(48, 48, 48);
            txtMsj.BorderColor = Color.FromArgb(48, 48, 48);

            cmbCAso.SelectedIndex = -1;
            txtEmail.Text = null;
            txtnombre.Text = null;
            txtFono.Text = null;
            txtMsj.Text = null;
            btnLogin.Enabled = true;
        }

        //rellenar combo usuarios
        public void cargaUsuarios()
        {
            lista_usuarios.Clear();
            lista_usuarios = managerUsuario.getListaUsuarios();
            cmbUser.DataSource = lista_usuarios;
            cmbUser.DisplayMember = "nombre";
        }

        //acciones

        //cerrar app desde X
        private void btnClose_Click(object sender, EventArgs e)
        {
            System.Environment.Exit(0);
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            txtClock.Text = DateTime.Now.ToString("hh:mm:ss") + " " + DateTime.Now.ToLongDateString();
        }

        //muestra panel de ayuda
        private void guna2ImageButton2_MouseUp(object sender, MouseEventArgs e)
        {
            if (pnlAyuda.Visible)
            {
                pnlAyuda.Visible = false;
            }
            else
            {
                pnlAyuda.Visible = true;
                pnlAyuda.BringToFront();
            }
        }

        // cerrar panel de ayuda desde X
        private void pictureBox9_Click(object sender, EventArgs e)
        {
            pnlAyuda.Visible = false;
        }

        //boton enviar fomulario
        private void guna2Button2_Click(object sender, EventArgs e)
        {
            //verificar campos antes de enviar email
            if (cmbCAso.SelectedIndex != -1)
            {
                cmbCAso.BorderColor = Color.FromArgb(48, 48, 48);

                if (txtEmail.Text.Trim() == "")
                {
                    txtEmail.BorderColor = Color.Red;
                    mensajespopuperror("* Campo Faltante", "Falta campo Email");
                }
                else
                {
                    if (validarEmail(txtEmail.Text.Trim()))
                    {
                        txtEmail.BorderColor = Color.FromArgb(48, 48, 48);
                        if (txtnombre.Text.Trim() == "")
                        {
                            txtnombre.BorderColor = Color.Red;
                            mensajespopuperror("* Campo Faltante", "Ingrese su nombre");
                        }
                        else
                        {
                            txtnombre.BorderColor = Color.FromArgb(48, 48, 48);
                            if (txtFono.Text.Trim() == "")
                            {
                                txtFono.BorderColor = Color.Red;
                                mensajespopuperror("* Campo Faltante", "Ingrese N° Contacto");
                            }
                            else
                            {
                                txtFono.BorderColor = Color.FromArgb(48, 48, 48);

                                if (txtMsj.Text.Trim() == "")
                                {
                                    txtMsj.BorderColor = Color.Red;
                                    mensajespopuperror("* Campo Faltante", "Ingrese el mensaje");
                                }
                                else
                                {
                                    txtMsj.BorderColor = Color.FromArgb(48, 48, 48);
                                    btnLogin.Enabled = false;
                                    enviarMail();
                                }
                            }
                        }
                    }
                    else
                    {
                        txtEmail.BorderColor = Color.Red;
                        mensajespopuperror("* Campo Faltante", "Email Incorrecto");
                    }
                }
            }
            else
            {
                cmbCAso.BorderColor = Color.Red;
                mensajespopuperror("*Campo Faltante", "Seleccionar el motivo");
            }
        }

        private void login()
        {
            try
            {
                //logearse
                var pass = "";
                var idUser = 0;
                if (txtClave.Text.Trim() == "")
                {
                    mensajespopuperror("* rellenar campo", "Ingrese su password");
                    txtClave.BorderColor = Color.Red;
                    txtClave.Focus();

                    return;
                }
                else
                {
                    pass = txtClave.Text.Trim();
                    idUser = ((Usuario)cmbUser.SelectedItem).id;
                    Usuario user = lista_usuarios.Find(x => x.id == idUser);
                    fullName = user.nombre;
                    correo = user.correo;
                    tipousuario = user.idTipo;
                    string clave = user.contrasena;
                    pnlLicencia.Visible = false;
                    txtClave.Text = string.Empty;
                    if (clave == pass)
                    {
                        lblMSJ.Text = "Bienvenido " + fullName + ", estamos ingresando al sistema...";
                        pgr1.Location = new Point(pnlInteriorMSJ.Width / 2 - pgr1.Width / 2, 50);
                        lblMSJ.Location = new Point(pnlInteriorMSJ.Width / 2 - lblMSJ.Width / 2, 170);
                        if (tipousuario == 1)
                        {
                            pnlMSJ.Visible = true;

                            CargaMain(idUser, tipousuario, fullName, correo);
                            this.Visible = false;
                            return;
                        }
                        else if (validateLicencia())
                        {
                            pnlMSJ.Visible = true;
                            CargaMain(idUser, tipousuario, fullName, correo);
                            this.Visible = false;
                            return;
                        }
                        else
                        {
                            Console.WriteLine("Sistema sin licencia");
                            pnlLicencia.Visible = true;
                            return;
                        }
                    }
                    else
                    {
                        mensajespopuperror("* password incorrecta", "Vuelva a intentarlo");
                        txtClave.BorderColor = Color.Red;
                        txtClave.Focus();
                        this.txtClave.Text = string.Empty;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error 01:" + ex.ToString());
            }
        }

        public void CargaMain(int id, int tipou, string nombre, string mail)
        {
            DBPantalla managerpantalla = new DBPantalla();
            List<Pantalla> pantallas = managerpantalla.getPantallas();
            if (pantallas.Count == 0)
            {
                foreach (Screen screen in this.screens)
                {
                    if (screen.Primary)
                    {
                        Console.WriteLine("initial<izing primary 1");
                        Pantalla pantalla = new Pantalla();
                        pantalla.activa = 1;
                        pantalla.tipo = 1;
                        string displayname = screen.DeviceName;
                        displayname = displayname.Replace(@"\", "");
                        displayname = displayname.Replace(@".", "");
                        pantalla.displaypantalla = displayname;
                        managerpantalla.guardarPantalla(pantalla);
                        string lastpantalla = managerpantalla.getLastIdPantalla();
                        main = new Main(lastpantalla, 1, this);
                        main.EnableDoubleBuferring();
                        main.WindowState = FormWindowState.Maximized;
                        main.ControlBox = false;
                        main.Text = String.Empty;
                        main.idUsuario = id;
                        main.tipoUsuario = tipou;
                        main.usuarioName = nombre;
                        main.hora_inicio = DateTime.Now.ToString("hh:mm:ss");
                        main.fecha_inicio = DateTime.Now.ToLongDateString();
                        main.mail = mail; 
                        main.Show();
                    }
                }
            }
            else
            {
                Boolean mainfound = false;
                foreach (Pantalla pantalla in pantallas)
                {
                    int tipo = pantalla.tipo;
                    if (tipo == 1)
                    {
                        if (mainfound!)
                        {
                            foreach (Screen screen in this.screens)
                            {
                                string screendisplay = screen.DeviceName;
                                screendisplay = screendisplay.Replace(@"\", "");
                                screendisplay = screendisplay.Replace(@".", "");
                                //verifica si la salida es la misma pantalla
                                if (screendisplay.Equals(pantalla.displaypantalla))
                                {
                                    mainfound = true;
                                    main = new Main(pantalla.displaypantalla, 1, this);
                                    main.StartPosition = FormStartPosition.Manual;
                                    main.Location = screen.WorkingArea.Location;
                                    main.EnableDoubleBuferring();
                                    main.ControlBox = false;
                                    main.Text = String.Empty;
                                    main.WindowState = FormWindowState.Maximized;
                                    main.idUsuario = id;
                                    main.tipoUsuario = tipou;
                                    main.usuarioName = nombre;
                                    main.hora_inicio = DateTime.Now.ToString("hh:mm:ss");
                                    main.fecha_inicio = DateTime.Now.ToLongDateString();
                                    main.mail = mail; 
                                    main.Show();
                                    Console.WriteLine("initial<izing primary 2");
                                }
                            }
                        }
                    }
                }
                int counterprimary = 0;
                if (!mainfound)
                {
                    //si la pantalla principal guardada en bd no se encuentra en la salida display actual se actualizara a la principal actual asignada por windows
                    foreach (Screen screen in this.screens)
                    {
                        if (screen.Primary)
                        {
                            foreach (Pantalla pantalla in pantallas)
                            {
                                if (counterprimary == 0)
                                {
                                    if (pantalla.tipo == 1)
                                    {
                                        string screendisplay = screen.DeviceName;
                                        screendisplay = screendisplay.Replace(@"\", "");
                                        screendisplay = screendisplay.Replace(@".", "");
                                        pantalla.displaypantalla = screendisplay;
                                        managerpantalla.updatePantalla(pantalla);
                                        managerpantalla.deletePantallasFromPrimaryChanged(screendisplay);
                                        main = new Main(screendisplay, 1, this);
                                        main.EnableDoubleBuferring();
                                        main.WindowState = FormWindowState.Maximized;
                                        main.ControlBox = false;
                                        main.Text = String.Empty;
                                        main.idUsuario = id;
                                        main.tipoUsuario = tipou;
                                        main.usuarioName = nombre;
                                        main.hora_inicio = DateTime.Now.ToString("hh:mm:ss");
                                        main.fecha_inicio = DateTime.Now.ToShortDateString();
                                        main.mail = mail; 
                                        main.Show();
                                        Console.WriteLine("initial<izing primary 3");
                                        counterprimary++;
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            login();
        }

        private void txtClave_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
            {
                login();
            }
        }

        public void Cerrarsesion()
        {
            //cerrar
            cargaUsuarios();
            this.main.closeSesion();
            this.pnlMSJ.Visible = false;
            this.Visible = true;
        }
    }
}