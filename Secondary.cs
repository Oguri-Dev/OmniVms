using PTZManagement.Clases;
using PTZManagement.Componentes;
using PTZManagement.Conexiones;
using PTZManagement.ControladoresDB;
using PTZManagement.Interfaces;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;

namespace PTZManagement
{
    internal partial class Secondary : Form, InterfaceCeldaCamara, InterfaceMqtt, InterfaceTelemetria, InterfaceDispositivos
    {

        private ManualResetEventSlim stopEvent = new ManualResetEventSlim(false);

        public string displaypantalla = "";
        public int tipo = 0;
        int idgrilla = 0;
        int idpreviousgrilla = 0;
        Boolean inicio_sistema = true;
        Boolean sidebarvisible = true;
        Boolean check_pantallas = true;
        public Panel maxgrillapanel = new Panel();//panel para maximizar la grilla completa
        public Boolean maxgrillapanelvisible = false;
        public Panel maxcamarapanel = new Panel();//panel para maximizar una camara
        public Boolean maxcamarapanelvisible = false;
        public Panel maxcamarainmaxgrillapanel = new Panel();//panel para maximizar camara en grilla ya maximizada
        public Boolean maxcamarainmaxgrillapanelvisible = false;

        int idceldamaximizedcamara = 0;
        int idcamaraselected = 0;
        public bool systemRunning = true;
        int counterRefreshStreams = 1;
        InterfaceManagePantallas listener;
        Boolean removeOldStreams;
        int counterremovestreams = 0;
        //Listas con datos desde la bd
        List<Nvr> lista_nvr = new List<Nvr>();
        List<Usuario> lista_usuarios = new List<Usuario>();
        List<Camara> lista_camaras = new List<Camara>();
        List<Categoria> lista_categorias = new List<Categoria>();
        List<Subcategoria> lista_subcategorias = new List<Subcategoria>();
        List<Grilla> lista_grillas = new List<Grilla>();
        List<Celda> lista_celdas = new List<Celda>();
        List<ConexionCamaraCelda> lista_conexion_camaracelda = new List<ConexionCamaraCelda>();
        List<ConexionPantallaGrilla> lista_conexion_pantallagrilla = new List<ConexionPantallaGrilla>();
        List<Reproductor> lista_reproductores = new List<Reproductor>();
        List<Preset> lista_presets = new List<Preset>();
        List<Pantalla> lista_pantallas_db = new List<Pantalla>();
        List<PantallaActiva> lista_pantallas_active = new List<PantallaActiva>();
        List<Secondary> lista_pantallas_secundarias = new List<Secondary>();
        List<LoginNvr> lista_loginnvr = new List<LoginNvr>();
        List<Osd> lista_osd = new List<Osd>();
        List<Telemetria> lista_telemetria = new List<Telemetria>();
        List<ConexionMqtt> lista_conexionmqtt = new List<ConexionMqtt>();
        List<Grilla> lista_grillas_embeded = new List<Grilla>();
        List<ConexionGrillaEmbededCelda> lista_conexion_grillas_embeded = new List<ConexionGrillaEmbededCelda>();
        List<TelemetriaContainer> lista_container_telemetria = new List<TelemetriaContainer>();
        List<Dispositivo> lista_estados_dispositivos = new List<Dispositivo>();
        DBOsd managerOsd = new DBOsd();
        private bool m_bInitSDK = false;

        List<Linea> lista_lineas = new List<Linea>();
        List<Jaula> lista_jaulas = new List<Jaula>();
        List<Selector> lista_selectoras = new List<Selector>();
        List<ConexionCamaraLineaJaula> lista_conexion_camara_linea_jaula = new List<ConexionCamaraLineaJaula>();

        //db managers
        DBGrilla managerGrilla = new DBGrilla();
        DBCamara managerCamaras = new DBCamara();
        DBPantalla managerPantallas = new DBPantalla();
        DBCategorias managerCategoria = new DBCategorias();
        DBTelemetrias managerTelemetria = new DBTelemetrias();
        DBNVR managerNvr = new DBNVR();

        string display = "";

        public const int WM_NCLBUTTONDOWN = 0xA1;
        public const int HT_CAPTION = 0x2;
        [System.Runtime.InteropServices.DllImport("user32.dll")]
        public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);
        [System.Runtime.InteropServices.DllImport("user32.dll")]
        public static extern bool ReleaseCapture();

        Boolean loadingcamaras = true;
        Loading loadingform = new Loading();

        InterfacePtz listenerptz;
        InterfaceTextoConsola listenertextoconsola;

        int[] presets = new int[25];
        public Secondary(string displaypantalla, int tipo, InterfaceManagePantallas interfaceManage, InterfacePtz listenerptz, InterfaceTextoConsola listenertextoconsola)
        {
            this.displaypantalla = displaypantalla;
            showloading();
            this.tipo = tipo;
            this.listenerptz = listenerptz;
            this.listener = interfaceManage;
            this.listenertextoconsola = listenertextoconsola;
            InitializeComponent();
            getInitialData();
            configureGrilla();
            loadFrames();
            loadCamaras();
            loadComboGrillas();
            loadTreeView();
            loadTelemetrias();
            RecargaLogo();
            this.header.MouseDown += headerMouseDown;
            //initialization of local components
            this.KeyPress += keyPressed;

            //panel grilla fullscreen
            maxgrillapanel.Visible = false;
            maxgrillapanelvisible = false;
            maxgrillapanel.Dock = DockStyle.Fill;
            maxgrillapanel.Location = new Point(0, 0);
            maxgrillapanel.Parent = this;
            maxgrillapanel.KeyPress += keyPressed;
            maxgrillapanel.BringToFront();
            maxgrillapanel.BackColor = Color.FromArgb(20, 20, 20);

            //panel camara fullscreen
            maxcamarapanel.Visible = false;
            maxcamarapanelvisible = false;
            maxcamarapanel.Dock = DockStyle.Fill;
            maxcamarapanel.BackColor = Color.FromArgb(20, 20, 20);

            this.tableLayoutPanel1.Controls.Add(this.maxcamarapanel, 1, 0);
            maxcamarainmaxgrillapanel.BackColor = Color.FromArgb(20, 20, 20);
            maxcamarainmaxgrillapanel.Dock = DockStyle.Fill;
            maxcamarainmaxgrillapanel.Visible = false;
            maxcamarainmaxgrillapanelvisible = false;
            maxgrillapanel.Controls.Add(maxcamarainmaxgrillapanel);
            this.btnFullScreen.KeyPress += keyPressed;
            //mypanel.HorizontalScroll.Enabled = false;
            //mypanel.HorizontalScroll.Visible = false;
            //mypanel.HorizontalScroll.Maximum = 0;
            //mypanel.AutoScroll = true;
            m_bInitSDK = CHCNetSDK.NET_DVR_Init();
            inicio_sistema = false;
            ThreadConexionCamaras();
            ThreadRefreshCamaras();
            ThreadForceCloseDuplicatedCameras();
            ThreadGestionTelemetria();
            ThreadGestionOSD();
            ThreadEstadoAlimentacion();
            for (int i = 0; i < 25; i++)
            {
                presets[i] = i + 1;
            }
            this.guna2ComboBox1.DataSource = presets;
            this.AutoScaleMode=AutoScaleMode.Font;
        }

        private void ThreadEstadoAlimentacion()
        {
            Thread thread = new Thread(() =>
            {
                while (this.systemRunning)
                {
                    this.checkCamarasAlimentacion();
                    Thread.Sleep(1000);
                }
            });
            thread.Start();
        }

        private void checkCamarasAlimentacion()
        {
            try
            {
                foreach (Linea linea in this.lista_lineas)
                {
                    int idlinea = linea.id;
                    int posicionselectora = linea.posicionselectora;
                    int estadodoser = linea.estado;
                    foreach (Jaula jaula in this.lista_jaulas)
                    {
                        if (jaula.idlinea == idlinea)
                        {
                            int idjaula = jaula.id;
                            if (jaula.salidaselectora == posicionselectora)
                            {
                                foreach (ConexionCamaraLineaJaula conexion in this.lista_conexion_camara_linea_jaula)
                                {
                                    if (conexion.idjaula == jaula.id)
                                    {
                                        int idcamara = conexion.idcamara;
                                        try
                                        {
                                            foreach (Reproductor reproductor in this.lista_reproductores)
                                            {
                                                if (reproductor.idcamara == conexion.idcamara)
                                                {
                                                    foreach (Celda celda in this.lista_celdas)
                                                    {
                                                        if (reproductor.idcelda == celda.id)
                                                        {
                                                            if (reproductor.tipo != 1)
                                                            {
                                                                //significa que es cuadrante
                                                                if (celda.idgrilla != this.idgrilla)
                                                                {
                                                                    foreach (Grilla grilla in this.lista_grillas_embeded)
                                                                    {
                                                                        if (celda.idgrilla == grilla.id)
                                                                        {
                                                                            foreach (ConexionGrillaEmbededCelda conexioncelda in this.lista_conexion_grillas_embeded)
                                                                            {
                                                                                if (conexioncelda.idgrilla == grilla.id)
                                                                                {
                                                                                    foreach (Celda cuadrante in this.lista_celdas)
                                                                                    {
                                                                                        if (cuadrante.id == conexioncelda.idcelda)
                                                                                        {
                                                                                            paintCuadrante(cuadrante.id, 1);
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
                                                }
                                            }
                                        }
                                        catch (Exception)
                                        {
                                            //do nothing
                                        }
                                    }
                                }
                            }
                            else
                            {
                                foreach (ConexionCamaraLineaJaula conexion in this.lista_conexion_camara_linea_jaula)
                                {
                                    if (conexion.idjaula == jaula.id)
                                    {
                                        int idcamara = conexion.idcamara;
                                        try
                                        {
                                            foreach (Reproductor reproductor in this.lista_reproductores)
                                            {
                                                if (reproductor.idcamara == conexion.idcamara)
                                                {
                                                    if (reproductor.tipo != 1)
                                                    {
                                                        foreach (Celda celda in this.lista_celdas)
                                                        {
                                                            if (reproductor.idcelda == celda.id)
                                                            {
                                                                //significa que es cuadrante
                                                                if (celda.idgrilla != this.idgrilla)
                                                                {
                                                                    foreach (Grilla grilla in this.lista_grillas_embeded)
                                                                    {
                                                                        if (celda.idgrilla == grilla.id)
                                                                        {
                                                                            foreach (ConexionGrillaEmbededCelda conexioncelda in this.lista_conexion_grillas_embeded)
                                                                            {
                                                                                if (conexioncelda.idgrilla == grilla.id)
                                                                                {
                                                                                    foreach (Celda cuadrante in this.lista_celdas)
                                                                                    {
                                                                                        if (cuadrante.id == conexioncelda.idcelda)
                                                                                        {
                                                                                            paintCuadrante(cuadrante.id, 0);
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
                                                }
                                            }
                                        }
                                        catch (Exception)
                                        {
                                            //do nothing
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
                //verifica si un cuadrante se encuentra sin camaras
                foreach (Celda celda in this.lista_celdas)
                {
                    int countercamaras = 0;
                    if (celda.iscuadrante == 1)
                    {
                        foreach (ConexionGrillaEmbededCelda conexion in this.lista_conexion_grillas_embeded)
                        {
                            if (conexion.idcelda == celda.id)
                            {
                                foreach (Grilla grilla in this.lista_grillas_embeded)
                                {
                                    if (grilla.id == conexion.idgrilla)
                                    {
                                        foreach (Celda innercelda in this.lista_celdas)
                                        {
                                            if (innercelda.idgrilla == grilla.id)
                                            {
                                                foreach (Reproductor reproductor in this.lista_reproductores)
                                                {
                                                    if (reproductor.idcelda == innercelda.id)
                                                    {
                                                        countercamaras++;
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                        if (countercamaras == 0)
                        {
                            paintCuadrante(celda.id, 0);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
        }

        private void paintCuadrante(int id, int estado)
        {
            foreach (Celda celda in this.lista_celdas)
            {
                if (celda.id == id)
                {
                    if (estado == 1)
                    {
                        this.Invoke((MethodInvoker)delegate
                        {
                            if (celda.panel.BackColor != Color.FromArgb(0, 102, 255))
                            {
                                celda.panel.BackColor = Color.FromArgb(0, 102, 255);
                            }
                        });
                    }
                    else
                    {
                        if (celda.panel.BackColor != Color.FromArgb(0, 0, 0))
                        {
                            celda.panel.BackColor = Color.FromArgb(0, 0, 0);
                        }
                    }
                }
            }
        }

        private void showloading()
        {
            try
            {
                foreach (Screen screen in Screen.AllScreens)
                {
                    string displayname = screen.DeviceName;
                    displayname = displayname.Replace(@"\", "");
                    displayname = displayname.Replace(@".", "");
                    if (this.displaypantalla.Equals(displayname))
                    {
                        display = displayname;
                        loadingform.StartPosition = FormStartPosition.Manual;
                        loadingform.WindowState = FormWindowState.Maximized;
                        loadingform.Location = new Point(screen.Bounds.X, screen.Bounds.Y);
                        loadingform.TopMost = true;
                        loadingform.Show();
                        Console.WriteLine("Cargando Panmtalla " + displayname);
                    }
                }
                Thread thread = new Thread(() =>
                {
                    int c = 0;
                    while (c < 2)
                    {
                        if (!loadingcamaras)
                        {
                            c++;
                            Thread.Sleep(1000);
                        }
                    }
                    this.Invoke((MethodInvoker)delegate
                    {
                        loadingform.Dispose();
                        listener.habilitarButton();
                    });
                });
                thread.Start();
            }
            catch (Exception)
            {
                this.listenertextoconsola.setDataConsola("Error showing loading screen " + this.display);
            }
        }

        private void headerMouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ReleaseCapture();
                SendMessage(Handle, WM_NCLBUTTONDOWN, HT_CAPTION, 1);
            }
            Console.WriteLine("mouse down ended");
            Point locationscreen = checkBounds();
            Screen[] screens = Screen.AllScreens;
            string previousdisplay = this.displaypantalla;
            //verifica en que salida se posiciono al soltar el boton
            int posicionx = locationscreen.X + 1;
            int posiciony = locationscreen.Y + 1;
            string newdisplay = "";
            foreach (Screen screen in screens)
            {
                int screeninitx = screen.Bounds.X;
                int screeninity = screen.Bounds.Y;
                int screenendx = screen.Bounds.Width + screeninitx;
                int screenendy = screen.Bounds.Height + screeninity;
                if (posicionx >= screeninitx && posicionx <= screenendx && posiciony >= screeninity && posiciony <= screenendy)
                {
                    Console.WriteLine("display window: " + screen.DeviceName);
                    newdisplay = screen.DeviceName;
                    newdisplay = newdisplay.Replace(@"\", "");
                    newdisplay = newdisplay.Replace(@".", "");
                    break;
                }
            }
            if (!previousdisplay.Equals(newdisplay))
            {
                listener.notifyScreenMoved(previousdisplay, newdisplay);
            }
            foreach (Celda celda in this.lista_celdas)
            {
                celda.displaypantalla = this.displaypantalla;
            }
            foreach (Reproductor reproductor in this.lista_reproductores)
            {
                reproductor.displaypantalla = this.displaypantalla;
            }
        }

        internal void removeNvr(int id)
        {
            foreach (LoginNvr lnvr in this.lista_loginnvr)
            {
                if (lnvr.idnvr == id)
                {
                    if (lnvr.m_lUserID != -1)
                    {
                        lnvr.logout();
                    }
                    this.lista_loginnvr.Remove(lnvr);
                    break;
                }
            }
            this.updateNvrs();
        }

        private void ThreadGestionOSD()
        {
            Thread thread = new Thread(() =>
            {
                while (!stopEvent.Wait(0))
                {
                    try
                    {
                        foreach (Osd osd in this.lista_osd)
                        {
                            foreach (Reproductor reproductor in this.lista_reproductores)
                            {
                                if (reproductor.idcamara == osd.id_camara)
                                {
                                    try
                                    {
                                        this.Invoke((MethodInvoker)delegate
                                        {
                                            reproductor.añadirOsd(osd);
                                            reproductor.adjustOsd(osd);
                                        });
                                    }
                                    catch (Exception ex)
                                    {
                                        Console.WriteLine("Error; ThreadGestionOSD Reproductor:" + ex.Message);
                                    }
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {

                        Console.WriteLine("Error; ThreadGestionOSD:" + ex.Message);
                    }
                    int secondsofday = (int)DateTime.Now.TimeOfDay.TotalSeconds;
                    Thread.Sleep(2000);
                }
            });
            thread.Start();
        }

        private void ThreadRefreshCamaras()
        {
            Thread thread = new Thread(() =>
            {
                while (!stopEvent.Wait(0))
                {
                    if (counterRefreshStreams % 1800 == 0)
                    {
                        this.listenertextoconsola.setDataConsola("Refrescando streams pantalla " + this.displaypantalla);
                        try
                        {
                            //refresh Connection to nvr
                            foreach (Reproductor rep in this.lista_reproductores)
                            {
                                if (!rep.pausa)
                                {
                                    rep.RefreshStream();
                                }
                                Thread.Sleep(1000);
                            }
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine("ThreadRefreshCamaras " + ex.Message);
                        }
                    }
                    Thread.Sleep(1000);
                }
            });
            thread.Start();
        }

        private void ThreadForceCloseDuplicatedCameras()
        {
            Thread thread = new Thread(() =>
            {
                while (!stopEvent.Wait(0))
                {
                    try
                    {
                        foreach (Reproductor rep in this.lista_reproductores)
                        {
                            if (rep.duplicateprocess)
                            {
                                rep.forceCloseDuplicatedStream();
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("ThreadForceCloseDuplicatedCameras :" + ex.Message);
                    }
                    Thread.Sleep(250);
                }
            });
            thread.Start();
        }

        private void ThreadGestionTelemetria()
        {
            Thread thread = new Thread(() =>
            {
                while (!stopEvent.Wait(0))
                {
                    try
                    {
                        //revisa los elementos graficos de las celdas
                        foreach (TelemetriaContainer container in this.lista_container_telemetria)
                        {
                            if (container.updatebox)
                            {
                                foreach (Celda celda in this.lista_celdas)
                                {
                                    if (container.idcelda == celda.id)
                                    {
                                        if (celda.iscuadrante == 1)
                                        {
                                            this.Invoke((MethodInvoker)delegate
                                            {
                                                celda.panel.Refresh();
                                                celda.panel.BringToFront();
                                                container.updatebox = false;
                                                container.buttonoverlay.BringToFront();
                                                container.pnlcontenedor.SendToBack();
                                            });
                                        }
                                        else
                                        {
                                            foreach (Reproductor reproductor in this.lista_reproductores)
                                            {
                                                if (reproductor.idcelda == container.idcelda)
                                                {
                                                    this.Invoke((MethodInvoker)delegate
                                                    {
                                                        reproductor.pictureBox.Refresh();
                                                        reproductor.pictureBox.BringToFront();

                                                        container.updatebox = false;
                                                        container.buttonoverlay.BringToFront();
                                                    });
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("error update boxes " + ex);
                    }
                    try
                    {
                        //revisa la conexion de las telemetrias con 
                        foreach (Telemetria telemetria in this.lista_telemetria)
                        {
                            //add the labels to the bottom menu
                            int idcelda = telemetria.idcelda;
                            foreach (TelemetriaContainer container in this.lista_container_telemetria)
                            {
                                if (!telemetria.added)
                                {
                                    if (container.idcelda == idcelda)
                                    {
                                        this.Invoke((MethodInvoker)delegate
                                        {
                                            container.añadirTelemetria(telemetria.textotelemetria, telemetria.xpercentage, telemetria.ypercentage);
                                            telemetria.buildTelemetria();
                                            telemetria.added = true;
                                            this.listenertextoconsola.setDataConsola("Telemetria añadida " + container.displaypantalla + " celda: " + container.idcelda);
                                        });
                                    }
                                }
                            }
                            //revisa que tipo de conexion tiene
                            int tipoconexion = telemetria.idtipo;
                            if (tipoconexion == 1)
                            {
                                //conexion mqtt
                                string origen = telemetria.origen;//ip
                                string usuario = telemetria.usuario;
                                string password = telemetria.password;
                                //verifica si la conexion ya fue creada
                                int counterconexion = 0;
                                foreach (ConexionMqtt conexion in this.lista_conexionmqtt)
                                {
                                    if (conexion.ipbroker.Equals(origen) && conexion.user.Equals(usuario) && conexion.password.Equals(password))
                                    {
                                        counterconexion++;
                                        if (!conexion.estadoconexion)
                                        {
                                            if (conexion.counterconexion < 4)
                                            {
                                                conexion.connectBroker();
                                            }
                                            else
                                            {
                                                this.Invoke((MethodInvoker)delegate
                                                {
                                                    telemetria.errorMessage();
                                                });
                                            }
                                        }
                                        else
                                        {
                                            //significa que la conexion fue encontrada y esta conectada
                                            telemetria.connected = true;
                                            if (!telemetria.subbed)
                                            {
                                                //si suscribe al topico si aun no esta suscrit
                                                conexion.suscribeToTopic(telemetria.ruta);
                                                telemetria.subbed = true;
                                            }
                                        }
                                    }
                                }
                                if (counterconexion == 0)
                                {
                                    //significa que no se econtro la conexion
                                    ConexionMqtt conexion = new ConexionMqtt(origen, usuario, password, this);
                                    this.lista_conexionmqtt.Add(conexion);
                                    conexion.connectBroker();
                                }
                            }
                            else if (tipoconexion == 0)
                            {
                                if (!telemetria.subbed)
                                {
                                    this.Invoke((MethodInvoker)delegate
                                    {
                                        telemetria.setDataTelemetriaOff();
                                        telemetria.subbed = true;
                                    });
                                }
                            }
                            if (telemetria.added)
                            {
                                telemetria.increaseCounterToSave();
                            }
                        }
                    }
                    catch (Exception)
                    {
                        Console.WriteLine("error update osdd");
                    }
                    Thread.Sleep(1500);
                }
                foreach (ConexionMqtt conexion in this.lista_conexionmqtt)
                {
                    conexion.disconnectBroker();
                }
                Console.WriteLine("Force close");
            });
            thread.Start();
        }

        public void loadTelemetrias()
        {
            try
            {
                foreach (TelemetriaContainer container in this.lista_container_telemetria)
                {
                    container.updatebox = true;
                }
                foreach (Celda celda in this.lista_celdas)
                {
                    if (celda.idgrilla == this.idgrilla)
                    {
                        try
                        {
                            if (!celda.hastelemetrie)
                            {
                                TelemetriaContainer container = new TelemetriaContainer();
                                container.idcelda = celda.id;
                                container.displaypantalla = this.displaypantalla;
                                celda.panel.Controls.Add(container.pnlcontenedor);
                                celda.hastelemetrie = true;
                                container.listener = this;
                                celda.panel.Refresh();
                                lista_container_telemetria.Add(container);
                            }
                        }
                        catch (Exception)
                        {
                            Console.WriteLine("error load telemetrias");
                        }
                    }
                }
                foreach (Celda celda in this.lista_celdas)
                {
                    int state = 0;
                    foreach (Telemetria telemetria in this.lista_telemetria)
                    {
                        if (telemetria.idcelda == celda.id)
                        {
                            state = telemetria.estado;
                        }
                    }
                    foreach (TelemetriaContainer container in this.lista_container_telemetria)
                    {
                        if (celda.id == container.idcelda)
                        {
                            if (state == 0)
                            {
                                container.hideTelemetrie();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Secondary loadTelemetrias:" + ex.Message);
            }
        }
        private void ThreadConexionCamaras()
        {
            int hidecontrolscounter = 0;
            Thread thread = new Thread(() =>
            {
                while (this.systemRunning)
                {
                    try
                    {
                        foreach (Reproductor e in this.lista_reproductores)
                        {
                            if (e.idnvr != 0)
                            {
                                int count = 0;
                                foreach (LoginNvr s in this.lista_loginnvr)
                                {
                                    if (s.idnvr == e.idnvr)
                                    {
                                        count++;
                                        //si lo encuentra verifica si el nvr esta conectado
                                        if (s.m_lUserID == -1)
                                        {
                                            //si no esta conectado lo intenta conectar
                                            s.Login();
                                        }
                                        else
                                        {
                                            //si el nvr esta conectado pasa el identificador de logeo a la camara
                                            if (e.m_lUserID != s.m_lUserID)
                                            {
                                                e.Stop();
                                                e.m_lUserID = s.m_lUserID;
                                            }
                                        }
                                    }
                                }
                                if (count == 0)
                                {
                                    foreach (Nvr n in this.lista_nvr)
                                    {
                                        LoginNvr loginnvr = new LoginNvr
                                        {
                                            idnvr = n.id,
                                            DVRIPAddress = n.ip,
                                            DVRUserName = n.usuario,
                                            DVRPassword = n.password,
                                            nombre = n.nombre
                                        };
                                        loginnvr.Login();
                                        lista_loginnvr.Add(loginnvr);
                                    }
                                }
                            }
                            else
                            {
                                if (e.m_lUserID == -1)
                                {
                                    e.Login();
                                }
                            }
                            //tryna play stream
                            if (e.reconnectionAttempt || e.m_lRealHandle == -1)
                            {
                                if (!e.pausa)
                                {
                                    //e.pUser = new nint();
                                    e.Play();
                                    e.reconnectionAttempt = false;
                                    //Console.WriteLine("Sin Coenxion Camara : " + e.idcamara + " Celda: " + e.idcelda + " Pantalla Primaria " + e.displaypantalla + "contador: " + e.counterConnection);
                                    this.listenertextoconsola.setDataConsola("Conectando Camara: " + e.nombre + " Celda: " + e.idcelda + " Pantalla: " + e.displaypantalla);
                                }
                                else
                                {
                                    Console.WriteLine("Camara " + e.nombre + " en Pausa");
                                }
                            }
                            int counterConnection = e.counterConnection;
                            if (counterConnection == 0)
                            {
                                e.counterDisconnected++;
                            }
                            else
                            {
                                e.counterDisconnected = 1;
                            }
                            int counterDisconnected = e.counterDisconnected;
                            if (counterDisconnected % 10 == 0)
                            {
                                e.cameraDisconected = true;
                                e.reconnectionAttempt = true;
                                Console.WriteLine("Sin Conexion Camara : " + e.nombre + " Celda: " + e.idcelda + " Pantalla Primaria " + e.displaypantalla + "contador: " + counterDisconnected);
                            }
                            if (counterDisconnected == 1)
                            {
                                if (e.cameraDisconected)
                                {
                                    e.pictureBox.Image = null;
                                    e.cameraDisconected = false;
                                }
                            }
                            e.counterConnection = 0;
                        }
                        if (hidecontrolscounter == 15)
                        {
                            this.Invoke((MethodInvoker)delegate
                            {
                                hideOtherCamerasControls(0);
                            });
                            hidecontrolscounter = 0;
                        }
                        hidecontrolscounter++;
                        counterRefreshStreams++;
                    }
                    catch (Exception)
                    {
                        Console.WriteLine("Error general thread conexion camara");
                    }
                    if (this.removeOldStreams)
                    {
                        Console.WriteLine("removing streams out of grid in " + (15 - counterremovestreams) + " seconds");
                        counterremovestreams++;
                        if (counterremovestreams >= 15)
                        {
                            removeStreamsFueraGrilla();
                            this.removeOldStreams = false;
                            counterremovestreams = 0;
                        }
                    }
                    Thread.Sleep(1000);
                    loadingcamaras = false;
                }
            });
            thread.Start();
        }

        private void removeStreamsFueraGrilla()
        {
            Console.WriteLine("removing streams out of grid");
            Boolean loop = true;
            while (loop)
            {
                try
                {
                    foreach (Reproductor reproductor in this.lista_reproductores)
                    {
                        int idcelda = reproductor.idcelda;
                        foreach (Celda celda in this.lista_celdas)
                        {
                            if (celda.id == idcelda)
                            {
                                int idgrilla = celda.idgrilla;
                                if (idgrilla != this.idgrilla)
                                {
                                    Boolean validcelda = false;
                                    //verifica si la celda esta dentro de las subgrillas
                                    foreach (ConexionGrillaEmbededCelda conexion in this.lista_conexion_grillas_embeded)
                                    {
                                        if (idgrilla == conexion.idgrilla)
                                        {
                                            int idceldaconexion = conexion.idcelda;
                                            foreach (Celda celdaconexion in this.lista_celdas)
                                            {
                                                if (idceldaconexion == celdaconexion.id)
                                                {
                                                    if (celdaconexion.idgrilla == this.idgrilla)
                                                    {
                                                        validcelda = true;
                                                        validcelda = true;
                                                        break;
                                                    }
                                                }
                                            }
                                        }
                                    }
                                    if (!validcelda)
                                    {
                                        this.managerGrilla.removeConexionCamaraCeldaPantalla(this.displaypantalla, reproductor.idcamara, idcelda);
                                        this.Invoke((MethodInvoker)delegate
                                        {
                                            celda.panel.Controls.Remove(reproductor.pictureBox);
                                        });
                                        reproductor.Stop();
                                        celda.hasreproductor = false;
                                        this.lista_reproductores.Remove(reproductor);
                                    }
                                }
                            }
                        }
                        Console.WriteLine("Closing stream " + reproductor.nombre + " Pantalla " + this.displaypantalla);
                    }
                    loop = false;
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }
        }

        private void loadTreeView()
        {
            this.treeView1.Nodes.Clear();
            this.treeView1.AllowDrop = true;
            this.treeView1.ItemDrag += new ItemDragEventHandler(dragCamara);
            List<TreeNode> nodesCategoria = new List<TreeNode>();
            foreach (Categoria categoria in this.lista_categorias)
            {
                List<TreeNode> nodeSubcategoria = new List<TreeNode>();
                foreach (Subcategoria subcategoria in this.lista_subcategorias)
                {
                    if (subcategoria.idcategoria == categoria.id)
                    {
                        List<TreeNode> nodesCamaras = new List<TreeNode>();
                        foreach (Camara camara in this.lista_camaras)
                        {
                            if (camara.idsubcategoria == subcategoria.id)
                            {
                                TreeNode treeCamara = new TreeNode
                                {
                                    Text = camara.nombre,
                                    Tag = camara.id
                                };
                                nodesCamaras.Add(treeCamara);
                            }
                        }
                        TreeNode treeSubCategoria = new TreeNode(subcategoria.nombre, nodesCamaras.ToArray())
                        {
                            Text = subcategoria.nombre,
                            Tag = "not_camera"
                        };
                        subcategoria.listener = this;
                        ContextMenuStrip contextMenuStrip = new();
                        ToolStripMenuItem pauseJaula = new();
                        pauseJaula.Text = "Pausar Jaula";
                        pauseJaula.MouseUp += subcategoria.pauseGroupStreams;

                        ToolStripMenuItem reanudeJaula = new();
                        reanudeJaula.Text = "Continuar Reproduccion";
                        reanudeJaula.MouseUp += subcategoria.reanudeGroupJaula;

                        contextMenuStrip.Items.Add(reanudeJaula);
                        contextMenuStrip.Items.Add(pauseJaula);
                        treeSubCategoria.ContextMenuStrip = contextMenuStrip;
                        nodeSubcategoria.Add(treeSubCategoria);
                    }
                }
                TreeNode treelinea = new TreeNode(categoria.nombre, nodeSubcategoria.ToArray())
                {
                    Tag = "not_camera"
                };
                nodesCategoria.Add(treelinea);
            }
            this.treeView1.Nodes.AddRange(nodesCategoria.ToArray());
        }

        private void dragCamara(object sender, ItemDragEventArgs e)
        {
            TreeNode tree = (TreeNode)e.Item;
            if (!tree.Tag.Equals("not_camera"))
            {
                if (e.Button == MouseButtons.Left)
                {
                    DoDragDrop(tree, DragDropEffects.Move);
                }
            }
        }

        private void loadComboGrillas()
        {
            this.comboBox2.DataSource = this.lista_grillas;
            this.comboBox2.DisplayMember = "nombre";
            this.comboBox2.ValueMember = "id";
            this.comboBox2.SelectedValue = this.idgrilla;
        }

        private void getInitialData()
        {
            this.lista_nvr = managerNvr.getNvrs();
            this.lista_camaras = managerCamaras.getCamaras();
            this.lista_grillas = managerGrilla.getGrillas();
            this.lista_celdas = managerGrilla.getCeldas();
            this.lista_conexion_camaracelda = managerCamaras.getConexionCamarasCelda();
            this.lista_conexion_pantallagrilla = managerGrilla.getConexionPantallaGrilla();
            this.lista_categorias = managerCategoria.getCategorias();
            this.lista_subcategorias = managerCategoria.getSubCategorias();
            this.lista_telemetria = managerTelemetria.getTelemetriasPantalla(this.displaypantalla);
            this.lista_grillas_embeded = managerGrilla.getGrillasEmbeded();
            this.lista_conexion_grillas_embeded = managerGrilla.getConexionGrillasEmbeded();
            this.lista_osd = this.managerOsd.getOsds();
        }

        private void configureGrilla()
        {
            this.grilla.Controls.Clear();
            this.grilla.RowStyles.Clear();
            this.grilla.ColumnStyles.Clear();
            this.grilla.BackColor = Color.FromArgb(5, 5, 5);
            foreach (ConexionPantallaGrilla conexion in this.lista_conexion_pantallagrilla)
            {
                if (this.displaypantalla.Equals(conexion.displaypantalla))
                {
                    idgrilla = conexion.idgrilla;
                }
            }
            int columnas = 0;
            int filas = 0;
            foreach (Grilla grilla in this.lista_grillas)
            {
                if (grilla.id == idgrilla)
                {
                    columnas = grilla.columnas;
                    filas = grilla.filas;
                }
            }
            this.grilla.ColumnCount = columnas;
            this.grilla.RowCount = filas;
            this.grilla.AllowDrop = true;
            this.grilla.Name = "tableLayoutPanel1";
            for (int i = 0; i < columnas; i++)
            {
                float percentage = 100 / columnas;
                this.grilla.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, percentage));
            }
            for (int i = 0; i < filas; i++)
            {
                float percentage = 100 / filas;
                this.grilla.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, percentage));
            }
            this.grilla.TabIndex = 0;
            grilla.EnableDoubleBuferring();
        }

        private void loadFrames()
        {
            foreach (Celda celda in this.lista_celdas)
            {
                if (celda.idgrilla == this.idgrilla)
                {
                    celda.listener = this;
                    celda.listenerptz = this.listenerptz;
                    celda.displaypantalla = this.displaypantalla;
                    celda.panel.EnableDoubleBuferring();
                    grilla.Controls.Add(celda.panel, celda.colini, celda.rowini);
                    if (celda.colspan > 0)
                    {
                        this.grilla.SetColumnSpan(celda.panel, celda.colspan);
                    }
                    if (celda.rowspan > 0)
                    {
                        this.grilla.SetRowSpan(celda.panel, celda.rowspan);
                    }
                    //verifica si la celda tiene una sub grilla
                    if (celda.iscuadrante == 1)
                    {
                        celda.panel.BackColor = Color.Black;
                        foreach (ConexionGrillaEmbededCelda conexion in this.lista_conexion_grillas_embeded)
                        {
                            if (conexion.idcelda == celda.id)
                            {
                                foreach (Grilla embededgrid in this.lista_grillas_embeded)
                                {
                                    if (conexion.idgrilla == embededgrid.id)
                                    {
                                        //creacion grilla interna o cuadrante
                                        celda.panel.Padding = new Padding(12);

                                        //metodo donde se construye la grilla
                                        embededgrid.buildGrid();
                                        celda.panel.Controls.Add(embededgrid.grid);
                                        //se agregan celdas a la subgrilla
                                        foreach (Celda innercelda in this.lista_celdas)
                                        {
                                            if (innercelda.idgrilla == embededgrid.id)
                                            {
                                                innercelda.listener = this;
                                                innercelda.listenerptz = this.listenerptz;
                                                innercelda.displaypantalla = this.displaypantalla;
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
                celda.panel.KeyPress += this.keyPressed;
            }
        }

        public void closeSecondaryScreenStreams()
        {
            this.systemRunning = false;
            stopEvent.Set();
            Thread thread = new Thread(() =>
            {
                foreach (Reproductor reproductor in this.lista_reproductores)
                {
                    int idcelda = reproductor.idcelda;
                    foreach (Celda celda in this.lista_celdas)
                    {
                        if (celda.id == idcelda)
                        {
                            int idgrilla = celda.idgrilla;
                            if (idgrilla != this.idgrilla)
                            {
                                Boolean validcelda = false;
                                //verifica si la celda esta dentro de las subgrillas
                                foreach (ConexionGrillaEmbededCelda conexion in this.lista_conexion_grillas_embeded)
                                {
                                    if (idgrilla == conexion.idgrilla)
                                    {
                                        int idceldaconexion = conexion.idcelda;
                                        foreach (Celda celdaconexion in this.lista_celdas)
                                        {
                                            if (idceldaconexion == celdaconexion.id)
                                            {
                                                if (celdaconexion.idgrilla == this.idgrilla)
                                                {
                                                    validcelda = true;
                                                    validcelda = true;
                                                    break;
                                                }
                                            }
                                        }
                                    }
                                }
                                if (!validcelda)
                                {
                                    this.managerGrilla.removeConexionCamaraCeldaPantalla(this.displaypantalla, reproductor.idcamara, idcelda);
                                }
                            }
                        }
                    }
                    reproductor.Stop();
                    reproductor.Logout();
                    Console.WriteLine("Closing stream " + reproductor.nombre + " Pantalla " + this.displaypantalla);
                }
            });
            thread.Start();
            this.Dispose();
            Console.WriteLine("secondary closed from thread");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (MaterialMessageBox.Show("Desea cerrar la ventana de reproducción " + displaypantalla, "Confirmar Acción", MessageBoxButtons.CancelTryContinue) == DialogResult.Continue)
            {
                this.systemRunning = false;
                stopEvent.Set();
                this.check_pantallas = false;
                this.closeSecondaryScreenStreams();
                this.listener.notifyScreenClosed(this.displaypantalla);
            }
        }

        public void CloseAllStreams()
        {
            Thread thread = new Thread(() =>
            {
                foreach (Reproductor reproductor in this.lista_reproductores)
                {
                    int idcelda = reproductor.idcelda;
                    foreach (Celda celda in this.lista_celdas)
                    {
                        if (celda.id == idcelda)
                        {
                            int idgrilla = celda.idgrilla;
                            if (idgrilla != this.idgrilla)
                            {
                                this.managerGrilla.removeConexionCamaraCeldaPantalla(this.displaypantalla, reproductor.idcamara, idcelda);
                            }
                        }
                    }
                    reproductor.Stop();
                    reproductor.Logout();
                    Console.WriteLine("Closing stream " + reproductor.nombre + " Pantalla " + this.displaypantalla);
                }
            });
            thread.Start();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void Main_Load(object sender, EventArgs e)
        {
            //this.slave = new ModbusSlaveServer();
            lblDisplayHead.Text = "Pantalla Auxiliar - Conexión Física " + display;
        }

        private void loadCamaras()
        {
            try
            {
                foreach (ConexionCamaraCelda conexion in this.lista_conexion_camaracelda)
                {
                    string idpantallaconexion = conexion.displaypantalla;
                    int idceldaconexion = conexion.idcelda;
                    int idcamaraconexion = conexion.idcamara;
                    int estadotelemetria = conexion.overlaylock;
                    if (idpantallaconexion.Equals(this.displaypantalla))
                    {
                        foreach (Celda celda in this.lista_celdas)
                        {
                            if (celda.id == idceldaconexion)
                            {
                                if (celda.idgrilla == this.idgrilla)
                                {
                                    foreach (Camara camara in this.lista_camaras)
                                    {
                                        if (camara.id == idcamaraconexion)
                                        {
                                            Panel celdaFromTable = celda.panel;
                                            //camra con conexion directa
                                            if (camara.idnvr == 0)
                                            {
                                                string ip = camara.ip;
                                                string username = camara.usuario;
                                                string password = camara.password;
                                                int row = celda.rowini;
                                                int col = celda.colini;
                                                Reproductor reproductor = new Reproductor(username, password, ip, col, row, camara.nombre, celda.id, camara.tipo, this, camara.id, celda.prioridad, 0, 0, this.displaypantalla, estadotelemetria, conexion.overlaylock, this.listenerptz, this.listenertextoconsola,camara.transmisiontranscodificada);
                                                this.lista_reproductores.Add(reproductor);
                                                reproductor.Play();
                                                celdaFromTable.Controls.Add(lista_reproductores[^1].pictureBox);
                                            }
                                            else
                                            {
                                                foreach (Nvr nvr in this.lista_nvr)
                                                {
                                                    if (nvr.id == camara.idnvr)
                                                    {
                                                        string ip = nvr.ip;
                                                        string username = nvr.usuario;
                                                        string password = nvr.password;
                                                        int row = celda.rowini;
                                                        int col = celda.colini;
                                                        Reproductor reproductor = new Reproductor(username, password, ip, col, row, camara.nombre, celda.id, camara.tipo, this, camara.id, celda.prioridad, camara.canal, nvr.id, this.displaypantalla, estadotelemetria, conexion.overlaylock, this.listenerptz, this.listenertextoconsola, camara.transmisiontranscodificada);
                                                        this.lista_reproductores.Add(reproductor);
                                                        reproductor.Play();
                                                        celdaFromTable.Controls.Add(lista_reproductores[^1].pictureBox);

                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                                else
                                {
                                    foreach (Grilla grilla in this.lista_grillas_embeded)
                                    {
                                        if (celda.idgrilla == grilla.id)
                                        {
                                            foreach (ConexionGrillaEmbededCelda conexionembeded in this.lista_conexion_grillas_embeded)
                                            {
                                                if (grilla.id == conexionembeded.idgrilla)
                                                {
                                                    foreach (Celda celdamain in this.lista_celdas)
                                                    {
                                                        if (celdamain.id == conexionembeded.idcelda)
                                                        {
                                                            if (celdamain.idgrilla == this.idgrilla)
                                                            {
                                                                foreach (Camara camara in this.lista_camaras)
                                                                {
                                                                    if (camara.id == idcamaraconexion)
                                                                    {
                                                                        Panel celdaFromTable = celda.panel;
                                                                        //camra con conexion directa
                                                                        if (camara.idnvr == 0)
                                                                        {
                                                                            string ip = camara.ip;
                                                                            string username = camara.usuario;
                                                                            string password = camara.password;
                                                                            int row = celda.rowini;
                                                                            int col = celda.colini;
                                                                            Reproductor reproductor = new Reproductor(username, password, ip, col, row, camara.nombre, celda.id, camara.tipo, this, camara.id, celda.prioridad, 0, 0, this.displaypantalla, estadotelemetria, conexion.overlaylock, this.listenerptz, this.listenertextoconsola, camara.transmisiontranscodificada);
                                                                            this.lista_reproductores.Add(reproductor);
                                                                            reproductor.Play();
                                                                            celdaFromTable.Controls.Add(lista_reproductores[^1].pictureBox);
                                                                        }
                                                                        else
                                                                        {
                                                                            foreach (Nvr nvr in this.lista_nvr)
                                                                            {
                                                                                if (nvr.id == camara.idnvr)
                                                                                {
                                                                                    string ip = nvr.ip;
                                                                                    string username = nvr.usuario;
                                                                                    string password = nvr.password;
                                                                                    int row = celda.rowini;
                                                                                    int col = celda.colini;
                                                                                    Reproductor reproductor = new Reproductor(username, password, ip, col, row, camara.nombre, celda.id, camara.tipo, this, camara.id, celda.prioridad, camara.canal, nvr.id, this.displaypantalla, estadotelemetria, conexion.overlaylock, this.listenerptz, this.listenertextoconsola, camara.transmisiontranscodificada);
                                                                                    this.lista_reproductores.Add(reproductor);
                                                                                    reproductor.Play();
                                                                                    celdaFromTable.Controls.Add(lista_reproductores[^1].pictureBox);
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
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error load camara secondaryla");
                this.listenertextoconsola.setDataConsola("Error load camara secondaryla " + ex);
            }
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!inicio_sistema)
            {
                //cuando se cambia la grilla
                int actualid = this.idgrilla;
                this.idpreviousgrilla = actualid;
                ComboBox _combo = (ComboBox)sender;
                if (_combo.SelectedValue != null)
                {
                    int idnewgrilla = (int)_combo.SelectedValue;
                    if (actualid != idnewgrilla)
                    {
                        foreach (ConexionPantallaGrilla conexion in this.lista_conexion_pantallagrilla)
                        {
                            if (conexion.displaypantalla.Equals(this.displaypantalla))
                            {
                                conexion.idgrilla = idnewgrilla;
                                managerGrilla.updateConexionPantalaGrilla(this.displaypantalla, idnewgrilla);
                                configureGrilla();
                                loadFrames();
                                adjustCamerasOnGrid();
                                loadTelemetrias();
                            }
                        }
                    }
                }
            }
        }

        private void adjustCamerasOnGrid()
        {
            //se añaden los reproductores que quedaron de la grilla anterior a la nueva grilla
            foreach (Celda celda in this.lista_celdas)
            {
                if (celda.idgrilla == this.idgrilla)
                {
                    if (celda.iscuadrante == 1)
                    {
                        foreach (ConexionGrillaEmbededCelda conexiongrilla in this.lista_conexion_grillas_embeded)
                        {
                            if (conexiongrilla.idcelda == celda.id)
                            {
                                foreach (Grilla subgrilla in this.lista_grillas_embeded)
                                {
                                    if (subgrilla.id == conexiongrilla.idgrilla)
                                    {
                                        foreach (Celda subcelda in this.lista_celdas)
                                        {
                                            if (subcelda.idgrilla == subgrilla.id)
                                            {
                                                foreach (Reproductor reproductor in this.lista_reproductores)
                                                {
                                                    if (reproductor.prioridad == subcelda.prioridad)
                                                    {
                                                        subcelda.panel.Controls.Add(reproductor.pictureBox);
                                                        //crea nueva relacion
                                                        int idoldcelda = reproductor.idcelda;
                                                        int idcamara = reproductor.idcamara;
                                                        managerCamaras.updateConexionCamaraCelda(this.displaypantalla, reproductor.idcamara, idoldcelda, subcelda.id);
                                                        foreach (ConexionCamaraCelda conexion in this.lista_conexion_camaracelda)
                                                        {
                                                            if (conexion.displaypantalla.Equals(this.displaypantalla) && conexion.idcelda == idoldcelda && conexion.idcamara == idcamara)
                                                            {
                                                                conexion.idcelda = subcelda.id;
                                                                reproductor.idcelda = subcelda.id;
                                                                break;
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
                    }
                    else
                    {
                        foreach (Reproductor reproductor in this.lista_reproductores)
                        {
                            if (reproductor.prioridad == celda.prioridad)
                            {
                                celda.panel.Controls.Add(reproductor.pictureBox);
                                //crea nueva relacion
                                int idoldcelda = reproductor.idcelda;
                                int idcamara = reproductor.idcamara;
                                managerCamaras.updateConexionCamaraCelda(this.displaypantalla, reproductor.idcamara, idoldcelda, celda.id);
                                foreach (ConexionCamaraCelda conexion in this.lista_conexion_camaracelda)
                                {
                                    if (conexion.displaypantalla.Equals(this.displaypantalla) && conexion.idcelda == idoldcelda && conexion.idcamara == idcamara)
                                    {
                                        conexion.idcelda = celda.id;
                                        reproductor.idcelda = celda.id;
                                        break;
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }

        public void createNewReproductor(int prioridad, int idcamara)
        {
            try
            {
                foreach (Celda celda in this.lista_celdas)
                {
                    if (celda.idgrilla == this.idgrilla)
                    {
                        //verifica si la celda posee una grilla dentro
                        if (celda.iscuadrante == 1)
                        {
                            foreach (ConexionGrillaEmbededCelda conexion in this.lista_conexion_grillas_embeded)
                            {
                                int idcelda = conexion.idcelda;
                                if (idcelda == celda.id)
                                {
                                    int idgrilla = conexion.idgrilla;
                                    foreach (Grilla grillaembeded in this.lista_grillas_embeded)
                                    {
                                        if (grillaembeded.id == idgrilla)
                                        {
                                            //busca las celdas dentro de la subgrilla
                                            foreach (Celda subcelda in this.lista_celdas)
                                            {
                                                if (subcelda.idgrilla == grillaembeded.id)

                                                {
                                                    if (prioridad == subcelda.prioridad)
                                                    {
                                                        foreach (Camara camara in this.lista_camaras)
                                                        {
                                                            if (idcamara == camara.id)
                                                            {
                                                                if (camara.idnvr == 0)
                                                                {
                                                                    Panel celdaFromTable = subcelda.panel;
                                                                    string ip = camara.ip;
                                                                    string username = camara.usuario;
                                                                    string password = camara.password;
                                                                    int row = subcelda.rowini;
                                                                    int col = subcelda.colini;
                                                                    Reproductor reproductor = new Reproductor(username, password, ip, col, row, camara.nombre, subcelda.id, camara.tipo, this, camara.id, subcelda.prioridad, 0, 0, this.displaypantalla, 0, 0, this.listenerptz, this.listenertextoconsola, camara.transmisiontranscodificada);
                                                                    this.lista_reproductores.Add(reproductor);
                                                                    reproductor.Play();
                                                                    celdaFromTable.Controls.Add(lista_reproductores[lista_reproductores.Count - 1].pictureBox);
                                                                    managerCamaras.createNewConexionCamaraCelda(this.displaypantalla, subcelda.id, camara.id);
                                                                    ConexionCamaraCelda _conexion = new ConexionCamaraCelda()
                                                                    {
                                                                        idcamara = camara.id,
                                                                        idcelda = subcelda.id,
                                                                        displaypantalla = this.displaypantalla
                                                                    };
                                                                    this.lista_conexion_camaracelda.Add(_conexion);
                                                                    celda.hasreproductor = true;
                                                                    this.listenertextoconsola.setDataConsola("Nueva reproductor creado " + reproductor.nombre);
                                                                    this.listener.updateGridCamaras();
                                                                }
                                                                else
                                                                {
                                                                    Panel celdaFromTable = subcelda.panel;
                                                                    foreach (Nvr nvr in this.lista_nvr)
                                                                    {
                                                                        if (nvr.id == camara.idnvr)
                                                                        {
                                                                            string ip = nvr.ip;
                                                                            string username = nvr.usuario;
                                                                            string password = nvr.password;
                                                                            int row = subcelda.rowini;
                                                                            int col = subcelda.colini;
                                                                            Reproductor reproductor = new Reproductor(username, password, ip, col, row, camara.nombre, subcelda.id, camara.tipo, this, camara.id, subcelda.prioridad, camara.canal, nvr.id, this.displaypantalla, 0, 0, this.listenerptz, this.listenertextoconsola, camara.transmisiontranscodificada);
                                                                            this.lista_reproductores.Add(reproductor);
                                                                            reproductor.Play();
                                                                            celdaFromTable.Controls.Add(lista_reproductores[lista_reproductores.Count - 1].pictureBox);
                                                                            reproductor.fixImage();
                                                                            managerCamaras.createNewConexionCamaraCelda(this.displaypantalla, subcelda.id, camara.id);
                                                                            ConexionCamaraCelda _conexion = new ConexionCamaraCelda()
                                                                            {
                                                                                idcamara = camara.id,
                                                                                idcelda = subcelda.id,
                                                                                displaypantalla = this.displaypantalla
                                                                            };
                                                                            this.lista_conexion_camaracelda.Add(_conexion);
                                                                            celda.hasreproductor = true;
                                                                            this.listenertextoconsola.setDataConsola("Nueva reproductor creado " + reproductor.nombre);
                                                                            this.listener.updateGridCamaras();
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
                                }
                            }
                        }
                        else
                        {
                            if (prioridad == celda.prioridad)
                            {
                                foreach (Camara camara in this.lista_camaras)
                                {
                                    if (idcamara == camara.id)
                                    {
                                        if (camara.idnvr == 0)
                                        {
                                            Panel celdaFromTable = celda.panel;
                                            string ip = camara.ip;
                                            string username = camara.usuario;
                                            string password = camara.password;
                                            int row = celda.rowini;
                                            int col = celda.colini;
                                            Reproductor reproductor = new Reproductor(username, password, ip, col, row, camara.nombre, celda.id, camara.tipo, this, camara.id, celda.prioridad, 0, 0, this.displaypantalla, 0, 0, this.listenerptz, this.listenertextoconsola, camara.transmisiontranscodificada);
                                            this.lista_reproductores.Add(reproductor);
                                            reproductor.Play();
                                            celdaFromTable.Controls.Add(lista_reproductores[lista_reproductores.Count - 1].pictureBox);
                                            managerCamaras.createNewConexionCamaraCelda(this.displaypantalla, celda.id, camara.id);
                                            ConexionCamaraCelda _conexion = new ConexionCamaraCelda()
                                            {
                                                idcamara = camara.id,
                                                idcelda = celda.id,
                                                displaypantalla = this.displaypantalla
                                            };
                                            this.lista_conexion_camaracelda.Add(_conexion);
                                            celda.hasreproductor = true;
                                            this.listenertextoconsola.setDataConsola("Nueva reproductor creado " + reproductor.nombre);
                                        }
                                        else
                                        {
                                            Panel celdaFromTable = celda.panel;
                                            foreach (Nvr nvr in this.lista_nvr)
                                            {
                                                if (nvr.id == camara.idnvr)
                                                {
                                                    string ip = nvr.ip;
                                                    string username = nvr.usuario;
                                                    string password = nvr.password;
                                                    int row = celda.rowini;
                                                    int col = celda.colini;
                                                    Reproductor reproductor = new Reproductor(username, password, ip, col, row, camara.nombre, celda.id, camara.tipo, this, camara.id, celda.prioridad, camara.canal, nvr.id, this.displaypantalla, 0, 0, this.listenerptz, this.listenertextoconsola,camara.transmisiontranscodificada);
                                                    this.lista_reproductores.Add(reproductor);
                                                    reproductor.Play();
                                                    celdaFromTable.Controls.Add(lista_reproductores[lista_reproductores.Count - 1].pictureBox);
                                                    managerCamaras.createNewConexionCamaraCelda(this.displaypantalla, celda.id, camara.id);
                                                    //reproductor.fixImage();
                                                    ConexionCamaraCelda _conexion = new ConexionCamaraCelda()
                                                    {
                                                        idcamara = camara.id,
                                                        idcelda = celda.id,
                                                        displaypantalla = this.displaypantalla
                                                    };
                                                    this.lista_conexion_camaracelda.Add(_conexion);
                                                    celda.hasreproductor = true;
                                                    this.listenertextoconsola.setDataConsola("Nueva reproductor creado " + reproductor.nombre);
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
            catch (Exception ex)
            {
                Console.WriteLine("error create new reproductor");
                this.listenertextoconsola.setDataConsola("error create new reproductor :" + ex);
            }
        }

        public void CloseStream(int idcelda)
        {
            if (!this.maxcamarainmaxgrillapanelvisible && !this.maxcamarapanelvisible)
            {
                foreach (ConexionCamaraCelda conexion in this.lista_conexion_camaracelda)
                {
                    if (conexion.idcelda == idcelda && conexion.displaypantalla.Equals(this.displaypantalla))
                    {
                        foreach (Reproductor reproductor in this.lista_reproductores)
                        {
                            if (reproductor.idcelda == idcelda)
                            {
                                reproductor.Stop();
                                if (conexion.idcamara == reproductor.idcamara)
                                {
                                    foreach (Camara camara in this.lista_camaras)

                                    {
                                        if (camara.id == reproductor.idcamara)
                                        {
                                            if (camara.idnvr == 0)
                                            {
                                                reproductor.Logout();
                                            }
                                        }
                                    }
                                    managerGrilla.removeConexionCamaraCeldaPantalla(this.displaypantalla, reproductor.idcamara, idcelda);
                                    foreach (Celda celda in this.lista_celdas)
                                    {
                                        if (celda.id == idcelda)
                                        {
                                            celda.panel.Controls.Remove(reproductor.pictureBox);
                                            celda.panel.Refresh();
                                            celda.hasreproductor = false;
                                            PaintCelda(celda.id, 0);
                                            celda.selected = 1;
                                            celda.fakeback.Visible = true;
                                        }
                                    }
                                    this.lista_reproductores.Remove(reproductor);
                                    this.listenertextoconsola.setDataConsola("Reproductor cerrado " + reproductor.nombre);
                                    this.listener.updateGridCamaras();
                                    break;
                                }
                            }
                        }
                    }
                }
            }
        }

        public void PaintCelda(int idcelda, int idcamara)
        {
            foreach (Celda celda in this.lista_celdas)
            {
                if (celda.id == idcelda)
                {
                    celda.panel.Padding = new Padding(3);
                    celda.panel.BackColor = Color.Red;
                    celda.selected = 1;
                }
                else
                {
                    if (celda.iscuadrante == 1)
                    {
                    }
                    else
                    {
                        celda.selected = 0;
                        celda.panel.Padding = new Padding(0);
                        celda.panel.BackColor = Color.FromArgb(20, 20, 20);
                        celda.fakeback.Visible = false;
                    }
                }
            }
            if (!maxgrillapanelvisible)
            {
                this.btnFullScreen.Select();
            }
            if (idcamara != 0)
            {
                foreach (Camara x in this.lista_camaras)
                {
                    if (x.id == idcamara)
                    {
                        if (x.tipo == 1)
                        {
                            this.panel1.Visible = true;
                            if (this.maxgrillapanelvisible)
                            {
                                Console.WriteLine("ptz selected on maximized grid");
                            }
                        }
                        else
                        {
                            this.panel1.Visible = false;
                        }
                    }
                }
            }
            else
            {
                this.panel1.Visible = false;
            }
            this.idcamaraselected = idcamara;
        }

        private void btnFullScreen_Click_1(object sender, EventArgs e)
        {
            maxgrillapanel.Visible = true;
            maxgrillapanelvisible = true;
            this.header.Visible = false;
            this.pnlSubHead.Visible = false;
            this.pnlBotton.Visible = false;
            maxgrillapanel.Controls.Add(this.grilla);
            this.btnFullScreen.Select();
        }

        private void keyPressed(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Escape)
            {
                if (this.maxgrillapanelvisible && !this.maxcamarainmaxgrillapanelvisible)
                {
                    this.maxgrillapanel.Visible = false;
                    this.maxgrillapanelvisible = false;
                    this.header.Visible = true;
                    this.tableLayoutPanel1.Controls.Add(this.grilla, 1, 0);
                    this.header.Visible = true;
                    this.pnlSubHead.Visible = true;
                    btnFullScreen.Visible = true;
                    pnlBotton.Visible = true;
                    this.tableLayoutPanel1.Controls.Add(this.grilla, 1, 0);
                }
                else if (this.maxcamarainmaxgrillapanelvisible)
                {
                    maxcamarainmaxgrillapanel.Visible = false;
                    maxcamarainmaxgrillapanelvisible = false;
                    this.maxgrillapanel.Visible = true;
                    this.maxgrillapanelvisible = true;
                    this.grilla.Visible = true;
                    foreach (Celda celda in this.lista_celdas)
                    {
                        if (celda.id == idceldamaximizedcamara)
                        {
                            int rowini = celda.rowini;
                            int colini = celda.colini;
                            this.grilla.Visible = true;
                            Boolean gridfound = false;
                            this.maxcamarainmaxgrillapanel.Visible = false;
                            this.maxcamarainmaxgrillapanelvisible = false;
                            foreach (Grilla grilla in this.lista_grillas)
                            {
                                if (celda.idgrilla == grilla.id)
                                {
                                    if (this.idgrilla == grilla.id)
                                    {
                                        this.grilla.Controls.Add(celda.panel, colini, rowini);
                                        gridfound = true;
                                    }
                                }
                            }
                            if (!gridfound)
                            {
                                foreach (Grilla grilla in this.lista_grillas_embeded)
                                {
                                    if (celda.idgrilla == grilla.id)
                                    {
                                        grilla.grid.Controls.Add(celda.panel, colini, rowini);
                                        gridfound = true;
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }

        public void setFocusFromMaximized()
        {
            if (this.maxgrillapanelvisible)
            {
                this.btnFullScreen.Select();
            }
        }

        public void fullScreenCamera(int idcelda)
        {
            foreach (Celda celda in this.lista_celdas)
            {
                if (celda.id == idcelda)
                {
                    if (!this.maxgrillapanelvisible)
                    {
                        //si la grilla no esta maximizada
                        if (!this.maxcamarapanelvisible)
                        {
                            //si la camara individual no esta maximizada
                            this.grilla.Visible = false;
                            this.maxcamarapanel.Visible = true;
                            this.maxcamarapanelvisible = true;
                            this.maxcamarapanel.BringToFront();
                            maxcamarapanel.Controls.Add(celda.panel);
                            btnFullScreen.Visible = false;
                        }
                        else
                        {
                            int rowini = celda.rowini;
                            int colini = celda.colini;
                            this.grilla.Visible = true;
                            this.maxcamarapanel.Visible = false;
                            this.maxcamarapanelvisible = false;
                            Boolean gridfound = false;
                            btnFullScreen.Visible = true;
                            foreach (Grilla grilla in this.lista_grillas)
                            {
                                if (celda.idgrilla == grilla.id)
                                {
                                    if (this.idgrilla == grilla.id)
                                    {
                                        this.grilla.Controls.Add(celda.panel, colini, rowini);
                                        gridfound = true;
                                    }
                                }
                            }
                            if (!gridfound)
                            {
                                foreach (Grilla grilla in this.lista_grillas_embeded)
                                {
                                    if (celda.idgrilla == grilla.id)
                                    {
                                        grilla.grid.Controls.Add(celda.panel, colini, rowini);
                                        gridfound = true;
                                    }
                                }
                            }
                        }
                    }
                    else
                    {
                        if (grilla.Visible)
                        {
                            this.grilla.Visible = false;
                            this.maxcamarainmaxgrillapanel.Visible = true;
                            this.maxcamarainmaxgrillapanelvisible = true;
                            maxcamarainmaxgrillapanel.Controls.Add(celda.panel);
                        }
                        else
                        {
                            this.grilla.Visible = true;
                            int rowini = celda.rowini;
                            int colini = celda.colini;
                            this.grilla.Visible = true;
                            this.maxcamarainmaxgrillapanel.Visible = false;
                            this.maxcamarainmaxgrillapanelvisible = false;
                            Boolean gridfound = false;
                            foreach (Grilla grilla in this.lista_grillas)
                            {
                                if (celda.idgrilla == grilla.id)
                                {
                                    if (this.idgrilla == grilla.id)
                                    {
                                        this.grilla.Controls.Add(celda.panel, colini, rowini);
                                        gridfound = true;
                                    }
                                }
                            }
                            if (!gridfound)
                            {
                                foreach (Grilla grilla in this.lista_grillas_embeded)
                                {
                                    if (celda.idgrilla == grilla.id)
                                    {
                                        grilla.grid.Controls.Add(celda.panel, colini, rowini);
                                        gridfound = true;
                                    }
                                }
                            }
                        }
                    }
                }
            }
            this.idceldamaximizedcamara = idcelda;
        }

        public void hideOtherCamerasControls(int idcelda)
        {
            try
            {
                foreach (Reproductor x in this.lista_reproductores)
                {
                    if (x.idcelda != idcelda)
                    {
                        x.hideControls();
                    }
                }
                foreach (TelemetriaContainer container in this.lista_container_telemetria)
                {
                    if (container.idcelda != idcelda)
                    {
                        if (container.buttonoverlay.Visible)
                        {
                            container.buttonoverlay.Visible = false;
                        }
                    }
                }
                foreach (Celda celda in this.lista_celdas)
                {
                    if (celda.iscuadrante == 0)
                    {
                        celda.panel.Padding = new Padding(0);
                        celda.panel.BackColor = Color.FromArgb(20, 20, 20);
                        celda.fakeback.Visible = false;
                    }
                    foreach (Reproductor rep in this.lista_reproductores)
                    {
                        if (rep.idcelda == celda.id)
                        {
                            if (rep.alimentando)
                            {
                                celda.panel.Padding = new Padding(3);
                                if (celda.panel.BackColor != Color.FromArgb(0, 160, 0))
                                {
                                    celda.panel.BackColor = Color.FromArgb(0, 160, 0);
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("hideOtherCamerasControls: " + ex.Message);
            }
        }

        private void treeView1_MouseEnter(object sender, EventArgs e)
        {
            this.lista_reproductores.ForEach(x =>
            {
                x.hideControls();
            });
        }

        private void header_MouseEnter(object sender, EventArgs e)
        {
            this.lista_reproductores.ForEach(x =>
            {
                x.hideControls();
            });
        }

        private void grilla_MouseEnter(object sender, EventArgs e)
        {
            this.lista_reproductores.ForEach(x =>
            {
                x.hideControls();
            });
        }

        public void pantallaActivaSelected(string displaypantalla)
        {
        }

        public void refreshReproductor(int idcelda)
        {
            foreach (Reproductor rep in this.lista_reproductores)
            {
                int idceldareproductor = rep.idcelda;
                foreach (Celda celda in this.lista_celdas)
                {
                    if (celda.id == idcelda)
                    {
                        rep.pictureBox.Refresh();
                        celda.panel.Refresh();
                    }
                }
            }
        }

        public void setDataFromMqtt(string str, string topic)
        {
            foreach (Telemetria telemetria in this.lista_telemetria)
            {
                try
                {
                    if (telemetria.ruta.Equals(topic))
                        this.Invoke((MethodInvoker)delegate
                        {
                            telemetria.setDataTelemetria(str);
                        });
                }
                catch (Exception)
                {
                    Console.WriteLine("error set data mqtt secondary");
                }
            }
        }

        public Point getScreenLocation()
        {
            return this.Location;
        }

        internal void notifyGridCreated()
        {
            int oldgrilla = 0;
            try
            {
                oldgrilla = (int)this.comboBox2.SelectedValue;
            }
            catch (Exception)
            {

            }
            this.lista_grillas = managerGrilla.getGrillas();
            this.lista_celdas = managerGrilla.getCeldas();
            this.lista_grillas_embeded = managerGrilla.getGrillasEmbeded();
            this.lista_conexion_grillas_embeded = managerGrilla.getConexionGrillasEmbeded();
            this.loadComboGrillas();
            this.comboBox2.SelectedValue = oldgrilla;
        }

        private void treeView1_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            int idcamara = 0;
            int idcelda = 0;
            // 0: añade camara a siguiente celda diponible, 1: añade camara en celda seleccionada
            try
            {
                foreach (Celda celda in this.lista_celdas)
                {
                    if (celda.selected == 1)
                    {
                        idcelda = celda.id;
                        if (!celda.hasreproductor)
                        {
                            try
                            {
                                TreeView tv = sender as TreeView;
                                foreach (TreeNode tn in tv.Nodes)
                                {
                                    TreeNode jaulatree = tn;
                                    foreach (TreeNode camaratree in jaulatree.Nodes)
                                    {
                                        foreach (TreeNode camara in camaratree.Nodes)
                                        {
                                            if (camara.IsSelected)
                                            {
                                                Console.WriteLine("Selected camara " + camara.Text);
                                                idcamara = (int)camara.Tag;
                                                break;
                                            }
                                        }
                                    }
                                }
                                if (idcamara != 0)
                                {
                                    celda.fakeback.Visible = false;
                                    this.createNewReproductor(celda.prioridad, idcamara);
                                }
                            }
                            catch (Exception)
                            {
                                Console.WriteLine("error duble click sec");
                            }
                        }
                    }
                }
            }
            catch (Exception )
            {

            }
        }

        private void grilla_MouseHover(object sender, EventArgs e)
        {
            this.lista_reproductores.ForEach(x =>
            {
                x.hideControls();
            });
        }

        public void reloadOsd()
        {
            this.lista_osd = this.managerOsd.getOsds();
        }

        internal void updateRelacionDisplay()
        {
        }

        private void Secondary_LocationChanged(object sender, EventArgs e)
        {
            this.Location = checkBounds();
        }

        private Point checkBounds()
        {
            Point point = new Point();
            int checkleft = 0;
            int checkbottom = 0;
            int checktop = 0;
            //int checkright = 0;
            point = this.Location;
            foreach (Screen screen in Screen.AllScreens)
            {
                if (screen.Bounds.X < checkleft)
                {
                    checkleft = screen.Bounds.X;
                }
                if ((screen.Bounds.Y + screen.Bounds.Height) > checkbottom)
                {
                    checkbottom = screen.Bounds.Y + screen.Bounds.Height;
                }
                if (screen.Bounds.Y < checktop)
                {
                    checktop = screen.Bounds.Y;
                }
                //Console.WriteLine(screen.DeviceName + " bounds: " + screen.Bounds + " Working area: " + screen.WorkingArea);
            }
            if (this.Location.X < checkleft)
            {
                point = new Point(checkleft, point.Y);
            }
            if (this.Location.Y > checkbottom)
            {
                point = new Point(this.Location.X, checkbottom);
            }
            if (this.Location.Y < checktop)
            {
                point = new Point(this.Location.X + 12, checktop + 11);
            }
            return point;
            //Console.WriteLine(this.Location);
        }

        private void guna2ImageButton8_MouseDown(object sender, MouseEventArgs e)
        {
            //ptz move up start
            foreach (Reproductor x in this.lista_reproductores)
            {
                if (x.idcamara == this.idcamaraselected)
                {
                    if (x.tipo == 1)
                    {
                        x.ptzMoveUpStart(this.trackBar1.Value);
                    }
                }
            }
        }

        private void guna2ImageButton8_MouseUp_1(object sender, MouseEventArgs e)
        {
            //ptz move up stop
            foreach (Reproductor x in this.lista_reproductores)
            {
                if (x.idcamara == this.idcamaraselected)
                {
                    if (x.tipo == 1)
                    {
                        x.ptzMoveUpStop();
                    }
                }
            }
        }

        private void guna2ImageButton12_MouseDown(object sender, MouseEventArgs e)
        {
            //ptz move zoom out stop
            foreach (Reproductor x in this.lista_reproductores)
            {
                if (x.idcamara == this.idcamaraselected)
                {
                    if (x.tipo == 1)
                    {
                        x.ptzMoveUpLeftStart(this.trackBar1.Value);
                    }
                }
            }
        }

        private void guna2ImageButton12_MouseUp(object sender, MouseEventArgs e)
        {
            //ptz move zoom out stop
            foreach (Reproductor x in this.lista_reproductores)
            {
                if (x.idcamara == this.idcamaraselected)
                {
                    if (x.tipo == 1)
                    {
                        x.ptzMoveUpLeftStop();
                    }
                }
            }
        }

        private void guna2ImageButton9_MouseDown(object sender, MouseEventArgs e)
        {
            //ptz move left start
            foreach (Reproductor x in this.lista_reproductores)
            {
                if (x.idcamara == this.idcamaraselected)
                {
                    if (x.tipo == 1)
                    {
                        x.ptzMoveLeftStart(this.trackBar1.Value);
                    }
                }
            }
        }

        private void guna2ImageButton9_MouseUp(object sender, MouseEventArgs e)
        {
            //ptz move left stop
            foreach (Reproductor x in this.lista_reproductores)
            {
                if (x.idcamara == this.idcamaraselected)
                {
                    if (x.tipo == 1)
                    {
                        x.ptzMoveLeftStop();
                    }
                }
            }
        }

        private void guna2ImageButton14_MouseDown(object sender, MouseEventArgs e)
        {
            //ptz down left start
            foreach (Reproductor x in this.lista_reproductores)
            {
                if (x.idcamara == this.idcamaraselected)
                {
                    if (x.tipo == 1)
                    {
                        x.ptzMoveDownLeftStart(this.trackBar1.Value);
                    }
                }
            }
        }

        private void guna2ImageButton14_MouseUp(object sender, MouseEventArgs e)
        {
            //ptz down left stop
            foreach (Reproductor x in this.lista_reproductores)
            {
                if (x.idcamara == this.idcamaraselected)
                {
                    if (x.tipo == 1)
                    {
                        x.ptzMoveDownLeftStop();
                    }
                }
            }
        }

        private void guna2ImageButton10_MouseDown(object sender, MouseEventArgs e)
        {
            //ptz move down start
            foreach (Reproductor x in this.lista_reproductores)
            {
                if (x.idcamara == this.idcamaraselected)
                {
                    if (x.tipo == 1)
                    {
                        x.ptzMoveDownStart(this.trackBar1.Value);
                    }
                }
            }
        }

        private void guna2ImageButton10_MouseUp(object sender, MouseEventArgs e)
        {
            //ptz move down stop
            foreach (Reproductor x in this.lista_reproductores)
            {
                if (x.idcamara == this.idcamaraselected)
                {
                    if (x.tipo == 1)
                    {
                        x.ptzMoveDownStop();
                    }
                }
            }
        }

        private void guna2ImageButton15_MouseDown(object sender, MouseEventArgs e)
        {
            //ptz down right start
            foreach (Reproductor x in this.lista_reproductores)
            {
                if (x.idcamara == this.idcamaraselected)
                {
                    if (x.tipo == 1)
                    {
                        x.ptzMoveDownRightStart(this.trackBar1.Value);
                    }
                }
            }
        }

        private void guna2ImageButton15_MouseUp(object sender, MouseEventArgs e)
        {
            //ptz down right stop
            foreach (Reproductor x in this.lista_reproductores)
            {
                if (x.idcamara == this.idcamaraselected)
                {
                    if (x.tipo == 1)
                    {
                        x.ptzMoveDownRightStop();
                    }
                }
            }
        }

        private void guna2ImageButton11_MouseDown(object sender, MouseEventArgs e)
        {
            //ptz move right start
            foreach (Reproductor x in this.lista_reproductores)
            {
                if (x.idcamara == this.idcamaraselected)
                {
                    if (x.tipo == 1)
                    {
                        x.ptzMoveRightStart(this.trackBar1.Value);
                    }
                }
            }
        }

        private void guna2ImageButton11_MouseUp(object sender, MouseEventArgs e)
        {
            //ptz move right stop
            foreach (Reproductor x in this.lista_reproductores)
            {
                if (x.idcamara == this.idcamaraselected)
                {
                    if (x.tipo == 1)
                    {
                        x.ptzMoveRightStop();
                    }
                }
            }
        }

        private void guna2ImageButton13_MouseDown(object sender, MouseEventArgs e)
        {
            //ptz top right start
            foreach (Reproductor x in this.lista_reproductores)
            {
                if (x.idcamara == this.idcamaraselected)
                {
                    if (x.tipo == 1)
                    {
                        x.ptzMoveUpRightStart(this.trackBar1.Value);
                    }
                }
            }
        }

        private void guna2ImageButton13_MouseUp(object sender, MouseEventArgs e)
        {
            //ptz top right stop
            foreach (Reproductor x in this.lista_reproductores)
            {
                if (x.idcamara == this.idcamaraselected)
                {
                    if (x.tipo == 1)
                    {
                        x.ptzMoveUpRightStop();
                    }
                }
            }
        }

        private void guna2ImageButton16_MouseDown(object sender, MouseEventArgs e)
        {
            //ptz move zoom in start
            foreach (Reproductor x in this.lista_reproductores)
            {
                if (x.idcamara == this.idcamaraselected)
                {
                    if (x.tipo == 1)
                    {
                        x.ptzZoomInStart(this.trackBar1.Value);
                    }
                }
            }
        }

        private void guna2ImageButton16_MouseUp(object sender, MouseEventArgs e)
        {
            //ptz move zoom in stop
            foreach (Reproductor x in this.lista_reproductores)
            {
                if (x.idcamara == this.idcamaraselected)
                {
                    if (x.tipo == 1)
                    {
                        x.ptzZoomInStop();
                    }
                }
            }
        }

        private void guna2ImageButton17_MouseDown(object sender, MouseEventArgs e)
        {
            //ptz move zoom out start
            foreach (Reproductor x in this.lista_reproductores)
            {
                if (x.idcamara == this.idcamaraselected)
                {
                    if (x.tipo == 1)
                    {
                        x.ptzZoomOutStart(this.trackBar1.Value);
                    }
                }
            }
        }

        private void guna2ImageButton17_MouseUp(object sender, MouseEventArgs e)
        {
            //ptz move zoom out stop
            foreach (Reproductor x in this.lista_reproductores)
            {
                if (x.idcamara == this.idcamaraselected)
                {
                    if (x.tipo == 1)
                    {
                        x.ptzZoomOutStop();
                    }
                }
            }
        }

        private void guna2ImageButton18_MouseDown(object sender, MouseEventArgs e)
        {
            //ptz focos in start
            foreach (Reproductor x in this.lista_reproductores)
            {
                if (x.idcamara == this.idcamaraselected)
                {
                    if (x.tipo == 1)
                    {
                        x.ptzFocusInStart();
                    }
                }
            }
        }

        private void guna2ImageButton18_MouseUp(object sender, MouseEventArgs e)
        {
            //ptz focos in stop
            foreach (Reproductor x in this.lista_reproductores)
            {
                if (x.idcamara == this.idcamaraselected)
                {
                    if (x.tipo == 1)
                    {
                        x.ptzFocusInStop();
                    }
                }
            }
        }

        private void guna2ImageButton19_MouseDown(object sender, MouseEventArgs e)
        {
            //ptz focos in stop
            foreach (Reproductor x in this.lista_reproductores)
            {
                if (x.idcamara == this.idcamaraselected)
                {
                    if (x.tipo == 1)
                    {
                        x.ptzFocusOutStart();
                    }
                }
            }
        }

        private void guna2ImageButton19_MouseUp(object sender, MouseEventArgs e)
        {
            //ptz focos in stop
            foreach (Reproductor x in this.lista_reproductores)
            {
                if (x.idcamara == this.idcamaraselected)
                {
                    if (x.tipo == 1)
                    {
                        x.ptzFocusOutStop();
                    }
                }
            }
        }

        private void guna2ImageButton21_MouseDown(object sender, MouseEventArgs e)
        {
            //ptz move zoom out stop
            foreach (Reproductor x in this.lista_reproductores)
            {
                if (x.idcamara == this.idcamaraselected)
                {
                    if (x.tipo == 1)
                    {
                        x.ptzActivateWiperStart();
                    }
                }
            }
        }

        private void guna2ImageButton21_MouseUp(object sender, MouseEventArgs e)
        {
            //ptz move zoom out stop
            foreach (Reproductor x in this.lista_reproductores)
            {
                if (x.idcamara == this.idcamaraselected)
                {
                    if (x.tipo == 1)
                    {
                        x.ptzActivateWiperStop();
                    }
                }
            }
        }

        private void guna2ImageButton22_MouseClick(object sender, MouseEventArgs e)
        {
            if (guna2ImageButton22.Checked)
            {
                guna2ImageButton22.Checked = false;
                foreach (Reproductor x in this.lista_reproductores)
                {
                    if (x.idcamara == this.idcamaraselected)
                    {
                        if (x.tipo == 1)
                        {
                            x.ptzLightsOff();
                        }
                    }
                }
            }
            else
            {
                guna2ImageButton22.Checked = true;
                foreach (Reproductor x in this.lista_reproductores)
                {
                    if (x.idcamara == this.idcamaraselected)
                    {
                        if (x.tipo == 1)
                        {
                            x.ptzLightsOn();
                        }
                    }
                }
            }
        }

        internal void ptzMoveDownStart(int speed, int idcamara, int idcelda)
        {
            foreach (Reproductor reproductor in this.lista_reproductores)
            {
                if (reproductor.idcamara == idcamara && reproductor.idcelda == idcelda)
                {
                    reproductor.ptzMoveDownStart(speed);
                }
            }
        }

        internal void ptzMoveDownStop(int idcamara, int idcelda)
        {
            foreach (Reproductor reproductor in this.lista_reproductores)
            {
                if (reproductor.idcamara == idcamara && reproductor.idcelda == idcelda)
                {
                    reproductor.ptzMoveDownStop();
                }
            }
        }

        internal void startFocusOut(int idcamara, int idcelda, int idcelda1)
        {
            foreach (Reproductor reproductor in this.lista_reproductores)
            {
                if (reproductor.idcamara == idcamara && reproductor.idcelda == idcelda)
                {
                    reproductor.ptzFocusOutStart();
                }
            }
        }

        internal void stopFocusIn(int idcamara, int idcelda)
        {
            foreach (Reproductor reproductor in this.lista_reproductores)
            {
                if (reproductor.idcamara == idcamara && reproductor.idcelda == idcelda)
                {
                    reproductor.ptzFocusInStart();
                }
            }
        }

        internal void ptzMoveUpstart(int speed, int idcamara, int idcelda)
        {
            foreach (Reproductor reproductor in this.lista_reproductores)
            {
                if (reproductor.idcamara == idcamara && reproductor.idcelda == idcelda)
                {
                    reproductor.ptzMoveUpStart(speed);
                }
            }
        }

        internal void ptzMoveUpStop(int idcamara, int idcelda)
        {
            foreach (Reproductor reproductor in this.lista_reproductores)
            {
                if (reproductor.idcamara == idcamara && reproductor.idcelda == idcelda)
                {
                    reproductor.ptzMoveUpStop();
                }
            }
        }

        internal void ptzMoveRightStart(int speed, int idcamara, int idcelda)
        {
            foreach (Reproductor reproductor in this.lista_reproductores)
            {
                if (reproductor.idcamara == idcamara && reproductor.idcelda == idcelda)
                {
                    reproductor.ptzMoveRightStart(speed);
                }
            }
        }

        internal void ptzMoveRightStop(int idcamara, int idcelda)
        {
            foreach (Reproductor reproductor in this.lista_reproductores)
            {
                if (reproductor.idcamara == idcamara && reproductor.idcelda == idcelda)
                {
                    reproductor.ptzMoveRightStop();
                }
            }
        }

        internal void ptzMoveLeftStart(int speed, int idcamara, int idcelda)
        {
            foreach (Reproductor reproductor in this.lista_reproductores)
            {
                if (reproductor.idcamara == idcamara && reproductor.idcelda == idcelda)
                {
                    reproductor.ptzMoveLeftStart(speed);
                }
            }
        }

        internal void ptzMoveLeftStop(int idcamara, int idcelda)
        {
            foreach (Reproductor reproductor in this.lista_reproductores)
            {
                if (reproductor.idcamara == idcamara && reproductor.idcelda == idcelda)
                {
                    reproductor.ptzMoveLeftStop();
                }
            }
        }

        internal void ptzMoveUpRightStart(int speed, int idcamara, int idcelda)
        {
            foreach (Reproductor reproductor in this.lista_reproductores)
            {
                if (reproductor.idcamara == idcamara && reproductor.idcelda == idcelda)
                {
                    reproductor.ptzMoveUpRightStart(speed);
                }
            }
        }

        internal void ptzMoveRightUpStop(int idcamara, int idcelda)
        {
            foreach (Reproductor reproductor in this.lista_reproductores)
            {
                if (reproductor.idcamara == idcamara && reproductor.idcelda == idcelda)
                {
                    reproductor.ptzMoveUpRightStop();
                }
            }
        }

        internal void ptzMoveDownRightStart(int speed, int idcamara, int idcelda)
        {
            foreach (Reproductor reproductor in this.lista_reproductores)
            {
                if (reproductor.idcamara == idcamara && reproductor.idcelda == idcelda)
                {
                    reproductor.ptzMoveDownRightStart(speed);
                }
            }
        }

        internal void ptzMovedownRightStop(int idcamara, int idcelda)
        {
            foreach (Reproductor reproductor in this.lista_reproductores)
            {
                if (reproductor.idcamara == idcamara && reproductor.idcelda == idcelda)
                {
                    reproductor.ptzMoveDownRightStop();
                }
            }
        }

        internal void ptzMoveUpLeftStart(int speed, int idcamara, int idcelda)
        {
            foreach (Reproductor reproductor in this.lista_reproductores)
            {
                if (reproductor.idcamara == idcamara && reproductor.idcelda == idcelda)
                {
                    reproductor.ptzMoveUpLeftStart(speed);
                }
            }
        }

        internal void ptzMoveUpLeftStop(int idcamara, int idcelda)
        {
            foreach (Reproductor reproductor in this.lista_reproductores)
            {
                if (reproductor.idcamara == idcamara && reproductor.idcelda == idcelda)
                {
                    reproductor.ptzMoveUpLeftStop();
                }
            }
        }

        internal void ptzMoveDownLeftStart(int speed, int idcamara, int idcelda)
        {
            foreach (Reproductor reproductor in this.lista_reproductores)
            {
                if (reproductor.idcamara == idcamara && reproductor.idcelda == idcelda)
                {
                    reproductor.ptzMoveDownLeftStart(speed);
                }
            }
        }

        internal void ptzMoveDownLeftStop(int idcamara, int idcelda)
        {
            foreach (Reproductor reproductor in this.lista_reproductores)
            {
                if (reproductor.idcamara == idcamara && reproductor.idcelda == idcelda)
                {
                    reproductor.ptzMoveDownLeftStop();
                }
            }
        }

        internal void ptzZoomOutStart(int speed, int idcamara, int idcelda)
        {
            foreach (Reproductor reproductor in this.lista_reproductores)
            {
                if (reproductor.idcamara == idcamara && reproductor.idcelda == idcelda)
                {
                    reproductor.ptzZoomOutStart(speed);
                }
            }
        }

        internal void ptzZoomInStart(int speed, int idcamara, int idcelda)
        {
            foreach (Reproductor reproductor in this.lista_reproductores)
            {
                if (reproductor.idcamara == idcamara && reproductor.idcelda == idcelda)
                {
                    reproductor.ptzZoomInStart(speed);
                }
            }
        }

        internal void ptzZoomInStop(int idcamara, int idcelda)
        {
            foreach (Reproductor reproductor in this.lista_reproductores)
            {
                if (reproductor.idcamara == idcamara && reproductor.idcelda == idcelda)
                {
                    reproductor.ptzZoomInStop();
                }
            }
        }

        internal void ptzZoomOutStop(int idcamara, int idcelda)
        {
            foreach (Reproductor reproductor in this.lista_reproductores)
            {
                if (reproductor.idcamara == idcamara && reproductor.idcelda == idcelda)
                {
                    reproductor.ptzZoomOutStop();
                }
            }
        }

        internal void ptzActivateWiperStart(int speed, int idcamara, int idcelda)
        {
            foreach (Reproductor reproductor in this.lista_reproductores)
            {
                if (reproductor.idcamara == idcamara && reproductor.idcelda == idcelda)
                {
                    reproductor.ptzActivateWiperStart();
                }
            }
        }

        internal void ptzActivateWiperStop(int idcamara, int idcelda)
        {
            foreach (Reproductor reproductor in this.lista_reproductores)
            {
                if (reproductor.idcamara == idcamara && reproductor.idcelda == idcelda)
                {
                    reproductor.ptzActivateWiperStop();
                }
            }
        }

        internal void ptzStopFocusOut(int idcamara, int idcelda)
        {
            foreach (Reproductor reproductor in this.lista_reproductores)
            {
                if (reproductor.idcamara == idcamara && reproductor.idcelda == idcelda)
                {
                    reproductor.ptzFocusOutStop();
                }
            }
        }

        public void showCameraTelemetrie(int idcelda)
        {
            Boolean celdaembeded = false;
            //verifica si la celda esta dentro de un cuadrante
            foreach (Celda celda in this.lista_celdas)
            {
                if (celda.id == idcelda)
                {
                    if (celda.idgrilla != this.idgrilla)
                    {
                        celdaembeded = true;
                    }
                }
            }
            if (celdaembeded)
            {
                foreach (Celda subcelda in this.lista_celdas)
                {
                    if (subcelda.id == idcelda)
                    {
                        foreach (Grilla subgrilla in this.lista_grillas_embeded)
                        {
                            if (subcelda.idgrilla == subgrilla.id)
                            {
                                foreach (ConexionGrillaEmbededCelda conexion in this.lista_conexion_grillas_embeded)
                                {
                                    foreach (Celda celdamain in this.lista_celdas)
                                    {
                                        if (celdamain.id == conexion.idcelda && conexion.idgrilla == subgrilla.id)
                                        {
                                            foreach (TelemetriaContainer container in this.lista_container_telemetria)
                                            {
                                                if (container.idcelda == celdamain.id)
                                                {
                                                    if (!container.pnlcontenedor.Visible)
                                                    {
                                                        container.buttonoverlay.Visible = true;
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
            }
            else
            {
                foreach (TelemetriaContainer container in this.lista_container_telemetria)
                {
                    if (container.idcelda == idcelda)
                    {
                        if (!container.pnlcontenedor.Visible)
                        {
                            container.buttonoverlay.Visible = true;
                        }
                    }
                }
            }
        }

        internal void updateTreeView()
        {
            this.lista_camaras = managerCamaras.getCamaras();
            this.lista_categorias = this.managerCategoria.getCategorias();
            this.lista_subcategorias = this.managerCategoria.getSubCategorias();
            this.loadTreeView();
        }

        internal int[] getStreamsSecondary(int id)
        {
            int[] count = new int[4];
            int camerastreaming = 0;
            foreach (Reproductor reproductor in this.lista_reproductores)
            {
                if (reproductor.idcamara == id)
                {
                    count[0]++;

                    if (reproductor.m_lRealHandle != -1)
                    {
                        camerastreaming = 1;

                        if (reproductor.lpPreviewInfo.dwStreamType == 0)
                        {
                            count[2]++;
                        }
                        else
                        {
                            count[3]++;
                        }
                    }
                }
            }
            count[1] = camerastreaming;
            return count;
        }


        private void btnPanelView_MouseUp(object sender, MouseEventArgs e)
        {
            if (this.maxgrillapanelvisible == true)
            {
                this.maxgrillapanel.Visible = false;
                this.maxgrillapanelvisible = false;
                this.sidebar.Visible = true;
                this.tableLayoutPanel1.Controls.Add(this.grilla, 1, 0);
            }
            else
            {
                maxgrillapanel.Visible = true;
                maxgrillapanelvisible = true;
                this.pnlSubHead.Visible = true;
                maxgrillapanel.Controls.Add(this.grilla);
            }
        }

        private void btnFullScreen_MouseUp(object sender, MouseEventArgs e)
        {
            maxgrillapanel.Visible = true;
            maxgrillapanelvisible = true;
            this.header.Visible = false;
            this.pnlSubHead.Visible = false;
            maxgrillapanel.Controls.Add(this.grilla);
        }

        internal void maximizeCamaraOrder(int idcamara)
        {
            foreach (Reproductor reproductor in this.lista_reproductores)
            {
                if (reproductor.idcamara == idcamara)
                {
                    reproductor.maximizeStream();
                    break;
                }
            }
        }

        internal void IdentificarCelda(int idcamara)
        {
            this.PaintCelda(0, 0);
            foreach (ConexionCamaraCelda conexion in this.lista_conexion_camaracelda)
            {
                if (conexion.displaypantalla.Equals(this.displaypantalla))
                {
                    if (conexion.idcamara == idcamara)
                    {
                        foreach (Celda celda in this.lista_celdas)
                        {
                            if (celda.id == conexion.idcelda)
                            {
                                celda.panel.BackColor = Color.Red;
                                celda.panel.Padding = new System.Windows.Forms.Padding(3);
                            }
                        }
                    }
                }
            }
        }

        internal void closeStreamsOfCamara(int idcamara)
        {
            if (this.maxcamarapanelvisible || this.maxcamarainmaxgrillapanelvisible)
            {
                fullScreenCamera(this.idceldamaximizedcamara);
            }
            foreach (Reproductor reproductor in this.lista_reproductores)
            {
                if (reproductor.idcamara == idcamara)
                {
                    reproductor.Stop();
                }
            }
            managerGrilla.removeAllCamaraConection(idcamara); Boolean camarastill = true;
            while (camarastill)
            {
                try
                {
                    int countercamaras = 0;
                    foreach (Reproductor reproductor in this.lista_reproductores)
                    {
                        if (reproductor.idcamara == idcamara)
                        {
                            foreach (Celda celda in this.lista_celdas)
                            {
                                if (celda.id == reproductor.idcelda)
                                {
                                    countercamaras++;
                                    celda.panel.Controls.Remove(reproductor.pictureBox);
                                    lista_reproductores.Remove(reproductor);
                                }
                            }
                        }
                    }
                    if (countercamaras == 0)
                    {
                        camarastill = false;
                    }
                }
                catch (Exception)
                {
                    Console.WriteLine("Controlated error ");
                }
            }
            this.lista_reproductores.RemoveAll(item => item.idcamara == idcamara);
            this.lista_conexion_camaracelda.RemoveAll(item => item.idcamara == idcamara);
            this.PaintCelda(0, 0);
        }

        internal void ptzMovePreset(int preset, int idcamara, int idcelda)
        {
            foreach (Reproductor reproductor in this.lista_reproductores)
            {
                if (reproductor.idcamara == idcamara && reproductor.idcelda == idcelda)
                {
                    reproductor.ptzMovePreset(preset);
                }
            }
        }

        internal void updateCamaras()
        {
            lista_camaras = managerCamaras.getCamaras();
            foreach (Reproductor reproductor in this.lista_reproductores)
            {
                foreach (Camara camara in this.lista_camaras)
                {
                    if (reproductor.idcamara == camara.id)
                    {
                        reproductor.nombre = camara.nombre;
                        reproductor.idnvr = camara.idnvr;
                        reproductor.DVRUserName = camara.usuario;
                        reproductor.DVRPassword = camara.password;
                        reproductor.DVRIPAddress = camara.ip;
                        reproductor.canal = camara.canal;
                        reproductor.updatePreviewConnectionConfig();
                    }
                }
            }
            this.loadTreeView();
        }

        internal void updateNvrs()
        {
            this.lista_nvr = this.managerNvr.getNvrs();
            foreach (Nvr nvr in this.lista_nvr)
            {
                foreach (LoginNvr lnvr in this.lista_loginnvr)
                {
                    if (nvr.id == lnvr.idnvr)
                    {
                        if (!nvr.usuario.Equals(lnvr.DVRUserName) || !nvr.password.Equals(lnvr.DVRPassword) || !nvr.ip.Equals(lnvr.DVRIPAddress))
                        {
                            int oldid = lnvr.m_lUserID;
                            lnvr.DVRIPAddress = nvr.ip;
                            lnvr.DVRUserName = nvr.usuario;
                            lnvr.DVRPassword = nvr.password;
                            lnvr.Login();
                            lnvr.removeOldHandler(oldid);
                        }
                    }
                }
            }
        }

        void InterfaceTelemetria.addTelemetriaTomain(Telemetria telemetria)
        {
            this.lista_telemetria.Add(telemetria);
        }

        void InterfaceTelemetria.adjustTelemetria(Point p)
        {
            foreach (Telemetria telemetria in this.lista_telemetria)
            {
                if (telemetria.ismoving)
                {
                    telemetria.adjustPosition(p);
                    telemetria.ismoving = false;
                }
            }
        }

        void InterfaceTelemetria.editTelemetria(Telemetria telemetria)
        {
            foreach (Telemetria t in this.lista_telemetria)
            {
                if (t.id == telemetria.id)
                {
                    if (t.idtipo == 1)
                    {
                        int tipoconexion = telemetria.idtipo;
                        if (tipoconexion == 1)
                        {
                            //conexion mqtt
                            string origen = telemetria.origen;
                            string usuario = telemetria.usuario;
                            string password = telemetria.password;
                            string ruta = telemetria.ruta;
                            string nombrevariable = telemetria.nombrevariable;
                            string nombre = telemetria.nombre;
                            int idtipo = telemetria.idtipo;
                            string nombrevalor = telemetria.nombrevalor;
                            if (!t.ruta.Equals(ruta))
                            {
                                t.ruta = ruta;
                            }
                            if (!t.origen.Equals(origen))
                            {
                                t.origen = origen;
                            }
                            if (!t.usuario.Equals(usuario))
                            {
                                t.usuario = usuario;
                            }
                            if (!t.password.Equals(password))
                            {
                                t.password = password;
                            }
                            if (!t.nombrevariable.Equals(nombrevariable))
                            {
                                t.nombrevariable = nombrevariable;
                            }
                            if (!t.nombre.Equals(nombre))
                            {
                                t.nombre = nombre;
                            }
                            if (t.idtipo != idtipo)
                            {
                                //check cambio de tipo
                            }
                            if (!t.nombrevalor.Equals(nombrevalor))
                            {
                                t.nombrevalor = nombrevalor;
                                t.renameHeader();
                            }
                        }
                    }
                    else if (telemetria.idtipo == 0)
                    {
                        t.nombrevalor = telemetria.nombrevalor;
                        t.setDataTelemetriaOff();
                    }
                }
            }
        }

        void InterfaceTelemetria.removeTelemetria(int ideliminar)
        {
            foreach (Telemetria telemetria in this.lista_telemetria)
            {
                if (telemetria.id == ideliminar)
                {
                    telemetria.textotelemetria.Parent.Controls.Remove(telemetria.textotelemetria);
                    this.lista_telemetria.Remove(telemetria);
                    break;
                }
            }
        }

        void InterfaceTelemetria.updateEstiloTelemetria(Telemetria telemetria)
        {
            foreach (Telemetria te in this.lista_telemetria)
            {
                if (telemetria.id == te.id)
                {
                    te.updateGraphics(telemetria);
                }
            }
        }

        private void guna2ComboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            foreach (Celda celda in this.lista_celdas)
            {
                if (celda.selected == 1)
                {
                    foreach (Reproductor reproductor in this.lista_reproductores)
                    {
                        if (reproductor.idcelda == celda.id)
                        {
                            int preset = this.guna2ComboBox1.SelectedIndex + 1;
                            reproductor.ptzMovePreset(preset);
                        }
                    }
                }
            }
        }

        internal Reproductor checkIfCamaraStreaming(int idcamara)
        {
            Reproductor mimereproductor = null;
            foreach (Reproductor reproductor in this.lista_reproductores)
            {
                if (reproductor.idcamara == idcamara)
                {
                    mimereproductor = new Reproductor();
                    mimereproductor.idcamara = idcamara;
                    mimereproductor.idcelda = reproductor.idcelda;
                    mimereproductor.displaypantalla = this.displaypantalla;
                    mimereproductor.nombre = reproductor.nombre;
                    break;
                }
            }
            return mimereproductor;
        }

        private void btnSemiFull_Click(object sender, EventArgs e)
        {
            if (!btnSemiFull.Checked)
            {
                maxgrillapanel.Visible = true;
                maxgrillapanelvisible = true;
                this.header.Visible = false;
                this.pnlSubHead.Visible = true;
                this.pnlBotton.Visible = true;
                maxgrillapanel.Controls.Add(this.grilla);
                this.btnFullScreen.Select();
                btnSemiFull.Checked = true;
            }
            else
            {
                this.maxgrillapanel.Visible = false;
                this.maxgrillapanelvisible = false;
                this.header.Visible = true;
                this.tableLayoutPanel1.Controls.Add(this.grilla, 1, 0);
                this.header.Visible = true;
                this.pnlSubHead.Visible = true;
                btnFullScreen.Visible = true;
                pnlBotton.Visible = true;
                btnSemiFull.Checked = false;
            }
        }

        private void Secondary_FormClosing(object sender, FormClosingEventArgs e)
        {
            stopEvent.Set();
        }

        private void btnCloseStream_Click(object sender, EventArgs e)
        {
            Thread thread = new Thread(t =>
            {
                Boolean stillstream = true;
                while (stillstream)
                {
                    try
                    {
                        foreach (Reproductor reproductor in this.lista_reproductores)
                        {
                            this.managerGrilla.removeConexionCamaraCeldaPantalla(this.displaypantalla, reproductor.idcamara, reproductor.idcelda);
                            foreach (Celda celda in this.lista_celdas)
                            {
                                this.Invoke((MethodInvoker)delegate
                                {
                                    celda.panel.Controls.Remove(reproductor.pictureBox);
                                    celda.hasreproductor = false;
                                });
                            }
                            reproductor.Stop();
                            this.lista_reproductores.Remove(reproductor);
                        }
                        stillstream = false;
                    }
                    catch (Exception)
                    {
                        Console.WriteLine("Reseting for remove streams");
                    }
                }
            });
            thread.Start();
        }

        private void btnRefreshStream_Click(object sender, EventArgs e)
        {
            Thread thread = new Thread(t =>
            {
                try
                {
                    foreach (Reproductor rep in this.lista_reproductores)
                    {
                        if (!rep.pausa)
                        {
                            rep.RefreshStream();
                        }
                        Thread.Sleep(1000);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error :" + ex.Message);
                }
            });
            thread.Start();
        }

        public void RecargaLogo()
        {
            string rutaImagen = new DBCentro().getLogo();
            PictureBox picLogo = new PictureBox();
            try
            {
                Image imagen = Image.FromFile(rutaImagen);
                picLogo.Image = imagen;
                picLogo.SizeMode = PictureBoxSizeMode.Zoom;
                picLogo.Dock = DockStyle.Fill;
                picLogo.BackColor = Color.Transparent;
            }
            catch (Exception)
            {
                Image imagen = Image.FromFile("images\\logos\\logo_omni.png");
                picLogo.Image = imagen;
            }
            pnlLogo.Controls.Add(picLogo);
        }
        //*** Start grabar nuevo preset ***//

        private void button3_Click(global::System.Object sender, global::System.EventArgs e)
        {
            DialogResult dialogResult = MessageBox.Show("Confirmar guardado nuevo preset", "New Preset", MessageBoxButtons.YesNo);
            if (dialogResult == DialogResult.Yes)
            {
                functionGuardarPresetPtz();
            }
            else if (dialogResult == DialogResult.No)
            {
                //do something else
            }
        }

        CHCNetSDK.NET_DVR_PTZPOS m_struPtzCfg;
        private void functionGuardarPresetPtz()
        {
            float WPanPos = 0;
            float WTiltPos = 0;
            float WZoomPos = 0;
            //busca camara seleccionada
            int idcamara = -1;
            foreach (Celda celda in this.lista_celdas)
            {
                if (celda.selected == 1)
                {
                    //si hay una celda seleccionada se busca si hay una camara reproduciendose en esa celda

                    foreach (ConexionCamaraCelda conexion in this.lista_conexion_camaracelda)
                    {
                        if (conexion.displaypantalla.Equals(this.displaypantalla) && conexion.idcelda == celda.id)
                        {
                            //si encuentra una conexion a una camara se busca para verificar sus pocisiones ptz
                            foreach (Reproductor reproductor in this.lista_reproductores)
                            {
                                if (reproductor.idcamara == conexion.idcamara)
                                {
                                    //veirifca si la camara es ptz 
                                    if (reproductor.tipo == 1)
                                    {
                                        try
                                        {
                                            UInt32 dwReturn = 0;
                                            Int32 nSize = Marshal.SizeOf(m_struPtzCfg);
                                            IntPtr ptrPtzCfg = Marshal.AllocHGlobal(nSize);
                                            Marshal.StructureToPtr(m_struPtzCfg, ptrPtzCfg, false);
                                            idcamara = reproductor.idcamara;
                                            //verifica si la camara esta conectada directa o a un nvr
                                            if (reproductor.idnvr != 0)
                                            {
                                                //obtiene las cordenadas ptz actuales
                                                if (!CHCNetSDK.NET_DVR_GetDVRConfig(reproductor.m_lUserID, CHCNetSDK.NET_DVR_GET_PTZPOS, reproductor.canal + 32, ptrPtzCfg, (UInt32)nSize, ref dwReturn))
                                                {
                                                    Console.WriteLine("Error consulta ptz");
                                                }
                                                else
                                                {
                                                    m_struPtzCfg = (CHCNetSDK.NET_DVR_PTZPOS)Marshal.PtrToStructure(ptrPtzCfg, typeof(CHCNetSDK.NET_DVR_PTZPOS));
                                                    //成功获取显示ptz参数 Parámetros ptz de visualización obtenidos con éxito
                                                    ushort wPanPos = Convert.ToUInt16(Convert.ToString(m_struPtzCfg.wPanPos, 16));
                                                    WPanPos = wPanPos * 0.1f;
                                                    ushort wTiltPos = Convert.ToUInt16(Convert.ToString(m_struPtzCfg.wTiltPos, 16));
                                                    WTiltPos = wTiltPos * 0.1f;
                                                    ushort wZoomPos = Convert.ToUInt16(Convert.ToString(m_struPtzCfg.wZoomPos, 16));
                                                    WZoomPos = wZoomPos * 0.1f;
                                                }
                                            }
                                            else
                                            {
                                                //camara con conexion directa
                                                if (!CHCNetSDK.NET_DVR_GetDVRConfig(reproductor.m_lUserID, CHCNetSDK.NET_DVR_GET_PTZPOS, -1, ptrPtzCfg, (UInt32)nSize, ref dwReturn))
                                                {
                                                    Console.WriteLine("Error consulta ptz");
                                                }
                                                else
                                                {
                                                    m_struPtzCfg = (CHCNetSDK.NET_DVR_PTZPOS)Marshal.PtrToStructure(ptrPtzCfg, typeof(CHCNetSDK.NET_DVR_PTZPOS));
                                                    //成功获取显示ptz参数 Obtener con éxito los parámetros ptz de visualización
                                                    ushort wPanPos = Convert.ToUInt16(Convert.ToString(m_struPtzCfg.wPanPos, 16));
                                                    WPanPos = wPanPos * 0.1f;
                                                    ushort wTiltPos = Convert.ToUInt16(Convert.ToString(m_struPtzCfg.wTiltPos, 16));
                                                    WTiltPos = wTiltPos * 0.1f;
                                                    ushort wZoomPos = Convert.ToUInt16(Convert.ToString(m_struPtzCfg.wZoomPos, 16));
                                                    WZoomPos = wZoomPos * 0.1f;
                                                }
                                            }
                                        }
                                        catch (Exception)
                                        {
                                            //do nothing
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
            if (idcamara != -1)
            {
                int PreSetNo = (int)this.guna2ComboBox1.SelectedValue;
                foreach (Reproductor reproductor in this.lista_reproductores)
                {
                    if (reproductor.idcamara == idcamara)
                    {
                        reproductor.setPreset(PreSetNo);
                        break;
                    }
                }
            }
        }
        //*** End grabar nuevo preset ***//

        //move preset from main
        internal bool moveToPreseFromMain(int idcamara, int preset)
        {
            Boolean moved = false;
            foreach (Reproductor reproductor in lista_reproductores)
            {
                if (reproductor.idcamara == idcamara)
                {
                    reproductor.ptzMovePreset(preset);
                    moved = true;
                }
            }
            return moved;
        }

        internal void setDataAlimentacionFromMain(List<Linea> lista_lineas, List<Jaula> lista_jaulas, List<Selector> lista_selectoras, List<ConexionCamaraLineaJaula> lista_conexiones)
        {
            this.lista_selectoras = lista_selectoras;
            this.lista_lineas = lista_lineas;
            this.lista_jaulas = lista_jaulas;
            this.lista_conexion_camara_linea_jaula = lista_conexiones;
        }

        public void PauseCamarasfromCategory(int idcategoria)
        {
            foreach (Reproductor reproductor in this.lista_reproductores)
            {
                foreach (Camara camara in this.lista_camaras)
                {
                    if (camara.id == reproductor.idcamara)
                    {
                        foreach (Subcategoria subcategoria in this.lista_subcategorias)
                        {
                            if (subcategoria.id == idcategoria)
                            {
                                if (camara.idsubcategoria == subcategoria.id)
                                {
                                    reproductor.pausa = true;
                                    reproductor.PauseLabel(1);
                                }
                            }
                        }
                    }
                }
            }
        }

        public void ReanudeCamarasfromCategory(int idcategoria)
        {
            foreach (Reproductor reproductor in this.lista_reproductores)
            {
                foreach (Camara camara in this.lista_camaras)
                {
                    if (camara.id == reproductor.idcamara)
                    {
                        foreach (Subcategoria subcategoria in this.lista_subcategorias)
                        {
                            if (subcategoria.id == idcategoria)
                            {
                                if (camara.idsubcategoria == subcategoria.id)
                                {
                                    reproductor.pausa = false;
                                    reproductor.PauseLabel(0);
                                }
                            }
                        }
                    }
                }
            }
        }

        public void recargarInterfazDispositivos()
        {
            //do nothing
        }

        public int getChannel(int idnvr)
        {
            return this.lista_nvr.Find(nvr => nvr.id == idnvr).canales;
        }
    }
}