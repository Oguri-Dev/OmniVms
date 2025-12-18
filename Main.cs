using Guna.UI2.WinForms;
using LibreHardwareMonitor.Hardware;
using Modbus.Data;
using Modbus.Device;
using PTZManagement.Clases;
using PTZManagement.Componentes;
using PTZManagement.Conexiones;
using PTZManagement.ControladoresDB;
using PTZManagement.CustomUserControls;
using PTZManagement.Interfaces;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Management;
using System.Net;
using System.Net.Mail;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;

namespace PTZManagement
{
    public partial class Main : Form, InterfaceCeldaCamara, InterfaceManagePantallas, InterfaceMqtt, InterfacePtz, InterfaceDispositivos, InterfaceTelemetria, InterfaceCentro, InterfaceCamarasCrud, InterfaceNVRCrud, Crud, InterfaceTextoConsola
    {
        InterfaceSesion ListenerSesion;
        public string displaypantalla = "";
        public int tipo = 0;
        public int idgrilla = 0;
        public int idpreviousgrilla = 0;
        public Boolean inicio_sistema = true;
        public Boolean sidebarvisible = true;
        bool grillaentranteauxiliar = false;
        public Panel maxgrillapanel = new Panel();//panel para maximizar la grilla completa
        Boolean maxgrillapanelvisible = false;
        public Panel maxcamarapanel = new Panel();//panel para maximizar una camara
        Boolean maxcamarapanelvisible = false;
        public Panel maxcamarainmaxgrillapanel = new Panel();//panel para maximizar camara en grilla ya maximizada
        Boolean maxcamarainmaxgrillapanelvisible = false;

        public Boolean maxcamara = false;
        public int idceldamaximizedcamara = 0;
        public int idcamaraselected = -1;
        public bool systemRunning = true;
        int counterRefreshStreams = 1;
        int numerothread = 0;
        Boolean removeOldStreams;
        int counterremovestreams = 0;
        private ManualResetEventSlim stopEvent = new ManualResetEventSlim(false);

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
        List<Dispositivo> lista_dispositivos = new List<Dispositivo>();
        List<CamaraCategoria> lista_camaracategoria = new List<CamaraCategoria>();
        List<TabPage> lista_nvrtab = new List<TabPage>();
        List<PanelCanalesNVR> lista_canalesnvr = new List<PanelCanalesNVR>();
        List<CanalesNVR> lista_canales_nvr = new List<CanalesNVR>();

        List<Linea> lista_lineas = new List<Linea>();
        List<Jaula> lista_jaulas = new List<Jaula>();
        List<Selector> lista_selectoras = new List<Selector>();
        List<ConexionCamaraLineaJaula> lista_conexion_camara_linea_jaula = new List<ConexionCamaraLineaJaula>();

        public bool m_bInitSDK = false;
        //db managers
        DBGrilla managerGrilla = new DBGrilla();
        DBCamara managerCamaras = new DBCamara();
        DBPantalla managerPantallas = new DBPantalla();
        DBCategorias managerCategorias = new DBCategorias();

        DBOsd managerOsd = new DBOsd();
        DBNVR managerNVR = new DBNVR();
        DBUsuario managerUsuario = new DBUsuario();
        DBTelemetrias managerTelemetria = new DBTelemetrias();
        DBDispositivos managerDispositivos = new DBDispositivos();
        DBCentro managerCentro = new DBCentro();
        DBAlimentacion managerAlimentacion = new DBAlimentacion();
        DBConfiguracion managerConfiguracion = new DBConfiguracion();
        Boolean loadingcamaras = true;
        Loading loadingform = new Loading();
        Centro centroData = new Centro();
        Configuracion configuracion = new Configuracion();

        PerformanceCounter netSentCounter;
        FloatingPtzControl ptzcontrol = new FloatingPtzControl();
        Computer computer = new Computer
        {
            IsControllerEnabled = true,
            IsCpuEnabled = true,
            IsGpuEnabled = true,
            IsMemoryEnabled = true,
            IsMotherboardEnabled = true,
            IsStorageEnabled = true,
            IsNetworkEnabled = true,
            IsPsuEnabled = true
        };

        ModbusSlave slave;

        //variables inicio de sesiom
        public int idUsuario = 0;
        public int tipoUsuario = 0;
        public string usuarioName;
        public string fecha_inicio;
        public string hora_inicio;
        public string mail;

        //variables diseño
        public string centro = "";
        int menuseleccionado = 0;
        string nombreprocesador = "";
        decimal temperaturaprocesador = 0;
        double relojprocesador = 0;
        double energy = 0;
        double maximoCPU = 0;
        decimal usoprocesador = 0;
        string nombregpu = "";
        double temperaturagpu = 0;
        double usogpu = 0;
        double relojgpuCore = 0;
        double relojgpuMemory = 0;
        double fanGpu = 0;
        double wattgpu = 0;
        double powerload = 0;
        double memoriausada = 0;
        double memoriadispo = 0;
        double porcememoria = 0;
        double PorcentajeHDD = 0;
        int hddSize = 0;
        int freeSize = 0;
        double usoHdd = 0;
        public string interfacename;
        public string IPInterface;
        public double maxima = 0;
        public double minima = 0;
        public double media = 0;
        int[] presets = new int[25];
        TcpListener tcpListener;
        ConfiguracionModbus configuracionModbus = new ConfiguracionModbus();
        DBConnection connectionPoolingSlave;
        DBAlimentacion managerAlimentacionExternal;
        Boolean previusgrillaauxiliar = false;
        public Main(string display, int tipo, InterfaceSesion ListenerSesion)
        {
            this.AutoScaleMode = AutoScaleMode.None;
            System.IO.Directory.CreateDirectory(@"C:\OmnivmsCaptures");
            System.IO.Directory.CreateDirectory(@"C:\OmnivmsVideos");
            //JB
            //msgHelper.Wait("Por favor, espere un momento...", display);
            computer.Open();
            this.ListenerSesion = ListenerSesion;
            this.displaypantalla = display;
            showloading();
            this.tipo = tipo;
            InitializeComponent();
            if (Login.tipousuario != 1)
            {
                this.btnManageUsuarios.Enabled = false;
                this.guna2TabControl2.Visible = false;
            }
            getInitialData();
            configureGrilla();
            loadFrames();
            loadCamaras();
            loadNvrs();
            loadComboGrillas();
            loadTreeView();
            loadListViewCamaras();
            loadListViewNVR();
            loadListViewUsuarios();
            //editarPermisosUsuario();
            RecargaLogo();
            this.header.MouseUp += mousedownHeader;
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
            maxgrillapanel.BackColor = Color.FromArgb(35, 35, 35);
            //panel camara fullscreen
            maxcamarapanel.Visible = false;
            maxcamarapanel.Dock = DockStyle.Fill;
            maxcamarapanel.BackColor = Color.FromArgb(35, 35, 35);
            this.tableLayoutPanel1.Controls.Add(this.maxcamarapanel, 1, 0);
            maxcamarainmaxgrillapanel.BackColor = Color.FromArgb(35, 35, 35);
            maxcamarainmaxgrillapanel.Dock = DockStyle.Fill;
            maxcamarainmaxgrillapanel.Visible = false;
            maxcamarainmaxgrillapanelvisible = false;
            maxgrillapanel.Controls.Add(maxcamarainmaxgrillapanel);
            this.btnFullScreen.KeyPress += keyPressed;
            this.panel3.AutoScroll = true;
            m_bInitSDK = CHCNetSDK.NET_DVR_Init();
            CHCNetSDK.NET_DVR_SetLogToFile(3, "C:\\LOG\\", true);
            ptzcontrol.listener = this;
            GestionPantallas();
            ThreadConexionCamaras();
            loadTelemetrias();
            ThreadForceCloseDuplicatedCameras();
            ThreadRefreshCamaras();
            ShowNetworkInterfaces();
            ThreadEstadoAlimentacion();
            ThreadPing();
            inicio_sistema = false;
            //carga presets de ptz
            for (int i = 0; i < 25; i++)
            {
                presets[i] = i + 1;
            }
            this.guna2ComboBox1.DataSource = presets;

            //escalamiento

            float factor = 0.8f; // Reducir todo al 80% del tamaño original, sin afectar texto
            ReducirControlesSinTexto(this, factor);


        }
        private void ReducirControlesSinTexto(Control parent, float factor)
        {
            foreach (Control ctrl in parent.Controls)
            {
                // Redimensionar posición y tamaño
                ctrl.Left = (int)(ctrl.Left * factor);
                ctrl.Top = (int)(ctrl.Top * factor);
                ctrl.Width = (int)(ctrl.Width * factor);
                ctrl.Height = (int)(ctrl.Height * factor);

                // NO se modifica el tamaño del texto

                // Recursivo para hijos
                if (ctrl.HasChildren)
                    ReducirControlesSinTexto(ctrl, factor);
            }
        }
        private void ThreadPing()
        {
            Thread thread = new Thread(e =>
            {
                while (systemRunning)
                {
                    try
                    {
                        foreach (Nvr nvr in this.lista_nvr)
                        {
                            Ping ping = new Ping();
                            PingReply pingreply = ping.Send(nvr.ip, 250);
                            if (pingreply.Status == IPStatus.Success)
                            {
                                long ms = pingreply.RoundtripTime;
                                nvr.addLatencia((int)ms);
                                if (nvr.counterlatencia == 60)
                                {
                                    int latenciaaverage = nvr.getLatenciaAverage();
                                    this.managerNVR.guardarLatencia(nvr.ip, nvr.nombre, latenciaaverage);
                                }
                            }
                            else
                            {
                                string status = pingreply.Status.ToString();
                                this.managerNVR.guardarDesconexion(nvr.ip, nvr.nombre, status);
                            }
                        }
                    }
                    catch (Exception)
                    {
                        //do nothing
                    }
                    Thread.Sleep(2000);
                }
            });
            thread.Start();
        }

        int timeconected = 0;
        private void ThreadEstadoAlimentacion()
        {
            Thread thread = new Thread(() =>
            {
                while (this.systemRunning)
                {
                    if (this.configuracion.modo == 1)
                    {
                        //modo servidor + escribe en bdd + escribe en broker si esta disponible
                        disableDbPooling();
                        this.createModbusSlave();
                        timeconected++;
                        try
                        {
                            foreach (Linea linea in lista_lineas)
                            {
                                linea.aumentarContador();
                                foreach (Selector selector in this.lista_selectoras)
                                {
                                    if (selector.idlinea == linea.id)
                                    {
                                        selector.contadorSelectoraEnPosicion++;
                                        //Console.WriteLine("Linea " + linea.nombre + " " + linea.contadorcamara);
                                        if (linea.contadorcamara >= linea.tiempoenposicionobjetivo)
                                        {
                                            linea.tiempocompletado = true;
                                        }
                                    }
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine("Error en el transcurso del bucle slave modbus " + ex.Message);
                        }
                        this.checkCamarasAlimentacion();
                    }
                    else if (this.configuracion.modo == 2)
                    {
                        disableModbusSlave();
                        createDBPooling();
                        try
                        {
                            foreach (Linea linea in lista_lineas)
                            {
                                linea.aumentarContador();
                                foreach (Selector selector in this.lista_selectoras)
                                {
                                    if (selector.idlinea == linea.id)
                                    {
                                        selector.contadorSelectoraEnPosicion++;
                                        //Console.WriteLine("Linea " + linea.nombre + " " + linea.contadorcamara);
                                        if (linea.contadorcamara >= linea.tiempoenposicionobjetivo)
                                        {
                                            linea.tiempocompletado = true;
                                        }
                                    }
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine("Error en el transcurso del bucle slave modbus " + ex.Message);
                        }
                        this.checkCamarasAlimentacion();

                    }
                    else if (this.configuracion.modo == 0)
                    {
                        foreach (Linea linea in this.lista_lineas)
                        {
                            linea.posicionselectora = -1;
                            linea.dosermovimiento = 0;
                            linea.selectoramovimiento = 0;
                        }
                        disableModbusSlave();
                        disableDbPooling();
                        this.checkCamarasAlimentacion();
                        try
                        {
                            this.Invoke((MethodInvoker)delegate
                            {
                                if (!this.label25.Text.Equals("Modo Alimentacion: Desactivado"))
                                {
                                    this.label25.Text = "Modo Alimentacion: Desactivado";
                                }
                            });
                        }
                        catch (Exception)
                        {
                            Console.WriteLine("Loading resources");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Los datos de alimentacion deben ser configurados");
                    }
                    foreach (Secondary secondary in this.lista_pantallas_secundarias)
                    {
                        secondary.setDataAlimentacionFromMain(this.lista_lineas, this.lista_jaulas, this.lista_selectoras, this.lista_conexion_camara_linea_jaula);
                    }
                    Thread.Sleep(1000);
                }
                disableModbusSlave();
                disableDbPooling();
            });
            thread.Start();
        }

        private void disableModbusSlave()
        {
            try
            {
                if (this.slave != null)
                {
                    this.slave.Dispose();
                    this.tcpListener.Stop();
                    this.slave = null;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error in stopping modbus slave " + ex);
            }
        }

        private void createModbusSlave()
        {
            try
            {
                if (this.slave == null)
                {
                    int port = 502;
                    IPHostEntry ipEntry = Dns.GetHostEntry(Dns.GetHostName());
                    IPAddress[] addr = ipEntry.AddressList;
                    IPAddress localip = null;
                    foreach (IPAddress ipaddress in addr)
                    {
                        string _ip = ipaddress.ToString();
                        if (_ip.Equals(configuracionModbus.ipslave))
                        {
                            localip = ipaddress;
                        }
                    }
                    if (localip != null)
                    {
                        tcpListener = new TcpListener(localip, port);
                        tcpListener.Start();
                        slave = ModbusTcpSlave.CreateTcp((byte)configuracionModbus.numeroslave, tcpListener);
                        slave.ModbusSlaveRequestReceived += new EventHandler<ModbusSlaveRequestEventArgs>(Modbus_Request_Event); //cada vez que el master(sistema akva) envia datos al slave(este sistema) se ejecuta este metodo
                        slave.DataStore = DataStoreFactory.CreateDefaultDataStore();
                        //slave.DataStore.DataStoreWrittenTo += new EventHandler<DataStoreEventArgs>(Modbus_DataStoreWriteTo);
                        slave.Listen();
                        try
                        {
                            this.Invoke((MethodInvoker)delegate
                            {
                                if (!this.label25.Text.Equals("Modo Alimentacion: Modbus Activado"))
                                {
                                    this.label25.Text = "Modo Alimentacion: Modbus Activado";
                                }
                            });
                        }
                        catch (Exception)
                        {
                            Console.WriteLine("Loading resources");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("error creando slave modbus:" + ex.Message);
            }
        }

        private void disableDbPooling()
        {
            connectionPoolingSlave = null;
        }

        private void createDBPooling()
        {
            if (connectionPoolingSlave == null || connectionPoolingSlave.error)
            {
                try
                {
                    connectionPoolingSlave = null;
                    String Server = this.configuracion.ipserver;
                    String DatabaseName = "camerasapp";
                    String UserName = this.configuracion.userserver;
                    String Password = this.configuracion.passwordserver;
                    connectionPoolingSlave = new DBConnection(Server, DatabaseName, UserName, Password);
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error creando conexion bdd modbus "+ex);
                }
            }
            else
            {
                if (managerAlimentacionExternal == null)
                {
                    managerAlimentacionExternal = new DBAlimentacion(connectionPoolingSlave);
                }
                if (managerAlimentacionExternal.db.error)
                {
                    managerAlimentacionExternal = null;
                    connectionPoolingSlave = null;
                    foreach (Linea linea in this.lista_lineas)
                    {
                        linea.estado = 0;
                    }
                    foreach (Selector selector in this.lista_selectoras)
                    {
                        selector.posicionactual = -1;
                        foreach (Linea linea in this.lista_lineas)
                        {
                            if (selector.idlinea == linea.id)
                            {
                                linea.posicionselectora = selector.posicionactual;
                            }
                        }
                    }
                    this.Invoke((MethodInvoker)delegate
                    {
                        if (!this.label25.Text.Equals("Modo Alimentacion: Error Conexión"))
                        {
                            this.label25.Text = "Modo Alimentacion: Error Conexión";
                        }
                    });
                }
                else
                {
                    this.Invoke((MethodInvoker)delegate
                    {
                        if (!this.label25.Text.Equals("Modo Alimentacion: Activado"))
                        {
                            this.label25.Text = "Modo Alimentacion: Activado";
                        }

                    });
                    List<Selector> lista_selectoras_ex = managerAlimentacionExternal.getDataAlimentacionSelectoras();
                    foreach (Selector selector in lista_selectoras_ex)
                    {
                        foreach (Linea linea in lista_lineas)
                        {
                            if (selector.idlinea == linea.id)
                            {
                                int idlinea = linea.id;
                                int posicion = selector.posicionactual;
                                int selectoramovimiento = selector.selectoramovimiento;
                                //int dosermovimiento = dataFromMaster.HoldingRegisters[linea.direccionestadodoser + 1];
                                if (posicion > 0)
                                {
                                    if (linea.posicionselectora == posicion)
                                    {
                                        if (linea.habilitada == 1)
                                        {
                                            //si la linea lleva 5 segundos en la misma posicion
                                            if (linea.contadorcamara > 5)
                                            {
                                                //busca jaula correspondiente a la salida de selectora
                                                foreach (Jaula jaula in this.lista_jaulas)
                                                {
                                                    if (jaula.idlinea == linea.id)
                                                    {
                                                        if (jaula.habilitada == 1)
                                                        {
                                                            if (jaula.salidaselectora == linea.posicionselectora)
                                                            {
                                                                //cuando encuentra la jaula busca la camara a la que corresponde
                                                                foreach (ConexionCamaraLineaJaula conexion in this.lista_conexion_camara_linea_jaula)
                                                                {
                                                                    if (conexion.idjaula == jaula.id)
                                                                    {
                                                                        int idcamara = conexion.idcamara;
                                                                        int preset = conexion.preset;
                                                                        //cuando encuentra la conexion obtiene la camara
                                                                        foreach (Camara camara in this.lista_camaras)
                                                                        {
                                                                            if (camara.id == idcamara)
                                                                            {
                                                                                if (camara.auto == 1)
                                                                                {
                                                                                    //encuentra la camara y realiza la llamada del preset
                                                                                    int tiempoenposicion = conexion.tiempoenposicion;
                                                                                    linea.tiempoenposicionobjetivo = tiempoenposicion;
                                                                                    if (camara.lineaactual != linea.id)
                                                                                    {
                                                                                        if (camara.lineaactual <= 0)
                                                                                        {
                                                                                            //si es 0 realiza la llamada enseguida 
                                                                                            camara.lineaactual = linea.id;
                                                                                            linea.contadorcamara = -1;
                                                                                            Console.WriteLine("linea " + linea.id + " llama camara " + camara.id);
                                                                                            Boolean camarafound = false;
                                                                                            //preset vinculado a la jaula
                                                                                            foreach (Reproductor reproductor in lista_reproductores)
                                                                                            {
                                                                                                if (reproductor.tipo == 1)
                                                                                                {
                                                                                                    reproductor.ptzMovePreset(preset);
                                                                                                    linea.camaramoved = true;
                                                                                                    camarafound = true;
                                                                                                }
                                                                                            }
                                                                                            //si no encontro el reproductor en la pantalla principal lo busca en las secundarias
                                                                                            if (!camarafound)
                                                                                            {
                                                                                                foreach (Secondary secondary in this.lista_pantallas_secundarias)
                                                                                                {
                                                                                                    camarafound = secondary.moveToPreseFromMain(idcamara, preset);
                                                                                                    if (camarafound)
                                                                                                    {
                                                                                                        linea.camaramoved = true;
                                                                                                        break;
                                                                                                    }
                                                                                                }
                                                                                            }
                                                                                            if (!camarafound)
                                                                                            {
                                                                                                //no se encontro la camara en reproduccion por lo que se mueve de forma automatica en segundo plano
                                                                                                int nvrcamara = camara.idnvr;
                                                                                                Reproductor reproductor = new Reproductor();
                                                                                                if (nvrcamara == 0)
                                                                                                {
                                                                                                    //conexion de camara directa
                                                                                                    Reproductor _rep = new Reproductor();
                                                                                                    _rep.DVRUserName = camara.usuario;
                                                                                                    _rep.DVRPassword = camara.password;
                                                                                                    _rep.DVRIPAddress = camara.ip;
                                                                                                    _rep.canal = camara.canal + 32;
                                                                                                    _rep.listenertextoconsola = this;
                                                                                                    _rep.Login();
                                                                                                    _rep.Play();
                                                                                                    _rep.ptzMovePreset(preset);
                                                                                                    linea.camaramoved = true;
                                                                                                    _rep.Stop();
                                                                                                    _rep.Logout();
                                                                                                }
                                                                                                else
                                                                                                {
                                                                                                    //verifica si el nvr de la camara esta conectado
                                                                                                    foreach (LoginNvr loginnvr in this.lista_loginnvr)
                                                                                                    {
                                                                                                        if (camara.idnvr == loginnvr.idnvr)
                                                                                                        {
                                                                                                            if (loginnvr.m_lUserID != -1)
                                                                                                            {
                                                                                                                Reproductor _rep = new Reproductor();
                                                                                                                _rep.idnvr = loginnvr.idnvr;
                                                                                                                _rep.m_lUserID = loginnvr.m_lUserID;
                                                                                                                _rep.canal = camara.canal + 32;
                                                                                                                _rep.listenertextoconsola = this;
                                                                                                                _rep.Play();
                                                                                                                _rep.ptzMovePreset(preset);
                                                                                                                linea.camaramoved = true;
                                                                                                                _rep.Stop();
                                                                                                            }
                                                                                                        }
                                                                                                    }
                                                                                                }
                                                                                            }
                                                                                        }
                                                                                        else
                                                                                        {
                                                                                            //si la camara ya esta ocupada se verifica el contador de la linea que la esta usando
                                                                                            int idlineaincamara = camara.lineaactual;
                                                                                            //se verifica si su contador ya se cumplio
                                                                                            Linea _linea = this.lista_lineas[idlineaincamara - 1];
                                                                                            int tiempoobjetivo = _linea.tiempoenposicionobjetivo;
                                                                                            if (_linea.contadorcamara >= tiempoobjetivo)
                                                                                            {
                                                                                                //verifica que la camara ya cumplio su tiempo y la termina
                                                                                                camara.lineaactual = linea.id;
                                                                                                linea.contadorcamara = -1;
                                                                                                Console.WriteLine("linea " + linea.id + " llama camara " + camara.id);
                                                                                                //preset vinculado a la jaula
                                                                                                foreach (Reproductor reproductor in lista_reproductores)
                                                                                                {
                                                                                                    if (reproductor.tipo == 1)
                                                                                                    {
                                                                                                        reproductor.ptzMovePreset(preset);
                                                                                                        linea.camaramoved = true;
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
                                checkPtzPosition(idlinea, posicion);
                                if (linea.posicionselectora != posicion || linea.selectoramovimiento != selectoramovimiento)
                                {
                                    linea.posicionselectora = posicion;
                                    managerAlimentacion.updateEstadoSelectora(linea.id, posicion, selectoramovimiento);
                                }
                                //string _estadoselectora = "Moviendo";
                                //string _estadoalimentacion = "Alimentando";
                                //if (linea.selectoramovimiento == 0)
                                //{
                                //    _estadoselectora = "Detenida";
                                //}
                                //if (linea.dosermovimiento == 0)
                                //{
                                //    _estadoalimentacion = "Detenido";
                                //}
                            }
                        }
                    }
                }
            }
        }

        private void Modbus_Request_Event(object sender, ModbusSlaveRequestEventArgs e)
        {
            try
            {
                ModbusSlave _slave = sender as ModbusSlave;
                DataStore dataFromMaster = _slave.DataStore;
                int[] posiciones = new int[20];
                for (int i = 0; i < 20; i++)
                {
                    int _posicion = dataFromMaster.HoldingRegisters[40020 + i];
                    posiciones[i] = _posicion;
                    Console.WriteLine("campo: " + (40020 + i) + ", valor:" + _posicion);
                }
                foreach (Linea linea in lista_lineas)
                {
                    int idlinea = linea.id;
                    int posicion = dataFromMaster.HoldingRegisters[linea.direccionpocisionselectora + 1];
                    int selectoramovimiento = dataFromMaster.HoldingRegisters[linea.direccionestadoselectora + 1];
                    int dosermovimiento = dataFromMaster.HoldingRegisters[linea.direccionestadodoser + 1];
                    if (posicion > 0)
                    {
                        if (linea.posicionselectora == posicion)
                        {
                            if (linea.habilitada == 1)
                            {
                                //si la linea lleva 5 segundos en la misma posicion
                                if (linea.contadorcamara > 5)
                                {
                                    //busca jaula correspondiente a la salida de selectora
                                    foreach (Jaula jaula in this.lista_jaulas)
                                    {
                                        if (jaula.idlinea == linea.id)
                                        {
                                            if (jaula.habilitada == 1)
                                            {
                                                if (jaula.salidaselectora == linea.posicionselectora)
                                                {
                                                    //cuando encuentra la jaula busca la camara a la que corresponde
                                                    foreach (ConexionCamaraLineaJaula conexion in this.lista_conexion_camara_linea_jaula)
                                                    {
                                                        if (conexion.idjaula == jaula.id)
                                                        {
                                                            int idcamara = conexion.idcamara;
                                                            int preset = conexion.preset;
                                                            //cuando encuentra la conexion obtiene la camara
                                                            foreach (Camara camara in this.lista_camaras)
                                                            {
                                                                if (camara.id == idcamara)
                                                                {
                                                                    if (camara.auto == 1)
                                                                    {
                                                                        //encuentra la camara y realiza la llamada del preset
                                                                        int tiempoenposicion = conexion.tiempoenposicion;
                                                                        linea.tiempoenposicionobjetivo = tiempoenposicion;
                                                                        if (camara.lineaactual != linea.id)
                                                                        {
                                                                            if (camara.lineaactual <= 0)
                                                                            {
                                                                                //si es 0 realiza la llamada enseguida 
                                                                                camara.lineaactual = linea.id;
                                                                                linea.contadorcamara = -1;
                                                                                Console.WriteLine("linea " + linea.id + " llama camara " + camara.id);
                                                                                Boolean camarafound = false;
                                                                                //preset vinculado a la jaula
                                                                                foreach (Reproductor reproductor in lista_reproductores)
                                                                                {
                                                                                    if (reproductor.tipo == 1)
                                                                                    {
                                                                                        reproductor.ptzMovePreset(preset);
                                                                                        linea.camaramoved = true;
                                                                                        camarafound = true;
                                                                                    }
                                                                                }
                                                                                //si no encontro el reproductor en la pantalla principal lo busca en las secundarias
                                                                                if (!camarafound)
                                                                                {
                                                                                    foreach (Secondary secondary in this.lista_pantallas_secundarias)
                                                                                    {
                                                                                        camarafound = secondary.moveToPreseFromMain(idcamara, preset);
                                                                                        if (camarafound)
                                                                                        {
                                                                                            linea.camaramoved = true;
                                                                                            break;
                                                                                        }
                                                                                    }
                                                                                }
                                                                                if (!camarafound)
                                                                                {
                                                                                    //no se encontro la camara en reproduccion por lo que se mueve de forma automatica en segundo plano
                                                                                    int nvrcamara = camara.idnvr;
                                                                                    Reproductor reproductor = new Reproductor();
                                                                                    if (nvrcamara == 0)
                                                                                    {
                                                                                        //conexion de camara directa
                                                                                        Reproductor _rep = new Reproductor();
                                                                                        _rep.DVRUserName = camara.usuario;
                                                                                        _rep.DVRPassword = camara.password;
                                                                                        _rep.DVRIPAddress = camara.ip;
                                                                                        _rep.canal = camara.canal + 32;
                                                                                        _rep.listenertextoconsola = this;
                                                                                        _rep.Login();
                                                                                        _rep.Play();
                                                                                        _rep.ptzMovePreset(preset);
                                                                                        linea.camaramoved = true;
                                                                                        _rep.Stop();
                                                                                        _rep.Logout();
                                                                                    }
                                                                                    else
                                                                                    {
                                                                                        //verifica si el nvr de la camara esta conectado
                                                                                        foreach (LoginNvr loginnvr in this.lista_loginnvr)
                                                                                        {
                                                                                            if (camara.idnvr == loginnvr.idnvr)
                                                                                            {
                                                                                                if (loginnvr.m_lUserID != -1)
                                                                                                {
                                                                                                    Reproductor _rep = new Reproductor();
                                                                                                    _rep.idnvr = loginnvr.idnvr;
                                                                                                    _rep.m_lUserID = loginnvr.m_lUserID;
                                                                                                    _rep.canal = camara.canal + 32;
                                                                                                    _rep.listenertextoconsola = this;
                                                                                                    _rep.Play();
                                                                                                    _rep.ptzMovePreset(preset);
                                                                                                    linea.camaramoved = true;
                                                                                                    _rep.Stop();
                                                                                                }
                                                                                            }
                                                                                        }
                                                                                    }
                                                                                }
                                                                            }
                                                                            else
                                                                            {
                                                                                //si la camara ya esta ocupada se verifica el contador de la linea que la esta usando
                                                                                int idlineaincamara = camara.lineaactual;
                                                                                //se verifica si su contador ya se cumplio
                                                                                Linea _linea = this.lista_lineas[idlineaincamara - 1];
                                                                                int tiempoobjetivo = _linea.tiempoenposicionobjetivo;
                                                                                if (_linea.contadorcamara >= tiempoobjetivo)
                                                                                {
                                                                                    //verifica que la camara ya cumplio su tiempo y la termina
                                                                                    camara.lineaactual = linea.id;
                                                                                    linea.contadorcamara = -1;
                                                                                    Console.WriteLine("linea " + linea.id + " llama camara " + camara.id);
                                                                                    //preset vinculado a la jaula
                                                                                    foreach (Reproductor reproductor in lista_reproductores)
                                                                                    {
                                                                                        if (reproductor.tipo == 1)
                                                                                        {
                                                                                            reproductor.ptzMovePreset(preset);
                                                                                            linea.camaramoved = true;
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
                    checkPtzPosition(idlinea, posicion);
                    if (linea.posicionselectora != posicion || linea.selectoramovimiento != selectoramovimiento)
                    {
                        linea.posicionselectora = posicion;
                        managerAlimentacion.updateEstadoSelectora(linea.id, posicion, selectoramovimiento);
                    }
                    if (linea.dosermovimiento != dosermovimiento)
                    {
                        linea.dosermovimiento = dosermovimiento;
                        managerAlimentacion.updateDoserMovimiento(linea.id, dosermovimiento);
                    }
                    //Console.WriteLine("Linea: " + linea.id);
                    //string _estadoselectora = "Moviendo";
                    //string _estadoalimentacion = "Alimentando";
                    //if (linea.selectoramovimiento == 0)
                    //{
                    //    _estadoselectora = "Detenida";
                    //}
                    //if (linea.dosermovimiento == 0)
                    //{
                    //    _estadoalimentacion = "Detenido";
                    //}
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error listener modbus " + ex);
            }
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

        private void checkPtzPosition(int _idlinea, int _posicion)
        {
            foreach (Linea linea in lista_lineas)
            {
                if (linea.id == _idlinea)
                {
                    int posicionactual = linea.posicionselectora;
                    int posicionnueva = _posicion;
                    if (posicionactual != 0 && posicionnueva != 0)
                    {
                        if (posicionactual != posicionnueva)
                        {
                            linea.resetContador();
                            linea.camaramoved = false;
                            Console.WriteLine("resetcontador linea");
                        }
                        else
                        {
                            if (linea.contadorcamara > 5)
                            {
                                if (!linea.camaramoved)
                                {
                                    //encuentra jaula actual
                                    foreach (Jaula jaula in lista_jaulas)
                                    {
                                        if (jaula.idlinea == linea.id && jaula.salidaselectora == posicionnueva)
                                        {
                                            int idjaula = jaula.id;
                                            //encuentra camara a la que apunta la jaula
                                            foreach (ConexionCamaraLineaJaula conexioncamarajaula in this.lista_conexion_camara_linea_jaula)
                                            {
                                                if (conexioncamarajaula.idjaula == idjaula)
                                                {
                                                    if (jaula.habilitada == 1)
                                                    {
                                                        //obtiene camara
                                                        int idcamara = conexioncamarajaula.idcamara;
                                                        foreach (Camara camara in lista_camaras)
                                                        {
                                                            if (camara.id == idcamara)
                                                            {
                                                                //si la camara esta en movimiento automatico
                                                                int camaraauto = camara.auto;
                                                                if (camaraauto == 1)
                                                                {
                                                                    if (linea.contadorcamara >= 5)
                                                                    {
                                                                        //preset vinculado a la jaula
                                                                        int preset = conexioncamarajaula.preset;
                                                                        Boolean reproductorfound = false;
                                                                        foreach (Reproductor reproductor in lista_reproductores)
                                                                        {
                                                                            if (reproductor.tipo == 1)
                                                                            {
                                                                                reproductor.ptzMovePreset(preset);
                                                                                linea.camaramoved = true;
                                                                                reproductorfound = true;
                                                                            }
                                                                        }
                                                                        if (!reproductorfound)
                                                                        {
                                                                            //busca en las camaras secundarias
                                                                            foreach (Secondary secondary in this.lista_pantallas_secundarias)
                                                                            {
                                                                                reproductorfound = secondary.moveToPreseFromMain(camara.id, preset);
                                                                                if (!reproductorfound)
                                                                                {
                                                                                    linea.camaramoved = true;
                                                                                    break;
                                                                                }
                                                                            }
                                                                        }
                                                                        if (!reproductorfound)
                                                                        {
                                                                            //no se encontro la camara en reproduccion por lo que se mueve de forma automatica en segundo plano
                                                                            int nvrcamara = camara.idnvr;
                                                                            Reproductor reproductor = new Reproductor();
                                                                            if (nvrcamara == 0)
                                                                            {
                                                                                //conexion de camara directa
                                                                                Reproductor _rep = new Reproductor();
                                                                                _rep.DVRUserName = camara.usuario;
                                                                                _rep.DVRPassword = camara.password;
                                                                                _rep.DVRIPAddress = camara.ip;
                                                                                _rep.canal = camara.canal + 32;
                                                                                _rep.listenertextoconsola = this;
                                                                                _rep.Login();
                                                                                _rep.Play();
                                                                                _rep.ptzMovePreset(preset);
                                                                                linea.camaramoved = true;
                                                                                _rep.Stop();
                                                                                _rep.Logout();
                                                                            }
                                                                            else
                                                                            {
                                                                                //Boolean nvrfound = false;
                                                                                //verifica si el nvr de la camara esta conectado
                                                                                foreach (LoginNvr loginnvr in this.lista_loginnvr)
                                                                                {
                                                                                    if (camara.idnvr == loginnvr.idnvr)
                                                                                    {
                                                                                        if (loginnvr.m_lUserID != -1)
                                                                                        {
                                                                                            Reproductor _rep = new Reproductor();
                                                                                            _rep.idnvr = loginnvr.idnvr;
                                                                                            _rep.m_lUserID = loginnvr.m_lUserID;
                                                                                            _rep.lpPreviewInfo.lChannel = camara.canal + 32;
                                                                                            _rep.listenertextoconsola = this;
                                                                                            _rep.Play();
                                                                                            _rep.ptzMovePreset(preset);
                                                                                            linea.camaramoved = true;
                                                                                            _rep.Stop();
                                                                                            //nvrfound = true;
                                                                                        }
                                                                                        else
                                                                                        {
                                                                                            //el nvr se encuentra desconectado
                                                                                            loginnvr.Login();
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
                        loadingform.StartPosition = FormStartPosition.Manual;
                        loadingform.Location = new Point(screen.Bounds.X, screen.Bounds.Y);
                        loadingform.WindowState = FormWindowState.Maximized;
                        loadingform.TopMost = true;
                        loadingform.Show();
                    }
                }
                Thread thread = new Thread(() =>
                {
                    int c = 0;
                    while (c < 2)
                    {
                        if (!loadingcamaras)
                        {
                            Thread.Sleep(1000);
                            c++;
                        }
                    }
                    this.Invoke((MethodInvoker)delegate
                    {
                        loadingform.Dispose();
                    });
                });
                thread.Start();
            }
            catch (Exception ex)
            {
                setDataConsola("Error showing loading screen: " + ex.Message);
            }
        }

        private void Main_Load(object sender, EventArgs e)
        {
            //this.slave = new ModbusSlaveServer();
            try
            {
                inicializarbtn();
                // cambiarimagesmarcas();
                checkHome();
                //btnFullScreen.Visible = false;
                ThreadGestionTelemetria();
                ThreadInfoDashboard();
                ThreadDatosServer();
                ThreadGestionOSD();
                //loadInterfazNVR();
                lblNombreLogin.Text = usuarioName;
                lblEmailLogin.Text = mail;
                gtxtLogin.Text ="Hora inicio: "+ hora_inicio + Environment.NewLine + fecha_inicio;
                string imagePath = Path.Combine(Application.StartupPath, "images\\icons\\logo.ico");
                this.Icon = new Icon(imagePath);
                this.tabMenuConfiguracion.SelectTab(2);
                this.btnControlDispositivos.Checked = true;
                centroData = managerCentro.getCentro();
                lblNombreCentro.Text = centroData.nombre;
                loadingcamaras = false;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error Main Load:" + ex.Message);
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
                        foreach (Reproductor reproductor in this.lista_reproductores)
                        {
                            if (reproductor.idnvr != 0)
                            {
                                int count = 0;
                                foreach (LoginNvr loginnvr in this.lista_loginnvr)
                                {
                                    if (loginnvr.idnvr == reproductor.idnvr)
                                    {
                                        count++;
                                        //si lo encuentra verifica si el nvr esta conectado
                                        if (loginnvr.m_lUserID == -1)
                                        {
                                            //si no esta conectado lo intenta conectar
                                            loginnvr.Login();
                                        }
                                        else
                                        {
                                            //si el nvr esta conectado pasa el identificador de logeo a la camara
                                            if (reproductor.m_lUserID != loginnvr.m_lUserID)
                                            {
                                                reproductor.Stop();
                                                reproductor.m_lUserID = loginnvr.m_lUserID;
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
                                if (reproductor.m_lUserID == -1)
                                {
                                    reproductor.Login();
                                }
                            }
                            //tryna play stream
                            if (reproductor.reconnectionAttempt || reproductor.m_lRealHandle == -1)
                            {
                                if (!reproductor.pausa)
                                {
                                    //reproductor.pUser = new nint();
                                    reproductor.Play();
                                    reproductor.reconnectionAttempt = false;
                                    Console.WriteLine("Sin Conexion Camara : " + reproductor.nombre + " Celda: " + reproductor.idcelda + " Pantalla Primaria " + reproductor.displaypantalla + "contador: " + reproductor.counterConnection);
                                    setDataConsola("Conectando Camara: " + reproductor.nombre + " Celda: " + reproductor.idcelda + " Pantalla: " + reproductor.displaypantalla);
                                }
                                else
                                {
                                    Console.WriteLine("Camara " + reproductor.nombre + " en Pausa");
                                }
                            }
                            int counterConnection = reproductor.counterConnection;
                            if (counterConnection == 0)
                            {
                                reproductor.counterDisconnected++;
                            }
                            else
                            {
                                reproductor.counterDisconnected = 1;
                            }
                            int counterDisconnected = reproductor.counterDisconnected;
                            if (counterDisconnected % 10 == 0)
                            {
                                reproductor.cameraDisconected = true;
                                reproductor.reconnectionAttempt = true;
                                //Console.WriteLine("Sin Coenxion Camara : " + e.idcamara + " Celda: " + e.idcelda + " Pantalla Primaria " + e.displaypantalla + "contador: " + counterDisconnected);
                                setDataConsola("Sin Conexión Cámara:" + reproductor.idcamara + " Celda: " + reproductor.idcelda + " Pantalla Primaria " + displaypantalla + "contador: " + counterDisconnected);
                            }
                            if (counterDisconnected == 1)
                            {
                                if (reproductor.cameraDisconected)
                                {
                                    reproductor.pictureBox.Image = null;
                                    reproductor.cameraDisconected = false;
                                }
                            }
                            reproductor.counterConnection = 0;
                        }
                        if (hidecontrolscounter == 10)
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
                    catch (Exception ex)
                    {
                        Console.WriteLine("Error general thread conexion camara");
                        setDataConsola("Error general thread conexion camara " + ex.Message);
                    }
                    try
                    {
                        int dayseconds = (int)DateTime.Now.TimeOfDay.TotalSeconds;
                        if (dayseconds >= 86350)
                        {
                            this.Invoke((MethodInvoker)delegate
                            {
                                executeCloseSesion();
                            });
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Error close sesion counter");
                        setDataConsola("Error close sesion counter " + ex.Message);
                    }
                    if (this.removeOldStreams)
                    {
                        Console.WriteLine("removing streams out of grid in " + (15 - counterremovestreams) + " seconds");
                        setDataConsola("removing streams out of grid in " + (15 - counterremovestreams) + " seconds from " + this.displaypantalla);
                        counterremovestreams++;
                        if (counterremovestreams >= 15)
                        {
                            removeStreamsFueraGrilla();
                            this.removeOldStreams = false;
                            counterremovestreams = 0;
                        }
                    }
                    Thread.Sleep(1000);
                }
            });
            thread.Start();
        }

        private void ThreadInfoDashboard()
        {
            //carga dispositivo en pantalla
            updateTablaDispositivos();
            // loadInterfazNVR();
            Thread thread = new Thread(e =>
            {
                while (!stopEvent.Wait(0))
                {
                    //Console.WriteLine(Thread.CurrentThread.ManagedThreadId);
                    int secs = (int)DateTime.Now.TimeOfDay.TotalSeconds;
                    try
                    {
                        int x = 0;
                        int y = 0;
                        int t = 0;
                        foreach (Dispositivo dispositivo in lista_dispositivos)
                        {
                            string ip = dispositivo.ip;
                            int ping = PingHost(ip);
                            if (dispositivo.estado) { x++; } else { y++; }
                            this.Invoke((MethodInvoker)delegate
                            {
                                dispositivo.setPing(ping);
                            });
                        }
                        this.Invoke((MethodInvoker)delegate
                        {
                            this.lblDispoOnline.Text = "Online: " + x;
                            this.lbldispoOffline.Text = "Offline: " + y;
                            t = x + y;
                            this.lblTotalDispo.Text = "Total Dispositivos: " + t;
                        });
                    }
                    catch (Exception)
                    {
                        Console.WriteLine("error actualizacion ");
                    }
                    try
                    {
                        int camarasenreproM = 0;
                        int camarasenreproS = 0;
                        int mainpp = 0;
                        int subpp = 0;
                        int mainps = 0;
                        int subps = 0;
                        int single = 0;
                        int multi = 0;
                        // int off = 0;
                        //  int totalcamaras = 0;
                        foreach (Subcategoria subcat in this.lista_subcategorias)
                        {
                            foreach (Camara camara in this.lista_camaras)
                            {
                                if (camara.idsubcategoria == subcat.id)
                                {
                                    int[] countercamaras = new int[4];
                                    int camerastreaming = 0;
                                    foreach (Reproductor reproductor in this.lista_reproductores)
                                    {
                                        if (reproductor.idcamara == camara.id)
                                        {
                                            if (reproductor.m_lRealHandle != -1)
                                            {
                                                countercamaras[0]++;
                                                camerastreaming = 1;
                                                camarasenreproM++;
                                                if (reproductor.lpPreviewInfo.dwStreamType == 0)
                                                {
                                                    mainpp++;
                                                }
                                                else
                                                {
                                                    subpp++;
                                                }
                                            }
                                        }
                                    }
                                    foreach (Secondary secondary in this.lista_pantallas_secundarias)
                                    {
                                        int[] camerasonsec = secondary.getStreamsSecondary(camara.id);
                                        countercamaras[0] += camerasonsec[0];
                                        countercamaras[1] += camerasonsec[1];
                                        mainps += camerasonsec[2];
                                        subps += camerasonsec[3];
                                    }
                                    camarasenreproS = mainps + subps;
                                    countercamaras[1] += camerastreaming;
                                    foreach (CamaraCategoria camaraCategoria in this.lista_camaracategoria)
                                    {
                                        if (camaraCategoria.idcamara == camara.id)
                                        {
                                            this.Invoke((MethodInvoker)delegate
                                            {
                                                if (countercamaras[0] > 0)
                                                {
                                                    camaraCategoria.setTotalConexiones(countercamaras[0]);
                                                    if (countercamaras[0] == 1)
                                                    {
                                                        single++;
                                                    }
                                                    if (countercamaras[0] > 1)
                                                    {
                                                        multi++;
                                                    }
                                                    if (countercamaras[1] > 0)
                                                    {
                                                        camaraCategoria.setEstado(1);
                                                    }
                                                    else
                                                    {
                                                        camaraCategoria.setEstado(0);
                                                    }
                                                }
                                                else
                                                {
                                                    camaraCategoria.setEstado(0);
                                                    camaraCategoria.setTotalConexiones(0);
                                                }
                                            });
                                        }
                                    }
                                }
                            }
                        }
                        int tcc = camarasenreproM + camarasenreproS;
                        int ttm = mainpp + mainps;
                        int tts = subps + subpp;
                        int ttoff = lista_camaras.Count - (single + multi);
                        this.Invoke((MethodInvoker)delegate
                        {
                            lblNumDispo.Text = tcc.ToString();
                            lblMainTotal.Text = ttm.ToString();
                            lblSubTotal.Text = tts.ToString();
                            lblSingleTotal.Text = single.ToString();
                            lblDuplicadoTotal.Text = multi.ToString() + " (" + (tcc - single) + ")";
                            lblTotalsinrepro.Text = ttoff.ToString();
                        });
                    }
                    catch (Exception)
                    {
                        Console.WriteLine("Error actualizacion estado camaras in container subcategoria");
                    }
                    Thread.Sleep(1000);
                }
            });
            thread.Name = "thread dashboard";
            thread.Start();
        }

        private void ThreadDatosServer()
        {
            //int maxi, c = 0;
            netSentCounter = new PerformanceCounter("Network Interface", "Bytes Received/sec", interfacename);
            var serie1 = new System.Windows.Forms.DataVisualization.Charting.Series("Download");
            var serie2 = new System.Windows.Forms.DataVisualization.Charting.Series("Upload");
            serie1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.SplineArea;
            serie2.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
            List<double> yval1 = new List<double>();
            List<double> yval2 = new List<double>();
            List<String> xval0 = new List<string>();
            chart1.Series.Clear();
            chart1.Series.Add(serie1);
            chart1.Series.Add(serie2);
            chart1.Series["Download"].Points.DataBindXY(xval0, yval1);
            chart1.Series["Upload"].Points.DataBindXY(xval0, yval2);
            serie1.IsValueShownAsLabel = true;
            serie2.IsValueShownAsLabel = true;

            string unidadD = "";
            string unidadU = "";
            double download = 0;
            double upload = 0;
            double max = 0;
            double avg = 0;
            int index = 1;
            double totalDownload = 0;

            string imagePathRed1 = Path.Combine(Application.StartupPath, "images\\icons\\icons8-ethernet-on-100.png");
            string imagePathRed2 = Path.Combine(Application.StartupPath, "images\\icons\\icons8-ethernet-on-100 (2).png");
            string imagePathRed3 = Path.Combine(Application.StartupPath, "images\\icons\\icons8-ethernet-on-100 (3).png");

            string imagePathCpu1 = Path.Combine(Application.StartupPath, "images\\icons\\icons8-electronics-90.png");
            string imagePathCpu2 = Path.Combine(Application.StartupPath, "images\\icons\\icons8-electronics-90 (2).png");
            string imagePathCpu3 = Path.Combine(Application.StartupPath, "images\\icons\\icons8-electronics-90 (1).png");

            string imagePathGpu1 = Path.Combine(Application.StartupPath, "images\\icons\\icons8-video-card-96 (1).png");
            string imagePathGpu2 = Path.Combine(Application.StartupPath, "images\\icons\\icons8-video-card-96 (2).png");
            string imagePathGpu3 = Path.Combine(Application.StartupPath, "images\\icons\\icons8-video-card-96(3).png");

            string imagePathRam1 = Path.Combine(Application.StartupPath, "images\\icons\\icons8-ram-64.png");
            string imagePathRam2 = Path.Combine(Application.StartupPath, "images\\icons\\icons8-ram-64 (1).png");
            string imagePathRam3 = Path.Combine(Application.StartupPath, "images\\icons\\icons8-ram-64 (2).png");

            Thread thread = new Thread(e =>
            {
                int secon = 0;
                while (!stopEvent.Wait(0))
                {
                    try
                    {
                        HardwareMonitor();
                        if (secon % 10 == 0)
                        {
                            //this.Invoke((MethodInvoker)delegate
                            //{
                            //    loadInterfazNVR();
                            //});
                            secon = 0;
                        }
                        download = DownloadEthernet();
                        upload = UploadEthernet();

                        if (download > 0.99)
                        {
                            unidadD = "Mbps";
                        }
                        else
                        {
                            unidadD = "Kbps";
                        }

                        if (download > max)
                        {
                            max = download;
                        }
                        totalDownload += download;
                        avg = Math.Round(totalDownload / index, 1);

                        if (upload > 0.99)
                        {
                            unidadU = "Mbps";
                        }
                        else
                        {
                            unidadU = "Kbps";
                        }
                        String time = DateTime.Now.ToString("HH:mm:ss");
                        yval1.Add(download);
                        yval2.Add(upload);
                        xval0.Add(time);
                        index++;
                        if (index == 300)
                        {
                            index = 0;
                            totalDownload = 0;
                        }
                        if (systemRunning)
                        {
                            this.Invoke((MethodInvoker)delegate
                            {
                                lblNombreCPU.Text = nombreprocesador;
                                txtClockCPU.Text = relojprocesador + " MHz";
                                txtLoadCPU.Text = usoprocesador + " %";
                                txtTempCPU.Text = temperaturaprocesador + " °C";
                                txtPowerCPU.Text = energy + " W";
                                picHeadCpu.Image.Dispose();
                                if (usoprocesador > 70)
                                {
                                    picHeadCpu.Image = Image.FromFile(imagePathCpu3);
                                }
                                else if (usoprocesador > 40 && usoprocesador < 70)
                                {
                                    picHeadCpu.Image = Image.FromFile(imagePathCpu2);
                                }
                                else
                                {
                                    picHeadCpu.Image = Image.FromFile(imagePathCpu1);
                                }
                                lblCpuHead.Text = usoprocesador + " %";
                                pgTempCPU.Value = (int)temperaturaprocesador;
                                pgLoadCPU.Value = (int)usoprocesador;
                                pgPowerCPU.Value = (int)energy;
                                if (nombreprocesador.Contains("Intel"))
                                {
                                    pgClockCPU.Value = (int)relojprocesador * 100 / (int)maximoCPU;
                                }
                                else
                                {
                                    pgClockCPU.Value = (int)relojprocesador * 100 / 8000;
                                }
                                lblNombreGPU.Text = nombregpu.ToString();
                                txtTEmpGPU.Text = temperaturagpu + " °C";
                                txtClockGPU.Text = relojgpuCore + "/" + relojgpuMemory + " MHz";
                                txtLoadGPU.Text = usogpu + " %";
                                if (usogpu > 70)
                                {
                                    picHeadGpu.Image = Image.FromFile(imagePathGpu3);
                                }
                                else if (usogpu > 40 && usoprocesador < 70)
                                {
                                    picHeadGpu.Image = Image.FromFile(imagePathGpu2);
                                }
                                else
                                {
                                    picHeadGpu.Image = Image.FromFile(imagePathGpu1);
                                }
                                lblGpuHead.Text = usogpu + " %";
                                pgTemGPU.Value = (int)temperaturagpu;
                                int porClock = (int)relojgpuCore * 100 / (int)relojgpuMemory;
                                pgClockGPU.Value = (int)porClock;
                                pgLoadGPU.Value = (int)usogpu;
                                if (wattgpu == 0)
                                {
                                    txtFAnGPU.Text = fanGpu + " %";
                                    pgFanGPU.Value = (int)fanGpu;
                                    label24.Text = "Fan GPU";
                                }
                                else
                                {
                                    txtFAnGPU.Text = wattgpu + " W";
                                    pgFanGPU.Value = (int)(wattgpu * 100) / 300;
                                    label24.Text = "Power GPU";
                                }

                                lblDataMemoria.Text = memoriausada + " / " + memoriadispo + " GB";
                                lblporRAM.Text = Math.Round(porcememoria, 0) + " %";
                                lblRamHead.Text = Math.Round(porcememoria, 0) + " %";
                                progresscircularRam.Value = (int)porcememoria;

                                if (porcememoria > 90)
                                {
                                    picRamHead.Image = Image.FromFile(imagePathRam3);
                                }
                                else if (porcememoria > 65 && usoprocesador < 90)
                                {
                                    picRamHead.Image = Image.FromFile(imagePathRam2);
                                }
                                else
                                {
                                    picRamHead.Image = Image.FromFile(imagePathRam1);
                                }
                                lblTotalHDD.Text = freeSize + "/" + hddSize + " GB";
                                progresscircularHDD.Value = (int)PorcentajeHDD;
                                lblporHDD.Text = PorcentajeHDD + " %";
                                chart1.Series["Download"].Points.AddXY(xval0.LastOrDefault(), yval1.LastOrDefault());
                                chart1.Series["Upload"].Points.AddXY(xval0.LastOrDefault(), yval2.LastOrDefault());
                                if (chart1.Series["Download"].Points.Count > 25)
                                {
                                    chart1.Series["Download"].Points.RemoveAt(0);
                                    chart1.Series["Upload"].Points.RemoveAt(0);
                                }

                                this.lblRecepcion.Text = download.ToString();
                                this.lblUnidadDownload.Text = unidadD;
                                this.lblMaxima.Text = max + " Mbps";
                                this.lblAVG.Text = avg + " Mbps";

                                this.lblEnvio.Text = upload.ToString();
                                this.lblUnidadUp.Text = unidadU;

                                lblRedhead.Text = download + " " + unidadD + " / " + upload + " " + unidadU;

                                if (download > 100)
                                {
                                    picHeadRed.Image = Image.FromFile(imagePathRed3);
                                    pnlTdownload.BackColor = Color.DarkRed;
                                }
                                else if (download > 55 && download < 80)
                                {
                                    picHeadRed.Image = Image.FromFile(imagePathRed2);
                                    pnlTdownload.BackColor = Color.Orange;
                                }
                                else
                                {
                                    picHeadRed.Image = Image.FromFile(imagePathRed1);
                                    pnlTdownload.BackColor = Color.MediumSeaGreen;
                                }
                            });
                        }
                    }
                    catch (Exception ex)
                    {
                        setDataConsola("ERR0R:ThreadDatosServer: " + ex);
                    }
                    secon++;
                    Thread.Sleep(1000);
                }
            });
            thread.Start();
            thread.Name = "DatosServer";
        }

        private void ThreadRefreshCamaras()
        {
            Thread thread = new Thread(t =>
            {
                while (!stopEvent.Wait(0))
                {
                    if (counterRefreshStreams % 1800 == 0)
                    {
                        setDataConsola("Refrescando streams pantalla " + this.displaypantalla);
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
                            Console.WriteLine("Error :" + ex.Message);
                        }
                    }
                    Thread.Sleep(1000);
                }
            });
            thread.Name = "thread refresh camaras";
            thread.Start();
        }

        private void ThreadForceCloseDuplicatedCameras()
        {
            Thread thread = new Thread(t =>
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
                                setDataConsola("Cerrando reproductor duplicado " + rep.nombre);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Error ThreadForceCloseDuplicatedCameras:" + ex.Message);
                    }
                    Thread.Sleep(250);
                }
            });
            thread.Name = "thread refresh camaras";
            thread.Start();
        }

        private void ThreadGestionOSD()
        {
            Thread thread = new Thread(e =>
            {
                while (this.systemRunning)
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
                                    catch (Exception)
                                    {
                                    }
                                }
                            }
                        }
                        int secondsofday = (int)DateTime.Now.TimeOfDay.TotalSeconds;
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("ThreadGestionOSD Error:" + ex.Message);
                    }
                    Thread.Sleep(1000);
                }
            });
            thread.Name = "thread gestion osd";
            thread.Start();
        }

        private void ThreadGestionTelemetria()
        {
            Thread thread = new Thread(e =>
            {
                while (!stopEvent.Wait(0))
                {
                    int number = Process.GetCurrentProcess().Threads.Count;
                    //Console.WriteLine("number of thread: " + number);
                    this.numerothread = number;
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
                                            this.setDataConsola("Telemetria añadida " + container.displaypantalla + " celda: " + container.idcelda);
                                            //Console.WriteLine("telemetria añadida " + telemetria);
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
                                    if (!origen.Equals("") && !usuario.Equals("") && !password.Equals(""))
                                    {
                                        //significa que no se econtro la conexion
                                        ConexionMqtt conexion = new ConexionMqtt(origen, usuario, password, this);
                                        this.lista_conexionmqtt.Add(conexion);
                                        conexion.connectBroker();
                                    }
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
                        //do nothing
                    }
                    Thread.Sleep(1000);
                }
                try
                {
                    foreach (ConexionMqtt conexion in this.lista_conexionmqtt)
                    {
                        conexion.disconnectBroker();
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("ThreadGestionTelemetria" + ex);
                }
                //  Console.WriteLine("Force close");
            });
            thread.Start();
        }

        public void ShowNetworkInterfaces()
        {
            try
            {
                IPGlobalProperties computerProperties = IPGlobalProperties.GetIPGlobalProperties();
                NetworkInterface[] nics = NetworkInterface.GetAllNetworkInterfaces();

                this.lblNombrePC.Text = computerProperties.HostName;

                cmbAdaptadores.Items.Clear();
                this.lblAdaptador.Text = "Seleccione el adaptador Ethernet";
                if (nics == null || nics.Length < 1)
                {
                    textBox3.Text += "  No network interfaces found." + Environment.NewLine;
                    return;
                }
                foreach (NetworkInterface adapter in nics)
                {
                    IPInterfaceProperties properties = adapter.GetIPProperties();
                    var status = adapter.OperationalStatus.ToString();
                    var tipo = adapter.NetworkInterfaceType.ToString();
                    var descr = adapter.Description.ToString();

                    if (status == "Up" && tipo == "Ethernet" || tipo == "Wifi")
                    {
                        cmbAdaptadores.Items.Add(descr);
                    }
                }
                cmbAdaptadores.SelectedIndex = 0;
                interfacename = cmbAdaptadores.SelectedItem.ToString();
                infoAdaptador();
            }
            catch (Exception ex)
            {
                setDataConsola("Error ShowNetworkInterfaces: " + ex.Message);
            }
        }

        public void infoAdaptador()
        {
            IPGlobalProperties computerProperties = IPGlobalProperties.GetIPGlobalProperties();
            NetworkInterface[] nics = NetworkInterface.GetAllNetworkInterfaces();
            foreach (NetworkInterface adapter in nics)
            {
                IPInterfaceProperties properties = adapter.GetIPProperties();
                var status = adapter.OperationalStatus.ToString();
                var tipo = adapter.NetworkInterfaceType.ToString();
                var descr = adapter.Description.ToString();
                string adaptador = cmbAdaptadores.SelectedItem.ToString();
                if (adaptador == descr)
                {
                    lblMacAddress.Text = adapter.GetPhysicalAddress().ToString();
                    ShowIPAddresses(properties);
                    if (adapter.NetworkInterfaceType == NetworkInterfaceType.Loopback)
                    {
                        continue;
                    }
                    if (adapter.Supports(NetworkInterfaceComponent.IPv4))
                    {
                        IPv4InterfaceProperties ipv4 = properties.GetIPv4Properties();
                        lblMtu.Text = ipv4.Mtu.ToString();
                    }
                }
            }
        }

        public double DownloadEthernet()
        {
            double mbps = 0;
            string name = String.Empty;
            long bytesRecepcion = 0;
            try
            {
                ManagementObjectSearcher searcher = new ManagementObjectSearcher("root\\CIMV2", "SELECT * FROM Win32_PerfFormattedData_Tcpip_NetworkAdapter");
                foreach (ManagementObject queryObj in searcher.Get())
                {
                    name = queryObj["Name"].ToString();
                    if (name == interfacename)
                    {
                        bytesRecepcion = Int64.Parse(queryObj["BytesReceivedPersec"].ToString());
                        mbps = Math.Round(((double)bytesRecepcion / 125000), 1);
                        break;
                    }
                }
            }
            catch (ManagementException ex)
            {
                MessageBox.Show("Error DownloadEthernet() : " + ex.Message);
            }
            return mbps;
        }

        public double UploadEthernet()
        {
            double mbps = 0;
            try
            {
                long byteSendByte = 0;
                string name = String.Empty;
                ManagementObjectSearcher searcher = new ManagementObjectSearcher("root\\CIMV2", "SELECT * FROM Win32_PerfFormattedData_Tcpip_NetworkAdapter");
                foreach (ManagementObject queryObj in searcher.Get())
                {
                    name = queryObj["Name"].ToString();
                    if (name == interfacename)
                    {
                        byteSendByte = Int64.Parse(queryObj["BytesSentPersec"].ToString());
                        mbps = Math.Round(((double)byteSendByte / 125000), 1);
                        break;
                    }
                }
            }
            catch (ManagementException ex)
            {
                MessageBox.Show("Error UploadEthernet(): " + ex.Message);
                setDataConsola("Error UploadEthernet(): " + ex.Message);
            }
            return mbps;
        }

        public string GetMACAddress()
        {
            string MACAddress = String.Empty;
            try
            {
                ManagementClass mngtClass = new
                ManagementClass("Win32_NetworkAdapterConfiguration");
                ManagementObjectCollection mngtObjectCollection = mngtClass.GetInstances();
                foreach (var mngtObject in mngtObjectCollection)
                {
                    if (bool.Parse(mngtObject["IPEnabled"].ToString()))
                    {
                        MACAddress = mngtObject["MacAddress"].ToString();
                        break;
                    }
                }
                MACAddress = MACAddress.Replace(":", "");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error GetMACAddress():" + ex.Message);

            }
            return MACAddress;
        }

        public void ShowIPAddresses(IPInterfaceProperties adapterProperties)
        {
            try
            {
                IPAddressCollection dnsServers = adapterProperties.DnsAddresses;
                IPAddressInformationCollection anyCast = adapterProperties.AnycastAddresses;
                if (anyCast != null)
                {
                    foreach (IPAddressInformation any in anyCast)
                    {
                        textBox3.Text += ("  Anycast Address .......................... : {0} {1} {2}",
                            any.Address,
                            any.IsTransient ? "Transient" : "",
                            any.IsDnsEligible ? "DNS Eligible" : ""
                        );
                    }
                    textBox3.Text += Environment.NewLine;
                }
                MulticastIPAddressInformationCollection multiCast = adapterProperties.MulticastAddresses;
                if (multiCast != null)
                {
                    foreach (IPAddressInformation multi in multiCast)
                    {
                        textBox3.Text += ("  Multicast Address ....................... : {0} {1} {2}",
                            multi.Address,
                            multi.IsTransient ? "Transient" : "",
                            multi.IsDnsEligible ? "DNS Eligible" : ""
                        );
                    }
                    textBox3.Text += Environment.NewLine;
                }
                UnicastIPAddressInformationCollection uniCast = adapterProperties.UnicastAddresses;
                if (uniCast != null)
                {
                    string lifeTimeFormat = "dddd, MMMM dd, yyyy  hh:mm:ss tt";
                    foreach (UnicastIPAddressInformation uni in uniCast)
                    {
                        DateTime when;
                        textBox3.Text += "  Unicast Address ......................... : " + uni.Address + Environment.NewLine;
                        this.lblIPv4.Text = uni.Address + Environment.NewLine;
                        textBox3.Text += "  Prefix Origin ........................ : " + uni.PrefixOrigin + Environment.NewLine;
                        textBox3.Text += ("Suffix Origin ........................ : {0}", uni.SuffixOrigin) + Environment.NewLine;
                        textBox3.Text += ("Duplicate Address Detection .......... : {0}", uni.DuplicateAddressDetectionState) + Environment.NewLine;
                        when = DateTime.UtcNow + TimeSpan.FromSeconds(uni.AddressValidLifetime);
                        when = when.ToLocalTime();
                        textBox3.Text += ("     Valid Life Time ...................... : {0}", when.ToString(lifeTimeFormat, System.Globalization.CultureInfo.CurrentCulture)) + Environment.NewLine;
                        when = DateTime.UtcNow + TimeSpan.FromSeconds(uni.AddressPreferredLifetime);
                        when = when.ToLocalTime();
                        textBox3.Text += ("     Preferred life time .................. : {0}", when.ToString(lifeTimeFormat, System.Globalization.CultureInfo.CurrentCulture)) + Environment.NewLine;
                        when = DateTime.UtcNow + TimeSpan.FromSeconds(uni.DhcpLeaseLifetime);
                        when = when.ToLocalTime();
                        textBox3.Text += ("     DHCP Leased Life Time ................ : {0}", when.ToString(lifeTimeFormat, System.Globalization.CultureInfo.CurrentCulture)) + Environment.NewLine;
                    }
                }
            }
            catch (Exception ex)
            {
                setDataConsola("Error ShowIPAddresses():" + ex.Message);
                Console.WriteLine("Error ShowIPAddresses():" + ex.Message);
            }
        }

        private void removeStreamsFueraGrilla()
        {
            //Console.WriteLine("removing streams out of grid");
            setDataConsola("Removing streams out of grid");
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
                        setDataConsola("Closing stream " + reproductor.nombre + " Pantalla " + this.displaypantalla);
                    }
                    loop = false;
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                    setDataConsola("Error close stream " + ex.Message);
                }
            }
        }

        public void recargarInterfazDispositivos()
        {
            lista_dispositivos.Clear();
            updateTablaDispositivos();
        }

        public void RecargarGridListaCamaras()
        {
            this.pnlGridCamaras.Height = pnlGridCamaras.Height + 310;
            this.pnlMultiAccion.Visible = false;
            this.pnlMultiAccion.Controls.Clear();
            buttonCrearCamara.Checked = false;
            buttonCrearCamara.Enabled = true;
            loadListViewCamaras();
            loadTreeView();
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
            foreach (Secondary secondary in this.lista_pantallas_secundarias)
            {
                secondary.updateCamaras();
            }
            updateTablaDispositivos();
            recargarInterfazDispositivos();
        }

        public void RecargaLogo()
        {
            centroData = managerCentro.getCentro();
            string rutaImagen = centroData.logo;
            PictureBox picLogo = new PictureBox();
            picLogo.Image = null;
            try
            {
                Image imagen = Image.FromFile(rutaImagen);
                picLogo.Image = imagen;
            }
            catch (Exception)
            {
                Image imagen = Image.FromFile("images\\logos\\logo_omni.png");
                picLogo.Image = imagen;
            }
            picLogo.SizeMode = PictureBoxSizeMode.Zoom;
            picLogo.Dock = DockStyle.Fill;
            picLogo.BackColor = Color.Transparent;
            pnlLogo.Controls.Clear();
            pnlLogo.Controls.Add(picLogo);
        }

        public static int PingHost(string nameOrAddress)
        {
            bool pingable = false;
            Ping pinger = null;
            int ping = -1;
            try
            {
                pinger = new Ping();
                PingReply reply = pinger.Send(nameOrAddress, 100);
                //Console.WriteLine("Ping " + reply.RoundtripTime);
                pingable = reply.Status == IPStatus.Success;
                if (pingable)
                {
                    ping = (int)reply.RoundtripTime;
                }
            }
            catch (PingException)
            {
                // Discard PingExceptions and return false;
                Console.WriteLine("Ping error");
            }
            finally
            {
                if (pinger != null)
                {
                    pinger.Dispose();
                }
            }
            return ping;
        }

        public async Task<(bool success, double time)> PingTimeAsync(string ip, int timeout)
        {
            using var ping = new Ping();
            var reply = await ping.SendPingAsync(ip, timeout);
            if (reply.Status == IPStatus.Success)
            {
                return (true, reply.RoundtripTime);
            }
            else
            {
                return (false, 0);
            }
        }

        public void loadTelemetrias()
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
                            container.setSize(celda.panel.Size);
                            container.listener = this;
                            celda.panel.Refresh();
                            lista_container_telemetria.Add(container);
                        }
                    }
                    catch (Exception)
                    {
                        //literally do nothing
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

        public void closeSecondaryScreenStreams()
        {
            this.Dispose();
            Thread t = new Thread(() =>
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
                    //Console.WriteLine("Closing stream " + reproductor.nombre + " Pantalla " + this.displaypantalla);
                }
                Thread.Sleep(1000);
                computer.Close();
                System.Environment.Exit(0);
            });
            t.Start();
        }

        public void CloseAllStreams()
        {
            try
            {
                if (this.tipo == 1)
                {
                    foreach (Secondary app in this.lista_pantallas_secundarias)
                    {
                        if (app.tipo != 1)
                        {
                            app.closeSecondaryScreenStreams();
                        }
                    }
                    this.closeSecondaryScreenStreams();
                }
                else
                {
                    this.closeSecondaryScreenStreams();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("error 2213313 " + ex);
            }
        }

        public void closeSesion()
        {
            this.systemRunning = false;
            stopEvent.Set();
            this.Visible = false;
            try
            {
                foreach (Secondary app in this.lista_pantallas_secundarias)
                {
                    if (app.tipo != 1)
                    {
                        app.closeSecondaryScreenStreams();
                        app.Dispose();
                    }
                }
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
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("error 123 " + ex);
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
                                                                    Reproductor reproductor = new Reproductor(username, password, ip, col, row, camara.nombre, subcelda.id, camara.tipo, this, camara.id, subcelda.prioridad, 0, 0, this.displaypantalla, 0, 0, this, this, camara.transmisiontranscodificada);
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
                                                                    this.setDataConsola("Nueva reproductor creado " + reproductor.nombre);
                                                                    this.updateTablaDispositivos();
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
                                                                            Reproductor reproductor = new Reproductor(username, password, ip, col, row, camara.nombre, subcelda.id, camara.tipo, this, camara.id, subcelda.prioridad, camara.canal, nvr.id, this.displaypantalla, 0, 0, this, this, camara.transmisiontranscodificada);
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
                                                                            this.setDataConsola("Nueva reproductor creado " + reproductor.nombre);
                                                                            this.updateTablaDispositivos();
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
                                            Reproductor reproductor = new Reproductor(username, password, ip, col, row, camara.nombre, celda.id, camara.tipo, this, camara.id, celda.prioridad, 0, 0, this.displaypantalla, 0, 0, this, this, camara.transmisiontranscodificada);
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
                                            this.setDataConsola("Nueva reproductor creado " + reproductor.nombre);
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
                                                    Reproductor reproductor = new Reproductor(username, password, ip, col, row, camara.nombre, celda.id, camara.tipo, this, camara.id, celda.prioridad, camara.canal, nvr.id, this.displaypantalla, 0, 0, this, this, camara.transmisiontranscodificada);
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
                                                    this.setDataConsola("Nueva reproductor creado " + reproductor.nombre);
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
                setDataConsola("error create new reproductor " + ex);
            }
        }

        public void CloseStream(int idcelda)
        {
            try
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
                                                PaintCelda(celda.id, 0, this.displaypantalla);
                                                celda.selected = 1;
                                                celda.fakeback.Visible = true;
                                            }
                                        }
                                        this.lista_reproductores.Remove(reproductor);
                                        this.setDataConsola("Reproductor cerrado " + reproductor.nombre);
                                        this.updateTablaDispositivos();
                                        break;
                                    }
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                this.setDataConsola("Error Reproductor cerrado " + ex);
            }
        }

        private void keyPressed(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Escape)
            {
                if (this.maxgrillapanelvisible && !this.maxcamarainmaxgrillapanelvisible)
                {
                    this.header.Visible = true;
                    this.pnlSubHead.Visible = true;
                    this.pnlMenuLat.Visible = true;
                    this.pnlPie.Visible = true;
                    btnFullScreen.Visible = true;
                    btnCloseStream.Visible = true;
                    btnRefreshStream.Visible = true;
                    //this.guna2TileButton5.Visible = true;
                    btnSemiFull.Visible = true;
                    btnSemiFull.Checked = false;
                    maxgrillapanel.Visible = false;
                    maxgrillapanelvisible = false;
                    this.tableLayoutPanel1.Controls.Add(this.grilla, 1, 0);
                    btnLiveViewButton.Visible = false;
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
            this.ptzcontrol.Visible = false;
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
                            btnCloseStream.Visible = false;
                            this.guna2TileButton5.Visible = false;
                            btnRefreshStream.Visible = false;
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
                            btnCloseStream.Visible = true;
                            btnRefreshStream.Visible = true;
                            //this.guna2TileButton5.Visible = true;
                            btnSemiFull.Visible = true;
                            btnSemiFull.Checked = false;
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
                        //ocultarborderojo();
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

        public void pantallaActivaSelected(string displaypantalla)
        {
            foreach (PantallaActiva p in this.lista_pantallas_active)
            {
                if (displaypantalla.Equals(p.displaypantalla))
                {
                    if (p.primaria)
                    {
                        p.mainSelected();
                        this.button21.Enabled = false;
                        this.button21.Text = "Pantalla Principal";
                    }
                    else if (!p.selected)
                    {
                        p.setSelected();
                        this.button21.Enabled = true;
                        int counter = 0;
                        foreach (Pantalla pantalla in this.lista_pantallas_db)
                        {
                            if (pantalla.displaypantalla.Equals(displaypantalla))
                            {
                                counter++;
                                if (pantalla.activa == 1)
                                {
                                    this.button21.Text = "Desactivar Pantalla";
                                }
                                else
                                {
                                    this.button21.Text = "Activar Pantalla";
                                }
                            }
                        }
                        if (counter == 0)
                        {
                            //screen doesnt exist
                            this.button21.Text = "Activar Pantalla";
                        }
                    }
                }
                else
                {
                    p.setDeselected();
                }
            }
            this.lista_pantallas_db = this.managerPantallas.getPantallas();
        }

        public void notifyScreenMoved(string actualdisplay, string newdisplay)
        {
            if (newdisplay.Equals(this.displaypantalla))
            {
                //no se puede cerrar el main
                //devuelve la pantalla a su posicion anterior
                foreach (Screen screen in Screen.AllScreens)
                {
                    string dm = screen.DeviceName;
                    dm = dm.Replace(@"\", "");
                    dm = dm.Replace(@".", "");
                    if (dm.Equals(actualdisplay))
                    {
                        foreach (Secondary secondary in this.lista_pantallas_secundarias)
                        {
                            if (secondary.displaypantalla.Equals(actualdisplay))
                            {
                                secondary.closeSecondaryScreenStreams();
                                this.lista_pantallas_secundarias.Remove(secondary);
                                Secondary app = new Secondary(actualdisplay, 2, this, this, this);
                                app.StartPosition = FormStartPosition.Manual;
                                app.Location = new Point(screen.WorkingArea.X, screen.WorkingArea.Y);
                                app.EnableDoubleBuferring();
                                app.WindowState = FormWindowState.Maximized;
                                app.ControlBox = false;
                                app.Text = String.Empty;
                                app.Show();
                                this.lista_pantallas_secundarias.Add(app);
                                var confirmResult = MessageBox.Show("No puede cambiar de posicion la pantalla principal.", "Error!", MessageBoxButtons.OK);
                                break;
                            }
                        }
                    }
                }
            }
            else
            {
                Boolean checkscreen = this.managerPantallas.checkPantallaExists(newdisplay);
                if (checkscreen)
                {
                    //bdd
                    //si ya existe una pantalla con el display nuevo se actualiza al display anterior
                    managerGrilla.updateConexionDisplayChanged(actualdisplay, "temporal");
                    //se actualizan las relaciones anteriores de las camaras con la pantalla
                    managerCamaras.updateConexionCamaraCeldaDisplay(actualdisplay, "temporal");
                    //se actualiza la pantalla
                    managerPantallas.updatePantallaDisplay(actualdisplay, "temporal");
                    //se actualizan las telemetrias
                    managerTelemetria.updateDisplayTelemetria(actualdisplay, "temporal");

                    foreach (Secondary secondary in this.lista_pantallas_secundarias)
                    {
                        if (secondary.displaypantalla.Equals(actualdisplay))
                        {
                            secondary.displaypantalla = "temporal";
                            break;
                        }
                    }
                    //la conexion nueva
                    managerGrilla.updateConexionDisplayChanged(newdisplay, actualdisplay);
                    managerCamaras.updateConexionCamaraCeldaDisplay(newdisplay, actualdisplay);
                    managerPantallas.updatePantallaDisplay(newdisplay, actualdisplay);
                    managerTelemetria.updateDisplayTelemetria(newdisplay, actualdisplay);
                    //se restaura la conexion temporal
                    managerGrilla.updateConexionDisplayChanged("temporal", newdisplay);
                    managerCamaras.updateConexionCamaraCeldaDisplay("temporal", newdisplay);
                    managerPantallas.updatePantallaDisplay("temporal", newdisplay);
                    managerTelemetria.updateDisplayTelemetria("temporal", newdisplay);
                    foreach (Secondary secondary in this.lista_pantallas_secundarias)
                    {
                        if (secondary.displaypantalla.Equals(newdisplay))
                        {
                            secondary.closeSecondaryScreenStreams();
                            secondary.Dispose();
                            lista_pantallas_secundarias.Remove(secondary);
                            break;
                        }
                    }
                    foreach (Secondary secondary in this.lista_pantallas_secundarias)
                    {
                        if (secondary.displaypantalla.Equals("temporal"))
                        {
                            secondary.displaypantalla = newdisplay;
                            secondary.updateRelacionDisplay();
                            foreach (Screen screen in Screen.AllScreens)
                            {
                                try
                                {
                                    string dm = screen.DeviceName;
                                    dm = dm.Replace(@"\", "");
                                    dm = dm.Replace(@".", "");
                                    if (dm.Equals(actualdisplay))
                                    {
                                        Secondary app = new Secondary(actualdisplay, 2, this, this, this);
                                        app.StartPosition = FormStartPosition.Manual;
                                        app.Location = new Point(screen.WorkingArea.X, screen.WorkingArea.Y);
                                        app.EnableDoubleBuferring();
                                        app.WindowState = FormWindowState.Maximized;
                                        app.ControlBox = false;
                                        app.Text = String.Empty;
                                        app.Show();
                                        this.lista_pantallas_secundarias.Add(app);
                                        break;
                                    }
                                }
                                catch (Exception ex)
                                {
                                    Console.WriteLine(ex.ToString());
                                }
                            }
                            break;
                        }
                    }
                }
                else
                {
                    managerGrilla.updateConexionDisplayChanged(actualdisplay, newdisplay);
                    managerCamaras.updateConexionCamaraCeldaDisplay(actualdisplay, newdisplay);
                    managerPantallas.updatePantallaDisplay(actualdisplay, newdisplay);
                    managerTelemetria.updateDisplayTelemetria(actualdisplay, newdisplay);
                    this.displaypantalla = newdisplay;
                }
                this.setDataConsola("Pantalla reubicada " + actualdisplay);
            }
            cargaPantallasReferencia();
        }

        private void header_MouseUp(object sender, MouseEventArgs e)
        {
            checkchangepantalla();
        }

        private void header_DoubleClick(object sender, MouseEventArgs e)
        {
            if (this.WindowState.Equals(FormWindowState.Maximized))
            {
                this.WindowState = FormWindowState.Normal;
            }
            else
            {
                this.WindowState = FormWindowState.Maximized;
                checkchangepantalla();
            }
        }

        public void HardwareMonitor()
        {
            try
            {
                foreach (var hardware in computer.Hardware)
                {
                    hardware.Update();
                    //SMBios sMBios = computer.SMBios;
                    if (hardware.HardwareType == HardwareType.Cpu)
                    {
                        ManagementObjectSearcher searcher = new ManagementObjectSearcher("SELECT * FROM Win32_Processor");
                        foreach (ManagementObject obj in searcher.Get())
                        {
                            string serialNumber = obj["ProcessorID"].ToString();
                            // Console.WriteLine("Número de serie del procesador: " + serialNumber);
                        }
                        int core = 0;
                        double clock = 0;
                        double power = 0;
                        foreach (var sensor in hardware.Sensors)
                        {
                            switch (sensor.SensorType)
                            {
                                case SensorType.Temperature:
                                    //Console.WriteLine("{0} Temperature: {1}°C", hardware.Name, sensor.Value);
                                    nombreprocesador = hardware.Name;
                                    temperaturaprocesador = Math.Round((decimal)sensor.Value, 2);
                                    break;
                                case SensorType.Load:
                                    if (sensor.Name == "CPU Total")
                                    {
                                        // Console.WriteLine("{0} Load: {1}%", hardware.Name, sensor.Value);
                                        usoprocesador = Math.Round((decimal)sensor.Value, 2);
                                    }
                                    break;
                                case SensorType.Clock:
                                    if (sensor.Name.ToString().Contains("Core"))
                                    {
                                        clock += (double)sensor.Value;
                                        core++;
                                    }
                                    break;
                                case SensorType.Power:
                                    if (sensor.Name.ToString().Contains("Package"))
                                    {
                                        // Console.WriteLine("{0} Power: {1} W", hardware.Name, sensor.Value);
                                        power = (double)sensor.Value;
                                        energy = Math.Round(power, 2);
                                    }
                                    break;
                            }
                            // Console.WriteLine("{0} Clock: {1} MHz", hardware.Name, sensor.Value);
                            relojprocesador = Math.Round(clock / core, 2);
                        }
                    }
                    if (hardware.HardwareType == HardwareType.GpuNvidia)
                    {
                        foreach (var sensor in hardware.Sensors)
                        {
                            switch (sensor.SensorType)
                            {
                                case SensorType.Temperature:
                                    //Console.WriteLine("{0} Temperature: {1}°C", hardware.Name, sensor.Value);
                                    if (sensor.Name.ToString().Contains("GPU Core"))
                                    {
                                        nombregpu = hardware.Name;
                                        temperaturagpu = Math.Round((double)sensor.Value, 2);
                                    }
                                    break;
                                case SensorType.Load:
                                    //  Console.WriteLine("{0} Load: {1}%", hardware.Name, sensor.Value);
                                    if (sensor.Name.ToString().Contains("GPU Core"))
                                    {
                                        usogpu = Math.Round((double)sensor.Value, 2);
                                    }
                                    if (sensor.Name.ToString().Contains("GPU Power"))
                                    {
                                        powerload = Math.Round((double)sensor.Value, 2);
                                    }
                                    break;
                                case SensorType.Clock:
                                    // Console.WriteLine("{0} Clock: {1} MHz", hardware.Name, sensor.Value);
                                    if (sensor.Name.ToString().Contains("GPU Core"))
                                    {
                                        relojgpuCore = Math.Round((double)sensor.Value, 2);
                                    }
                                    if (sensor.Name.ToString().Contains("GPU Memory"))
                                    {
                                        relojgpuMemory = Math.Round((double)sensor.Value, 0);
                                    }

                                    break;
                                case SensorType.Power:
                                    //   Console.WriteLine("{0} Power: {1} W", hardware.Name, sensor.Value);
                                    if (sensor.Name.ToString().Contains("GPU Package"))
                                    {
                                        wattgpu = Math.Round((double)sensor.Value, 2);
                                    }
                                    break;
                            }
                        }
                    }
                    if (hardware.HardwareType == HardwareType.Memory)
                    {
                        foreach (var sensor in hardware.Sensors)
                        {
                            switch (sensor.SensorType)
                            {
                                case SensorType.Load:

                                    if (sensor.Name.ToString().Contains("Memory"))
                                    {
                                        porcememoria = Math.Round((double)sensor.Value, 2);
                                    }
                                    break;
                                case SensorType.Data:
                                    if (sensor.Name.ToString().Contains("Memory Used"))
                                    {
                                        memoriausada = Math.Round((double)sensor.Value, 2);
                                    }
                                    if (sensor.Name.ToString().Contains("Memory Available"))
                                    {
                                        memoriadispo = Math.Round((double)sensor.Value, 2);
                                    }
                                    break;
                            }
                        }
                    }
                    if (hardware.HardwareType == HardwareType.Storage)
                    {
                        hddSize = 0;
                        freeSize = 0;
                        usoHdd = 0;
                        PorcentajeHDD = 0;
                        //Referir al namespace \\root\cimv2
                        ManagementScope scope = new ManagementScope("\\root\\cimv2");
                        //Crear un objeto para consultar una tabla del namespace
                        ObjectQuery query = new ObjectQuery("SELECT * FROM Win32_LogicalDisk");
                        //Ejecutar el query
                        ManagementObjectSearcher hdd = new ManagementObjectSearcher(scope, query);
                        //string unidades = "";
                        //Iterar en los resultados del query
                        foreach (ManagementObject item in hdd.Get())
                        {
                            long hddSizeBytes = Int64.Parse(item["Size"].ToString());
                            double hddSizeGBytes = hddSizeBytes / 1024 / 1024 / 1024;
                            long hddFreeSpace = Int64.Parse(item["FreeSpace"].ToString());
                            double hddFreeGBytes = hddFreeSpace / 1024 / 1024 / 1024;
                            hddSize = hddSize + (int)hddSizeGBytes;
                            freeSize = freeSize + (int)hddFreeGBytes;
                            //unidades += item["DeviceId"].ToString() + Environment.NewLine;
                        }
                        usoHdd = hddSize - freeSize;
                        PorcentajeHDD = Math.Round((usoHdd * 100 / hddSize), 0);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error Hardware monitor: " + ex.Message);
            }
        }

        public void gestionEstadoPantalla()
        {
            foreach (PantallaActiva pantallaactiva in this.lista_pantallas_active)
            {
                if (pantallaactiva.selected)
                {
                    if (pantallaactiva.ejecucion == 1)
                    {
                        //finaliza pantalla
                        foreach (Secondary secondary in this.lista_pantallas_secundarias)
                        {
                            if (secondary.displaypantalla.Equals(pantallaactiva.displaypantalla))
                            {
                                secondary.closeSecondaryScreenStreams();
                                pantallaactiva.ejecucion = 0;
                                managerPantallas.updateActiva(secondary.displaypantalla, 0);
                                pantallaactiva.buildLabel();
                                this.button21.Text = "Activar Pantalla";
                                this.lista_pantallas_secundarias.Remove(secondary);
                                break;
                            }
                        }
                    }
                    else
                    {
                        this.button21.Enabled = false;
                        this.button21.Text = "Desactivar Pantalla";
                        //verifica si la pantalla existe
                        string displaypantlla = pantallaactiva.displaypantalla;
                        Boolean pantallafound = false;
                        foreach (Pantalla pantalla in this.lista_pantallas_db)
                        {
                            if (pantalla.displaypantalla.Equals(displaypantlla))
                            {
                                pantallafound = true;
                            }
                        }
                        if (!pantallafound)
                        {
                            Pantalla p = new Pantalla();
                            p.displaypantalla = displaypantlla;
                            p.activa = 1;
                            p.tipo = 2;
                            this.managerPantallas.guardarPantalla(p);
                            this.lista_pantallas_db = managerPantallas.getPantallas();
                        }
                        Secondary secondary = new Secondary(pantallaactiva.displaypantalla, 2, this, this, this);
                        secondary.StartPosition = FormStartPosition.Manual;
                        secondary.Location = new Point(pantallaactiva.boundx, pantallaactiva.boundy);
                        secondary.EnableDoubleBuferring();
                        secondary.WindowState = FormWindowState.Maximized;
                        secondary.ControlBox = false;
                        secondary.Text = String.Empty;
                        secondary.Show();
                        this.lista_pantallas_secundarias.Add(secondary);
                        pantallaactiva.ejecucion = 1;
                        managerPantallas.updateActiva(secondary.displaypantalla, 1);
                        pantallaactiva.buildLabel();
                    }
                }
            }
        }

        public void notifyScreenClosed(string displaypantalla)
        {
            try
            {
                foreach (Secondary pantalla in this.lista_pantallas_secundarias)
                {
                    if (pantalla.displaypantalla.Equals(displaypantalla))
                    {
                        managerPantallas.updateActiva(pantalla.displaypantalla, 0);
                        foreach (Pantalla p in this.lista_pantallas_db)
                        {
                            if (p.displaypantalla.Equals(pantalla.displaypantalla))
                            {
                                p.activa = 0;
                            }
                        }
                        foreach (PantallaActiva pa in this.lista_pantallas_active)
                        {
                            if (pa.displaypantalla.Equals(displaypantalla))
                            {
                                this.Invoke((MethodInvoker)delegate
                                {
                                    if (pa.selected)
                                    {
                                        this.button21.Text = "Activar Pantalla";
                                    }
                                    pa.ejecucion = 0;
                                    pa.buildLabel();
                                });
                            }
                        }
                        this.lista_pantallas_secundarias.Remove(pantalla);
                        break;
                    }
                }
                Console.WriteLine("Secondary closed");
                this.setDataConsola("Pantalla cerrada: " + displaypantalla);
            }
            catch (Exception ex)
            {
                this.setDataConsola("Error notifyScreenClosed: " + ex);
            }
        }

        public void reloadOsd()
        {
            this.lista_osd = this.managerOsd.getOsds();
            foreach (Secondary secondary in this.lista_pantallas_secundarias)
            {
                secondary.reloadOsd();
            }
        }

        public void RecargarGridListaNVR()
        {
            this.pnlgridnvr.Height = pnlgridnvr.Height + 310;
            this.pnlMultiaccionNVR.Controls.Clear();
            this.pnlMultiaccionNVR.Visible = false;
            buttonCrearNvr.Checked = false;
            buttonCrearNvr.Enabled = true;
            loadListViewNVR();
            loadListViewCamaras();
            foreach (Secondary secondary in this.lista_pantallas_secundarias)
            {
                secondary.updateNvrs();
            }
            loadNvrs();
            //loadInterfazNVR();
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

        public void RecargarGridListaUsuarios()
        {
            loadListViewUsuarios();
            pnlbackusuarios.Visible = false;
            buttonCrearUsuario.Checked = false;
            buttonCrearUsuario.Enabled = true;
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
                }
            }
        }

        public void notifyNewGridCreated()
        {
            int oldgrilla = 0;
            int indice = 0;
            try
            {
                oldgrilla = ((Grilla)comboBox2.SelectedItem).id;
            }
            catch (Exception)
            {
            }
            this.lista_grillas = managerGrilla.getGrillas();
            this.lista_celdas = managerGrilla.getCeldas();
            this.lista_grillas_embeded = managerGrilla.getGrillasEmbeded();
            this.lista_conexion_grillas_embeded = managerGrilla.getConexionGrillasEmbeded();
            this.loadComboGrillas();
            Grilla item = lista_grillas.Find(item => item.id == oldgrilla);
            if (item != null)
            {
                var nombre_grilla = item.nombre;
                indice = comboBox2.FindStringExact(nombre_grilla);
            }
            foreach (Secondary pantalla in this.lista_pantallas_secundarias)
            {
                pantalla.notifyGridCreated();
            }
            this.setDataConsola("Nueva grilla Creada");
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

        public Point getScreenLocation()
        {
            return this.Location;
        }

        public void startMovePtzUp(int speed, int idcamara, int idcelda, string display)
        {
            if (display.Equals(this.displaypantalla))
            {
                foreach (Reproductor reproductor in this.lista_reproductores)
                {
                    if (reproductor.idcamara == idcamara && reproductor.idcelda == idcelda)
                    {
                        reproductor.ptzMoveUpStart(speed);
                    }
                }
            }
            else
            {
                foreach (Secondary app in this.lista_pantallas_secundarias)
                {
                    if (app.displaypantalla.Equals(display))
                    {
                        app.ptzMoveUpstart(speed, idcamara, idcelda);
                    }
                }
            }
        }
        public void stopMovePtzUp(int idcamara, int idcelda, string display)
        {
            if (display.Equals(this.displaypantalla))
            {
                foreach (Reproductor reproductor in this.lista_reproductores)
                {
                    if (reproductor.idcamara == idcamara && reproductor.idcelda == idcelda)
                    {
                        reproductor.ptzMoveUpStop();
                    }
                }
            }
            else
            {
                foreach (Secondary app in this.lista_pantallas_secundarias)
                {
                    if (app.displaypantalla.Equals(display))
                    {
                        app.ptzMoveUpStop(idcamara, idcelda);
                    }
                }
            }
        }

        public void startMovePtzDown(int speed, int idcamara, int idcelda, string display)
        {
            if (display.Equals(this.displaypantalla))
            {
                foreach (Reproductor reproductor in this.lista_reproductores)
                {
                    if (reproductor.idcamara == idcamara && reproductor.idcelda == idcelda)
                    {
                        reproductor.ptzMoveDownStart(speed);
                    }
                }
            }
            else
            {
                foreach (Secondary app in this.lista_pantallas_secundarias)
                {
                    if (app.displaypantalla.Equals(display))
                    {
                        app.ptzMoveDownStart(speed, idcamara, idcelda);
                    }
                }
            }
        }

        public void stopMovePtzDown(int idcamara, int idcelda, string display)
        {
            if (display.Equals(this.displaypantalla))
            {
                foreach (Reproductor reproductor in this.lista_reproductores)
                {
                    if (reproductor.idcamara == idcamara && reproductor.idcelda == idcelda)
                    {
                        reproductor.ptzMoveDownStop();
                    }
                }
            }
            else
            {
                foreach (Secondary app in this.lista_pantallas_secundarias)
                {
                    if (app.displaypantalla.Equals(display))
                    {
                        app.ptzMoveDownStop(idcamara, idcelda);
                    }
                }
            }
        }

        public void startMovePtzRight(int speed, int idcamara, int idcelda, string display)
        {
            if (display.Equals(this.displaypantalla))
            {
                foreach (Reproductor reproductor in this.lista_reproductores)
                {
                    if (reproductor.idcamara == idcamara && reproductor.idcelda == idcelda)
                    {
                        reproductor.ptzMoveRightStart(speed);
                    }
                }
            }
            else
            {
                foreach (Secondary app in this.lista_pantallas_secundarias)
                {
                    if (app.displaypantalla.Equals(display))
                    {
                        app.ptzMoveRightStart(speed, idcamara, idcelda);
                    }
                }
            }
        }

        public void stopMovePtzRight(int idcamara, int idcelda, string display)
        {
            if (display.Equals(this.displaypantalla))
            {
                foreach (Reproductor reproductor in this.lista_reproductores)
                {
                    if (reproductor.idcamara == idcamara && reproductor.idcelda == idcelda)
                    {
                        reproductor.ptzMoveRightStop();
                    }
                }
            }
            else
            {
                foreach (Secondary app in this.lista_pantallas_secundarias)
                {
                    if (app.displaypantalla.Equals(display))
                    {
                        app.ptzMoveRightStop(idcamara, idcelda);
                    }
                }
            }
        }

        public void startMovePtzLeft(int speed, int idcamara, int idcelda, string display)
        {
            if (display.Equals(this.displaypantalla))
            {
                foreach (Reproductor reproductor in this.lista_reproductores)
                {
                    if (reproductor.idcamara == idcamara && reproductor.idcelda == idcelda)
                    {
                        reproductor.ptzMoveLeftStart(speed);
                    }
                }
            }
            else
            {
                foreach (Secondary app in this.lista_pantallas_secundarias)
                {
                    if (app.displaypantalla.Equals(display))
                    {
                        app.ptzMoveLeftStart(speed, idcamara, idcelda);
                    }
                }
            }
        }

        public void stopMovePtzLeft(int idcamara, int idcelda, string display)
        {
            if (display.Equals(this.displaypantalla))
            {
                foreach (Reproductor reproductor in this.lista_reproductores)
                {
                    if (reproductor.idcamara == idcamara && reproductor.idcelda == idcelda)
                    {
                        reproductor.ptzMoveLeftStop();
                    }
                }
            }
            else
            {
                foreach (Secondary app in this.lista_pantallas_secundarias)
                {
                    if (app.displaypantalla.Equals(display))
                    {
                        app.ptzMoveLeftStop(idcamara, idcelda);
                    }
                }
            }
        }

        public void startMovePtzUpRight(int speed, int idcamara, int idcelda, string display)
        {
            if (display.Equals(this.displaypantalla))
            {
                foreach (Reproductor reproductor in this.lista_reproductores)
                {
                    if (reproductor.idcamara == idcamara && reproductor.idcelda == idcelda)
                    {
                        reproductor.ptzMoveUpRightStart(speed);
                    }
                }
            }
            else
            {
                foreach (Secondary app in this.lista_pantallas_secundarias)
                {
                    if (app.displaypantalla.Equals(display))
                    {
                        app.ptzMoveUpRightStart(speed, idcamara, idcelda);
                    }
                }
            }
        }

        public void stopMovePtzUpRight(int idcamara, int idcelda, string display)
        {
            if (display.Equals(this.displaypantalla))
            {
                foreach (Reproductor reproductor in this.lista_reproductores)
                {
                    if (reproductor.idcamara == idcamara && reproductor.idcelda == idcelda)
                    {
                        reproductor.ptzMoveUpRightStop();
                    }
                }
            }
            else
            {
                foreach (Secondary app in this.lista_pantallas_secundarias)
                {
                    if (app.displaypantalla.Equals(display))
                    {
                        app.ptzMoveRightUpStop(idcamara, idcelda);
                    }
                }
            }
        }

        public void startMovePtzDownRight(int speed, int idcamara, int idcelda, string display)
        {
            if (display.Equals(this.displaypantalla))
            {
                foreach (Reproductor reproductor in this.lista_reproductores)
                {
                    if (reproductor.idcamara == idcamara && reproductor.idcelda == idcelda)
                    {
                        reproductor.ptzMoveDownRightStart(speed);
                    }
                }
            }
            else
            {
                foreach (Secondary app in this.lista_pantallas_secundarias)
                {
                    if (app.displaypantalla.Equals(display))
                    {
                        app.ptzMoveDownRightStart(speed, idcamara, idcelda);
                    }
                }
            }
        }

        public void stopMovePtzDownRight(int idcamara, int idcelda, string display)
        {
            if (display.Equals(this.displaypantalla))
            {
                foreach (Reproductor reproductor in this.lista_reproductores)
                {
                    if (reproductor.idcamara == idcamara && reproductor.idcelda == idcelda)
                    {
                        reproductor.ptzMoveDownRightStop();
                    }
                }
            }
            else
            {
                foreach (Secondary app in this.lista_pantallas_secundarias)
                {
                    if (app.displaypantalla.Equals(display))
                    {
                        app.ptzMovedownRightStop(idcamara, idcelda);
                    }
                }
            }
        }

        public void startMovePtzUpLeft(int speed, int idcamara, int idcelda, string display)
        {
            if (display.Equals(this.displaypantalla))
            {
                foreach (Reproductor reproductor in this.lista_reproductores)
                {
                    if (reproductor.idcamara == idcamara && reproductor.idcelda == idcelda)
                    {
                        reproductor.ptzMoveUpLeftStart(speed);
                    }
                }
            }
            else
            {
                foreach (Secondary app in this.lista_pantallas_secundarias)
                {
                    if (app.displaypantalla.Equals(display))
                    {
                        app.ptzMoveUpLeftStart(speed, idcamara, idcelda);
                    }
                }
            }
        }

        public void stopMovePtzUpLeft(int idcamara, int idcelda, string display)
        {
            if (display.Equals(this.displaypantalla))
            {
                foreach (Reproductor reproductor in this.lista_reproductores)
                {
                    if (reproductor.idcamara == idcamara && reproductor.idcelda == idcelda)
                    {
                        reproductor.ptzMoveUpLeftStop();
                    }
                }
            }
            else
            {
                foreach (Secondary app in this.lista_pantallas_secundarias)
                {
                    if (app.displaypantalla.Equals(display))
                    {
                        app.ptzMoveUpLeftStop(idcamara, idcelda);
                    }
                }
            }
        }

        public void startMovePtzDownLeft(int speed, int idcamara, int idcelda, string display)
        {
            if (display.Equals(this.displaypantalla))
            {
                foreach (Reproductor reproductor in this.lista_reproductores)
                {
                    if (reproductor.idcamara == idcamara && reproductor.idcelda == idcelda)
                    {
                        reproductor.ptzMoveDownLeftStart(speed);
                    }
                }
            }
            else
            {
                foreach (Secondary app in this.lista_pantallas_secundarias)
                {
                    if (app.displaypantalla.Equals(display))
                    {
                        app.ptzMoveDownLeftStart(speed, idcamara, idcelda);
                    }
                }
            }
        }

        public void stopMovePtzDownLeft(int idcamara, int idcelda, string display)
        {
            if (display.Equals(this.displaypantalla))
            {
                foreach (Reproductor reproductor in this.lista_reproductores)
                {
                    if (reproductor.idcamara == idcamara && reproductor.idcelda == idcelda)
                    {
                        reproductor.ptzMoveDownLeftStop();
                    }
                }
            }
            else
            {
                foreach (Secondary app in this.lista_pantallas_secundarias)
                {
                    if (app.displaypantalla.Equals(display))
                    {
                        app.ptzMoveDownLeftStop(idcamara, idcelda);
                    }
                }
            }
        }

        public void startZoomOut(int speed, int idcamara, int idcelda, string display)
        {
            if (display.Equals(this.displaypantalla))
            {
                foreach (Reproductor reproductor in this.lista_reproductores)
                {
                    if (reproductor.idcamara == idcamara && reproductor.idcelda == idcelda)
                    {
                        reproductor.ptzZoomOutStart(speed);
                    }
                }
            }
            else
            {
                foreach (Secondary app in this.lista_pantallas_secundarias)
                {
                    if (app.displaypantalla.Equals(display))
                    {
                        app.ptzZoomOutStart(speed, idcamara, idcelda);
                    }
                }
            }
        }

        public void startZoom(int speed, int idcamara, int idcelda, string display)
        {
            if (display.Equals(this.displaypantalla))
            {
                foreach (Reproductor reproductor in this.lista_reproductores)
                {
                    if (reproductor.idcamara == idcamara && reproductor.idcelda == idcelda)
                    {
                        reproductor.ptzZoomInStart(speed);
                    }
                }
            }
            else
            {
                foreach (Secondary app in this.lista_pantallas_secundarias)
                {
                    if (app.displaypantalla.Equals(display))
                    {
                        app.ptzZoomInStart(speed, idcamara, idcelda);
                    }
                }
            }
        }

        public void stopZoom(int idcamara, int idcelda, string display)
        {
            if (display.Equals(this.displaypantalla))
            {
                foreach (Reproductor reproductor in this.lista_reproductores)
                {
                    if (reproductor.idcamara == idcamara && reproductor.idcelda == idcelda)
                    {
                        reproductor.ptzZoomInStop();
                    }
                }
            }
            else
            {
                foreach (Secondary app in this.lista_pantallas_secundarias)
                {
                    if (app.displaypantalla.Equals(display))
                    {
                        app.ptzZoomInStop(idcamara, idcelda);
                    }
                }
            }
        }

        public void stopZoomOut(int idcamara, int idcelda, string display)
        {
            if (display.Equals(this.displaypantalla))
            {
                foreach (Reproductor reproductor in this.lista_reproductores)
                {
                    if (reproductor.idcamara == idcamara && reproductor.idcelda == idcelda)
                    {
                        reproductor.ptzZoomOutStop();
                    }
                }
            }
            else
            {
                foreach (Secondary app in this.lista_pantallas_secundarias)
                {
                    if (app.displaypantalla.Equals(display))
                    {
                        app.ptzZoomOutStop(idcamara, idcelda);
                    }
                }
            }
        }

        public void startWiper(int speed, int idcamara, int idcelda, string display)
        {
            if (display.Equals(this.displaypantalla))
            {
                foreach (Reproductor reproductor in this.lista_reproductores)
                {
                    if (reproductor.idcamara == idcamara && reproductor.idcelda == idcelda)
                    {
                        reproductor.ptzActivateWiperStart();
                    }
                }
            }
            else
            {
                foreach (Secondary app in this.lista_pantallas_secundarias)
                {
                    if (app.displaypantalla.Equals(display))
                    {
                        app.ptzActivateWiperStart(speed, idcamara, idcelda);
                    }
                }
            }
        }

        public void stopWiper(int idcamara, int idcelda, string display)
        {
            if (display.Equals(this.displaypantalla))
            {
                foreach (Reproductor reproductor in this.lista_reproductores)
                {
                    if (reproductor.idcamara == idcamara && reproductor.idcelda == idcelda)
                    {
                        reproductor.ptzActivateWiperStop();
                    }
                }
            }
            else
            {
                foreach (Secondary app in this.lista_pantallas_secundarias)
                {
                    if (app.displaypantalla.Equals(display))
                    {
                        app.ptzActivateWiperStop(idcamara, idcelda);
                    }
                }
            }
        }

        public void startFocusIn(int speed, int idcamara, int idcelda, string display)
        {
            if (display.Equals(this.displaypantalla))
            {
                foreach (Reproductor reproductor in this.lista_reproductores)
                {
                    if (reproductor.idcamara == idcamara && reproductor.idcelda == idcelda)
                    {
                        reproductor.ptzFocusInStart();
                    }
                }
            }
            else
            {
                foreach (Secondary app in this.lista_pantallas_secundarias)
                {
                    if (app.displaypantalla.Equals(display))
                    {
                        app.stopFocusIn(idcamara, idcelda);
                    }
                }
            }
        }

        public void stopFocusIn(int idcamara, int idcelda, string display)
        {
            if (display.Equals(this.displaypantalla))
            {
                foreach (Reproductor reproductor in this.lista_reproductores)
                {
                    if (reproductor.idcamara == idcamara && reproductor.idcelda == idcelda)
                    {
                        reproductor.ptzFocusInStop();
                    }
                }
            }
            else
            {
                foreach (Secondary app in this.lista_pantallas_secundarias)
                {
                    if (app.displaypantalla.Equals(display))
                    {
                        app.stopFocusIn(idcamara, idcelda);
                    }
                }
            }
        }

        public void startFocusOut(int speed, int idcamara, int idcelda, string display)
        {
            if (display.Equals(this.displaypantalla))
            {
                foreach (Reproductor reproductor in this.lista_reproductores)
                {
                    if (reproductor.idcamara == idcamara && reproductor.idcelda == idcelda)
                    {
                        reproductor.ptzFocusOutStart();
                    }
                }
            }
            else
            {
                foreach (Secondary app in this.lista_pantallas_secundarias)
                {
                    if (app.displaypantalla.Equals(display))
                    {
                        app.startFocusOut(speed, idcamara, idcelda);
                    }
                }
            }
        }

        public void stopFocusOut(int idcamara, int idcelda, string display)
        {
            if (display.Equals(this.displaypantalla))
            {
                foreach (Reproductor reproductor in this.lista_reproductores)
                {
                    if (reproductor.idcamara == idcamara && reproductor.idcelda == idcelda)
                    {
                        reproductor.ptzFocusOutStop();
                    }
                }
            }
            else
            {
                foreach (Secondary app in this.lista_pantallas_secundarias)
                {
                    if (app.displaypantalla.Equals(display))
                    {
                        app.ptzStopFocusOut(idcamara, idcelda);
                    }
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
                                                        container.buttonoverlay.BringToFront();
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
                            container.buttonoverlay.BringToFront();
                        }
                    }
                }
            }
        }

        public void PaintCelda(int idcelda, int idcamara, string displaypantalla)
        {
            if (displaypantalla.Equals(this.displaypantalla))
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
                            //celda.panel.BackColor = Color.FromArgb(0, 160, 0);
                            //celda.selected = 0;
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
                                this.PanelControlPtz.Visible = true;
                                if (this.maxgrillapanelvisible || this.maxcamarainmaxgrillapanelvisible)
                                {
                                    Console.WriteLine("ptz selected on maximized grid");
                                    if (!this.ptzcontrol.Visible)
                                    {
                                        ptzcontrol.StartPosition = FormStartPosition.CenterScreen;
                                        ptzcontrol.Show();
                                    }
                                    ptzcontrol.loadData(idcamara, idcelda, displaypantalla, x.nombre);
                                }
                                else
                                {
                                    this.ptzcontrol.HideControl();
                                }
                            }
                            else
                            {
                                this.PanelControlPtz.Visible = false;
                                this.ptzcontrol.HideControl();
                            }
                        }
                    }
                }
                else
                {
                    this.ptzcontrol.HideControl();
                }
                foreach (Secondary secondary in this.lista_pantallas_secundarias)
                {
                    secondary.PaintCelda(0, 0);
                }
                this.idcamaraselected = idcamara;
            }
            else
            {
                Boolean maxed = false;
                foreach (Secondary secondary in this.lista_pantallas_secundarias)
                {
                    if (secondary.displaypantalla.Equals(displaypantalla))
                    {
                        secondary.PaintCelda(idcelda, idcamara);
                        if (secondary.maxgrillapanelvisible || secondary.maxcamarainmaxgrillapanelvisible)
                        {
                            maxed = true;
                        }
                    }
                    else
                    {
                        secondary.PaintCelda(0, 0);
                    }
                }
                foreach (Celda celda in this.lista_celdas)
                {
                    if (celda.iscuadrante == 0)
                    {
                        celda.selected = 0;
                        celda.panel.Padding = new Padding(0);
                        celda.panel.BackColor = Color.FromArgb(20, 20, 20);
                        celda.fakeback.Visible = false;
                    }
                }
                foreach (Camara camara in this.lista_camaras)
                {
                    if (idcamara != 0)
                    {
                        if (camara.id == idcamara)
                        {
                            if (camara.tipo == 1)
                            {
                                if (maxed)
                                {
                                    this.ptzcontrol.Show();
                                    ptzcontrol.loadData(idcamara, idcelda, displaypantalla, camara.nombre);
                                }
                                else
                                {
                                    this.ptzcontrol.HideControl();
                                }
                            }
                            else
                            {
                                this.ptzcontrol.HideControl();
                            }
                        }
                    }
                    else
                    {
                        this.ptzcontrol.HideControl();
                    }
                }
                this.PanelControlPtz.Visible = false;
                this.idcamaraselected = 0;
            }
        }

        public void maximizarCamara(int idcamara)
        {
            foreach (Reproductor reproductor in this.lista_reproductores)
            {
                if (reproductor.idcamara == idcamara)
                {
                    reproductor.maximizeStream();
                    break;
                }
            }
            foreach (Secondary app in this.lista_pantallas_secundarias)
            {
                app.maximizeCamaraOrder(idcamara);
            }
        }

        public void IdentificarCelda(int idcamara)
        {
            foreach (Reproductor reproductor in this.lista_reproductores)
            {
                if (reproductor.idcamara == idcamara)
                {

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
                                        break;
                                    }
                                }
                                break;
                            }
                            break;
                        }
                    }
                    break;
                }
                else
                {
                    reproductor.pictureBox.BackColor = Color.Black;
                }
            }
            foreach (Secondary app in this.lista_pantallas_secundarias)
            {
                app.IdentificarCelda(idcamara);
            }
        }

        public void cerrarStreamsCamara(int idcamara)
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
            managerGrilla.removeAllCamaraConection(idcamara);
            Boolean camarastill = true;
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
            this.lista_celdas.FindAll(item => item.hasreproductor == false);
            foreach (Secondary secondary in this.lista_pantallas_secundarias)
            {
                secondary.closeStreamsOfCamara(idcamara);
            }
            this.PaintCelda(0, 0, this.displaypantalla);
        }

        public void movePtzPreset(int preset, int idcamara, int idcelda, string display)
        {
            if (display.Equals(this.displaypantalla))
            {
                foreach (Reproductor reproductor in this.lista_reproductores)
                {
                    if (reproductor.idcamara == idcamara && reproductor.idcelda == idcelda)
                    {
                        reproductor.ptzMovePreset(preset);
                        break;
                    }
                }
            }
            else
            {
                foreach (Secondary app in this.lista_pantallas_secundarias)
                {
                    if (app.displaypantalla.Equals(display))
                    {
                        app.ptzMovePreset(preset, idcamara, idcelda);
                        break;
                    }
                }
            }
        }

        public void movePresetFromMain()
        {
            foreach (Celda celda in this.lista_celdas)
            {
                if (celda.selected == 1)
                {
                    foreach (Reproductor reproductor in this.lista_reproductores)
                    {
                        if (reproductor.idcelda == celda.id)
                        {
                            int preset = 0;//obtener numero preset desde combobox
                            reproductor.ptzMovePreset(preset);
                            break;
                        }
                    }
                }
            }
        }

        public void habilitarButton()
        {
            foreach (PantallaActiva pantalla in this.lista_pantallas_active)
            {
                if (pantalla.selected)
                {
                    if (!pantalla.primaria)
                    {
                        this.button21.Enabled = true;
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
                    break;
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
                    break;
                }
            }
        }

        void InterfaceCentro.updateDataCentro(Centro centro)
        {
            //actualizar interface con datos de centro
            centroData = managerCentro.getCentro();
            lblNombreCentro.Text = centroData.nombre;
            RecargaLogo();
            foreach (Secondary secondary in lista_pantallas_secundarias)
            {
                secondary.RecargaLogo();
            }
        }

        private void updateTablaDispositivos()
        {
            //dispositivos en red
            this.pnlDispo.Controls.Clear();
            lista_dispositivos.Clear();
            lista_dispositivos = managerDispositivos.getDispositivos();
            lista_camaracategoria.Clear();
            foreach (Dispositivo dispositivo in lista_dispositivos)
            {
                dispositivo.Listener = this;
                this.pnlDispo.Controls.Add(dispositivo.background);
            }
            //estado camaras dashboard
            this.tabla_estado_camaras.Controls.Clear();
            tabla_estado_camaras.Rows.Clear();

            foreach (Camara camara in this.lista_camaras)
            {
                string nombrelinea = "Sin linea";
                string nombrejaula = "Sin jaula";
                int countertransmisiones = 0;
                foreach (ConexionCamaraLineaJaula conexion in this.lista_conexion_camara_linea_jaula)
                {
                    if (conexion.idcamara == camara.id)
                    {
                        foreach (Linea linea in this.lista_lineas)
                        {
                            if (linea.id == conexion.idlinea)
                            {
                                nombrelinea = linea.nombre;
                                break;
                            }
                        }
                        foreach (Jaula jaula in this.lista_jaulas)
                        {
                            if (camara.idjaula == jaula.id)
                            {
                                nombrejaula = jaula.nombre;
                                break;
                            }
                        }
                    }
                }
                foreach (Reproductor reproductor in this.lista_reproductores)
                {
                    if (reproductor.idcamara == camara.id)
                    {
                        countertransmisiones++;
                    }
                }
                foreach (Secondary secondary in this.lista_pantallas_secundarias)
                {
                    int[] streams = secondary.getStreamsSecondary(camara.id);
                    countertransmisiones += streams[0];
                }
                string tipo = "PTZ";
                if (camara.tipo != 1)
                {
                    tipo = "Normal";
                }
                this.tabla_estado_camaras.Rows.Add(camara.id, camara.nombre, tipo, nombrelinea, nombrejaula, countertransmisiones, "Identificar", "Maximimizar", "Cerrar");
            }
        }

        private async void loadInterfazNVR()
        {
            try
            {
                this.tabListaNVR.TabPages.Clear();
                this.tabListaNVR.EnableDoubleBuferring();
                lista_canales_nvr.Clear();
                int i = 0;
                int numcanalesnvr = 0;
                int numeronvr = lista_loginnvr.Count;
                int n = 0;
                string imagePath = Path.Combine(Application.StartupPath, "images\\icons\\icons8-password-reset-90 (1).png");
                foreach (LoginNvr nvr in this.lista_loginnvr)
                {
                    //nvr.updateEstadoCanales();
                    n++;
                    //int ping = PingHost(nvr.DVRIPAddress);
                    var ipAddress = nvr.DVRIPAddress;
                    var timeout = 200; // 3 segundos
                    var (success, pingTime) = await PingTimeAsync(ipAddress, timeout);
                    if (success)
                    {
                        Console.WriteLine($"El tiempo de respuesta del equipo {ipAddress} es {pingTime} ms.");
                        tabListaNVR.Visible = true;
                        //loadcanalesNVR(nvr.idnvr, nvr.DVRUserName, nvr.DVRPassword, nvr.DVRIPAddress);
                        //busco datos del NVR
                        Nvr datanvr = lista_nvr.Find(x => x.id == nvr.idnvr);
                        if (datanvr != null)
                        {
                            numcanalesnvr = datanvr.canales;
                        }
                        TabPage tab = new TabPage(i.ToString());
                        tab.Text = nvr.nombre;
                        tab.Visible = true;
                        tab.BackColor = Color.FromArgb(32, 32, 32);
                        tab.Padding = new Padding(5);
                        tab.AutoScroll = true;
                        tab.EnableDoubleBuferring();
                        var grid = new Guna2DataGridView();
                        grid.Dock = DockStyle.Fill;
                        grid.AutoGenerateColumns = false;
                        grid.BackgroundColor = Color.FromArgb(32, 32, 32);
                        grid.GridColor = Color.FromArgb(32, 32, 32);
                        grid.Theme = Guna.UI2.WinForms.Enums.DataGridViewPresetThemes.Dark;
                        grid.EnableDoubleBuferring();
                        Panel panel = new Panel();
                        panel.Dock = DockStyle.Top;
                        panel.Height = 85;
                        panel.BackColor = Color.FromArgb(0, 113, 197);
                        panel.Padding = new Padding(5);
                        tab.Controls.Add(grid);
                        tab.Controls.Add(panel);
                        //boton rfresh lista
                        Guna2ImageButton btn = new Guna2ImageButton();
                        btn.MouseUp += Btn_MouseUp;
                        btn.Image = Image.FromFile(imagePath);
                        btn.HoverState.Image = Image.FromFile(imagePath);
                        btn.ImageSize = new Size(40, 40);
                        btn.HoverState.ImageSize = new Size(42, 42);
                        btn.PressedState.ImageSize = new Size(40, 40);
                        btn.Dock = DockStyle.Left;
                        Label label = new Label();
                        label.Text = "Listado de canales";
                        label.ForeColor = Color.White;
                        label.Dock = DockStyle.Top;
                        label.AutoSize = false;
                        label.TextAlign = ContentAlignment.MiddleCenter;
                        panel.Controls.Add(btn);
                        panel.Controls.Add(label);
                        // Configurar las columnas
                        var idColumn = new DataGridViewTextBoxColumn();
                        idColumn.DataPropertyName = "IdNVR";
                        idColumn.Visible = false;
                        grid.Columns.Add(idColumn);

                        var camaraColumn = new DataGridViewTextBoxColumn();
                        camaraColumn.DataPropertyName = "Camara";
                        camaraColumn.HeaderText = "Cámara";
                        grid.Columns.Add(camaraColumn);

                        var canalColumn = new DataGridViewTextBoxColumn();
                        canalColumn.DataPropertyName = "Canal";
                        canalColumn.HeaderText = "Canal";
                        grid.Columns.Add(canalColumn);

                        var streamColumn = new DataGridViewTextBoxColumn();
                        streamColumn.DataPropertyName = "Stream";
                        streamColumn.HeaderText = "Stream";
                        grid.Columns.Add(streamColumn);

                        var estadoColumn = new DataGridViewTextBoxColumn();
                        estadoColumn.DataPropertyName = "Estado";
                        estadoColumn.HeaderText = "Estado";
                        grid.Columns.Add(estadoColumn);

                        var codificacionColumn = new DataGridViewTextBoxColumn();
                        codificacionColumn.DataPropertyName = "Codificacion";
                        codificacionColumn.HeaderText = "Codificación";
                        grid.Columns.Add(codificacionColumn);

                        var resolucionColumn = new DataGridViewTextBoxColumn();
                        resolucionColumn.DataPropertyName = "Resolucion";
                        resolucionColumn.HeaderText = "Resolución";
                        grid.Columns.Add(resolucionColumn);

                        var tasaMaximaColumn = new DataGridViewTextBoxColumn();
                        tasaMaximaColumn.DataPropertyName = "TasaMaxima";
                        tasaMaximaColumn.HeaderText = "Tasa máxima";
                        grid.Columns.Add(tasaMaximaColumn);

                        var videoColumn = new DataGridViewTextBoxColumn();
                        videoColumn.DataPropertyName = "Video";
                        videoColumn.HeaderText = "Video";
                        grid.Columns.Add(videoColumn);

                        var fpsColumn = new DataGridViewTextBoxColumn();
                        fpsColumn.DataPropertyName = "FPS";
                        fpsColumn.HeaderText = "FPS";
                        grid.Columns.Add(fpsColumn);

                        int x = 1;
                        int y = 0;

                        while (x <= numcanalesnvr)
                        {
                            int c = 0;
                            while (c < lista_canales_nvr.Count)
                            {
                                Camara camara = lista_camaras.Find(c => c.idnvr == nvr.idnvr && c.canal == x);
                                if (lista_canales_nvr[c].idnvr == nvr.idnvr && lista_canales_nvr[c].canal == x)
                                {
                                    if (camara != null)
                                    {
                                        grid.Rows.Add(lista_canales_nvr[c].idnvr, camara.nombre, lista_canales_nvr[c].canal, lista_canales_nvr[c].nombre, lista_canales_nvr[c].estado, lista_canales_nvr[c].codec, lista_canales_nvr[c].resolucion, lista_canales_nvr[c].tasamax, lista_canales_nvr[c].videoenabled, lista_canales_nvr[c].fpsmax);
                                    }
                                    else
                                    {
                                        grid.Rows.Add(lista_canales_nvr[c].idnvr, "LIBRE", lista_canales_nvr[c].canal, lista_canales_nvr[c].nombre, lista_canales_nvr[c].estado, lista_canales_nvr[c].codec, lista_canales_nvr[c].resolucion, lista_canales_nvr[c].tasamax, lista_canales_nvr[c].videoenabled, lista_canales_nvr[c].fpsmax);
                                    }
                                    y++;
                                    c++;
                                }
                                else
                                {
                                    if (camara != null)
                                    {
                                        grid.Rows.Add(lista_canales_nvr[c].idnvr, camara.nombre, x, "", "OFFLINE", "", "", "", "", "");
                                    }
                                    else
                                    {
                                        grid.Rows.Add(lista_canales_nvr[c].idnvr, "SIN CAM", x, "", "", "", "", "", "", "");
                                    }
                                    if (x != lista_canales_nvr[c].canal) { y = 2; } else { y = 2; c++; }
                                }
                                if (y == 2)
                                {
                                    x++;
                                    y = 0;
                                }
                                if (x >= numcanalesnvr)
                                {
                                    break;
                                }
                            }
                        }
                        tabListaNVR.TabPages.Add(tab);
                        tabListaNVR.TabPages[i].AutoScroll = true;
                        i++;
                    }
                    else
                    {
                        Console.WriteLine($"El equipo {nvr.DVRIPAddress} no responde.");
                        if (n == numeronvr)
                        {
                            tabListaNVR.Visible = false;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
        }

        private void Btn_MouseUp(object sender, MouseEventArgs e)
        {
            //loadInterfazNVR();
        }

        private void loadInterfazNVR2()
        {
            try
            {
                tabListaNVR.TabPages.Clear();
                lista_nvrtab.Clear();
                lista_canalesnvr.Clear();
                int i = 0;
                foreach (LoginNvr nvr in this.lista_loginnvr)
                {
                    nvr.updateEstadoCanales();
                    TabPage tab = new TabPage(i.ToString());
                    tab.Text = nvr.nombre;
                    tab.Visible = true;
                    tab.BackColor = Color.FromArgb(32, 32, 32);
                    tab.Padding = new Padding(5);
                    tab.AutoScroll = true;
                    lista_nvrtab.Add(tab);
                    foreach (Canal canal in nvr.lista_canales)
                    {
                        if (canal.idnvr == nvr.idnvr)
                        {
                            PanelCanalesNVR innercanal = new PanelCanalesNVR();
                            innercanal.Dock = DockStyle.Fill;
                            innercanal.idnvr = nvr.idnvr; ;
                            innercanal.numero = canal.numero;
                            this.lista_canalesnvr.Add(innercanal);
                            Panel panel = new Panel();
                            panel.Dock = DockStyle.Top;
                            panel.Controls.Add(innercanal);
                            panel.Height = 45;
                            tab.Controls.Add(panel);
                        }
                    }
                    tabListaNVR.TabPages.Add(tab);
                    tabListaNVR.TabPages[i].AutoScroll = true;
                    i++;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
        }

        //public void loadcanalesNVR(int idnvr, string user, string pass, string ips)
        //{
        //    string username = user;
        //    string password = pass;
        //    string ip = ips; // Cambiar por la dirección IP de tu NVR Hikvision
        //    string uri = $"http://{ip}/ISAPI/Streaming/channels";
        //    int idCanal = 0;
        //    string Channel = "";
        //    bool status = false;
        //    string Codec = "";
        //    string resolucion = "";
        //    string tasaMax = "";
        //    bool videoenabled = false;
        //    int x = 0;
        //    bool recorrer = false;
        //    int fpsMax = 0;
        //    string responseString = "";
        //    try
        //    {
        //        HttpWebRequest request = (HttpWebRequest)WebRequest.Create(uri);
        //        request.Method = "GET";
        //        request.Headers.Add("Authorization", $"Basic {Convert.ToBase64String(Encoding.Default.GetBytes($"{username}:{password}"))}");

        //        // Envío de la solicitud y obtención de la respuesta
        //        HttpWebResponse response = (HttpWebResponse)request.GetResponse();

        //        // Lectura de la respuesta
        //        Stream stream = response.GetResponseStream();
        //        StreamReader reader = new StreamReader(stream);
        //        responseString = reader.ReadToEnd();

        //        // Cierre de la conexión
        //        reader.Close();
        //        stream.Close();
        //        response.Close();

        //        // Creamos un objeto XmlDocument y lo cargamos con la respuesta
        //        XmlDocument xmlDoc = new XmlDocument();
        //        xmlDoc.LoadXml(responseString);
        //        try
        //        {
        //            foreach (XmlNode node in xmlDoc.DocumentElement.ChildNodes)
        //            {
        //                //GetNodesValues(node);
        //                if (node.HasChildNodes)
        //                {
        //                    foreach (XmlNode childNode in node.ChildNodes)
        //                    {
        //                        if (childNode.Name == "id")
        //                        {
        //                            if (childNode.InnerText != "")
        //                            {
        //                                string ultimosDos = childNode.InnerText.Substring(childNode.InnerText.Length - 2);
        //                                if (ultimosDos != "04")
        //                                {
        //                                    recorrer = true;
        //                                    if (childNode.InnerText.Length <= 3)
        //                                    {
        //                                        string ch = childNode.InnerText.Substring(0, 1);
        //                                        idCanal = Convert.ToInt32(ch);
        //                                    }
        //                                    else
        //                                    {
        //                                        string ch = childNode.InnerText.Substring(0, 2);
        //                                        idCanal = Convert.ToInt32(ch);
        //                                    }
        //                                    x++;
        //                                }
        //                                else
        //                                {
        //                                    recorrer = false;
        //                                }
        //                            }
        //                        }
        //                        if (recorrer)
        //                        {
        //                            if (childNode.Name == "channelName")
        //                            {
        //                                if (childNode.InnerText != "")
        //                                {
        //                                    string ultimosDos = childNode.InnerText.Substring(childNode.InnerText.Length - 2);
        //                                    if (ultimosDos == "01")
        //                                    {
        //                                        Channel = "MainStream";
        //                                    }
        //                                    else
        //                                    {
        //                                        Channel = "SubStream";
        //                                    }

        //                                    x++;
        //                                }
        //                            }
        //                            if (childNode.Name == "enabled")
        //                            {
        //                                if (childNode.InnerText != "")
        //                                {
        //                                    status = Convert.ToBoolean(childNode.InnerText);
        //                                    x++;
        //                                }
        //                            }
        //                            if (childNode.Name == "Video")
        //                            {
        //                                if (childNode.HasChildNodes)
        //                                {
        //                                    foreach (XmlNode childNode2 in childNode.ChildNodes)
        //                                    {
        //                                        if (childNode2.Name == "enabled")
        //                                        {
        //                                            if (childNode2.InnerText != "")
        //                                            {
        //                                                videoenabled = Convert.ToBoolean(childNode2.InnerText);
        //                                                x++;
        //                                            }
        //                                        }
        //                                        if (childNode2.Name == "videoCodecType")
        //                                        {
        //                                            if (childNode2.InnerText != "")
        //                                            {
        //                                                Codec = childNode2.InnerText;
        //                                                x++;
        //                                            }
        //                                        }
        //                                        if (childNode2.Name == "videoResolutionHeight")
        //                                        {
        //                                            if (childNode2.InnerText != "")
        //                                            {
        //                                                resolucion = childNode2.InnerText;
        //                                                x++;
        //                                            }
        //                                        }
        //                                        if (childNode2.Name == "vbrUpperCap")
        //                                        {
        //                                            if (childNode2.InnerText != "")
        //                                            {
        //                                                tasaMax = childNode2.InnerText;
        //                                                x++;
        //                                            }
        //                                        }
        //                                        if (childNode2.Name == "maxFrameRate")
        //                                        {
        //                                            if (childNode2.InnerText != "")
        //                                            {
        //                                                if (childNode2.InnerText == "0")
        //                                                {
        //                                                    fpsMax = Convert.ToInt32(3000) / 100;
        //                                                }
        //                                                else
        //                                                {
        //                                                    fpsMax = Convert.ToInt32(childNode2.InnerText) / 100;
        //                                                }
        //                                                x++;
        //                                            }
        //                                        }
        //                                    }
        //                                }
        //                            }
        //                        }
        //                    }
        //                    if (x == 8)
        //                    {
        //                        lista_canales_nvr.Add(new CanalesNVR
        //                        {
        //                            idnvr = idnvr,
        //                            canal = idCanal,
        //                            nombre = Channel,
        //                            estado = status,
        //                            codec = Codec,
        //                            resolucion = resolucion,
        //                            tasamax = tasaMax,
        //                            videoenabled = videoenabled,
        //                            fpsmax = fpsMax
        //                        });
        //                        idCanal = 0;
        //                        Channel = "";
        //                        status = false;
        //                        Codec = "";
        //                        resolucion = "";
        //                        tasaMax = "";
        //                        videoenabled = false;
        //                        fpsMax = 0;
        //                        x = 0;
        //                    }
        //                }
        //            }
        //        }
        //        catch (Exception ex)
        //        {
        //            Console.WriteLine("Error Canales NVR " + ex.Message);
        //        }
        //    }
        //    catch (WebException ex)
        //    {
        //        responseString = $"Error al consultar el estado del NVR: {ex.Message}";

        //    }
        //    catch (Exception ex)
        //    {
        //        responseString = $"Error: {ex.Message}";
        //    }
        //}

        private void loadNvrs()
        {
            foreach (Nvr n in this.lista_nvr)
            {
                Boolean nvrfound = false;
                foreach (LoginNvr lnvr in this.lista_loginnvr)
                {
                    if (n.id == lnvr.idnvr)
                    {
                        nvrfound = true;
                    }
                }
                if (!nvrfound)
                {
                    LoginNvr loginnvr = new LoginNvr
                    {
                        idnvr = n.id,
                        DVRIPAddress = n.ip,
                        DVRUserName = n.usuario,
                        DVRPassword = n.password,
                        nombre = n.nombre
                    };
                    lista_loginnvr.Add(loginnvr);
                }
            }
        }
        private void inicializarbtn()
        {
            try
            {
                //home            
                guna2ImageButton1.Checked = false;
                lblHome.Text = "Dashboard";
                lblHome.Location = new Point(bHome.Width / 2 - lblHome.Width / 2, 74);
                bHome.FillColor = Color.FromArgb(32, 32, 32);
                lblHome.BackColor = Color.FromArgb(32, 32, 32);
                pnlLatHome.BackColor = Color.FromArgb(32, 32, 32);

                //equipos
                lblEquipos.Text = "Live View";
                lblEquipos.Location = new Point(guna2ImageButton2.Width / 2 - lblEquipos.Width / 2, 74);
                lblEquipos.BackColor = Color.Transparent;
                guna2ImageButton2.Checked = false;

                //manager
                lblManager.Text = "Manager";
                lblManager.Location = new Point(guna2ImageButton3.Width / 2 - lblManager.Width / 2, 74);
                lblManager.BackColor = Color.Transparent;
                guna2ImageButton3.Checked = false;

                //ayuda
                lblAyuda.Text = "Soporte";
                lblAyuda.Location = new Point(guna2ImageButton4.Width / 2 - lblAyuda.Width / 2, 74);
                lblAyuda.BackColor = Color.Transparent;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error inicializarbtn():" + ex.Message);
                setDataConsola("Error inicializarbtn():" + ex.Message);
            }
        }

        private void cambiarimagesmarcas()
        {
            try
            {
                if (nombreprocesador.Contains("Intel"))
                {
                    picMarcaCPU.Image.Dispose();
                    string imagePath = Path.Combine(Application.StartupPath, "images\\icons\\intel.png");
                    picMarcaCPU.Image = Image.FromFile(imagePath);
                }
                else
                {
                    picMarcaCPU.Image.Dispose();
                    string imagePath = Path.Combine(Application.StartupPath, "images\\icons\\icons8-amd-96.png");
                    picMarcaCPU.Image = Image.FromFile(imagePath);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error cambiarimagesmarcas: " + ex.Message);
            }
        }

        private void checkHome()
        {
            try
            {
                bHome.FillColor = Color.FromArgb(48, 48, 48);
                lblHome.Visible = false;
                pnlLatHome.FillColor = Color.FromArgb(0, 113, 197);
                pnlLatHome.Size = new Size(7, 45);
                pnlLatHome.BackColor = Color.FromArgb(45, 45, 45);
                pnlLatHome.Location = new Point(0, guna2ImageButton1.Height / 2 - pnlLatHome.Height / 2);
                guna2ImageButton1.Checked = true;
                guna2ImageButton2.Checked = false;
                guna2ImageButton3.Checked = false;
                menuseleccionado = 1;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error checkHome(): " + ex.Message);
            }
        }

        private void uncheckHome()
        {
            try
            {
                bHome.FillColor = Color.FromArgb(32, 32, 32);
                lblHome.Visible = true;
                lblHome.BackColor = Color.FromArgb(32, 32, 32);
                pnlLatHome.BackColor = Color.FromArgb(32, 32, 32);
                pnlLatHome.FillColor = Color.FromArgb(32, 32, 32);
                pnlLatHome.Location = new Point(0, guna2ImageButton1.Height / 2 - pnlLatHome.Height / 2);
                guna2ImageButton1.Checked = false;
                guna2ImageButton2.Checked = false;
                guna2ImageButton3.Checked = false;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error uncheckHome(): " + ex.Message);
            }
        }

        private void checkView()
        {
            try
            {
                bEquipos.FillColor = Color.FromArgb(48, 48, 48);
                lblEquipos.Visible = false;
                pnlLatEquipos.FillColor = Color.FromArgb(0, 113, 197);
                pnlLatEquipos.Size = new Size(7, 45);
                pnlLatEquipos.BackColor = Color.FromArgb(45, 45, 45);
                pnlLatEquipos.Location = new Point(0, guna2ImageButton2.Height / 2 - pnlLatEquipos.Height / 2);
                guna2ImageButton1.Checked = false;
                guna2ImageButton2.Checked = true;
                guna2ImageButton3.Checked = false;
                menuseleccionado = 2;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error checkView(): " + ex.Message);
            }
        }

        private void uncheckView()
        {
            try
            {
                bEquipos.FillColor = Color.FromArgb(32, 32, 32);
                lblEquipos.Visible = true;
                lblEquipos.BackColor = Color.FromArgb(32, 32, 32);
                pnlLatEquipos.BackColor = Color.FromArgb(32, 32, 32);
                pnlLatEquipos.FillColor = Color.FromArgb(32, 32, 32);
                pnlLatEquipos.Location = new Point(0, guna2ImageButton2.Height / 2 - pnlLatEquipos.Height / 2);
                guna2ImageButton1.Checked = false;
                guna2ImageButton2.Checked = false;
                guna2ImageButton3.Checked = false;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error uncheckView(): " + ex.Message);
            }
        }

        private void checkManager()
        {
            try
            {
                bManager.FillColor = Color.FromArgb(48, 48, 48);
                lblManager.Visible = false;
                pnlLatManager.FillColor = Color.FromArgb(0, 113, 197);
                pnlLatManager.Size = new Size(7, 45);
                pnlLatManager.BackColor = Color.FromArgb(45, 45, 45);
                pnlLatManager.Location = new Point(0, guna2ImageButton3.Height / 2 - pnlLatManager.Height / 2);
                guna2ImageButton1.Checked = false;
                guna2ImageButton2.Checked = false;
                guna2ImageButton3.Checked = true;
                menuseleccionado = 3;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error checkManager(): " + ex.Message);
            }
        }

        private void uncheckManager()
        {
            try
            {
                bManager.FillColor = Color.FromArgb(32, 32, 32);
                lblManager.Visible = true;
                lblManager.BackColor = Color.FromArgb(32, 32, 32);
                pnlLatManager.BackColor = Color.FromArgb(32, 32, 32);
                pnlLatManager.FillColor = Color.FromArgb(32, 32, 32);
                pnlLatManager.Location = new Point(0, guna2ImageButton3.Height / 2 - pnlLatManager.Height / 2);
                guna2ImageButton1.Checked = false;
                guna2ImageButton2.Checked = false;
                guna2ImageButton3.Checked = false;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error uncheckManager(): " + ex.Message);
            }
        }

        private void checkAyuda()
        {
            try
            {
                bAyuda.FillColor = Color.FromArgb(48, 48, 48);
                lblAyuda.Visible = false;
                pnlLatAyuda.FillColor = Color.FromArgb(0, 113, 197);
                pnlLatAyuda.Size = new Size(7, 45);
                pnlLatAyuda.BackColor = Color.FromArgb(45, 45, 45);
                pnlLatAyuda.Location = new Point(0, guna2ImageButton4.Height / 2 - pnlLatAyuda.Height / 2);
                guna2ImageButton4.Checked = true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error checkAyuda(): " + ex.Message);
            }
        }

        private void uncheckAyuda()
        {
            try
            {
                bAyuda.FillColor = Color.FromArgb(32, 32, 32);
                lblAyuda.Visible = true;
                lblAyuda.BackColor = Color.FromArgb(32, 32, 32);
                pnlLatAyuda.BackColor = Color.FromArgb(32, 32, 32);
                pnlLatAyuda.FillColor = Color.FromArgb(32, 32, 32);
                pnlLatAyuda.Location = new Point(0, guna2ImageButton4.Height / 2 - pnlLatAyuda.Height / 2);
                guna2ImageButton4.Checked = false;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error checkHome(): " + ex.Message);
            }
        }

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

        private void enviarMail()
        {
            cmbCaso.BorderColor = Color.FromArgb(29, 110, 57);
            txtEmail.BorderColor = Color.FromArgb(29, 110, 57);
            txtnombre.BorderColor = Color.FromArgb(29, 110, 57);
            txtFono.BorderColor = Color.FromArgb(29, 110, 57);
            txtMsj.BorderColor = Color.FromArgb(29, 110, 57);

            string caso = cmbCaso.Text.Trim();
            string email = txtEmail.Text.Trim();
            string nombre = txtnombre.Text.Trim();
            string fono = txtFono.Text.Trim();
            string msj = txtMsj.Text.Trim();

            string mensaje = "<h4>Se ha enviado un mensaje desde la estación de trabajo del centro:" + centro + "</h4>";
            mensaje += "<br><b> Usuario: " + nombre + "</b>";
            mensaje += "<br><b> Email: " + email + " </b>";
            mensaje += "<br><b> Fono: " + fono + " </b>";

            mensaje += "<br><br><br>" + msj;
            mensaje += "<br><br><br> <b>Realizar contacto a la brevedad</b>";

            try
            {
                Mail oMail = new Mail(email, "soporte@omnifish.cl, jbarrientos@omnifish.cl", mensaje, caso, null);
                //y enviamos
                if (oMail.enviaMail())
                {
                    mensajespopupok("Gracias por contactarnos", "Mensaje Enviado");
                    // Console.Write("se envio el correo");
                    Console.WriteLine("Corero enviado enviarMail");
                    resetcajas();
                }
                else
                {
                    //  Console.Write("no se envio el correo: " + oMail.error);
                    mensajespopuperror("error en el envío", "Vuelva a intentarlo mas tarde");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error enviarMail(): " + ex.Message);
                Console.WriteLine("Error enviarMail(): " + ex.Message);
            }
        }

        private void resetcajas()
        {
            try
            {
                //reestabler bordesd e cajas de texto
                cmbCaso.BorderColor = Color.FromArgb(48, 48, 48);
                txtEmail.BorderColor = Color.FromArgb(48, 48, 48);
                txtnombre.BorderColor = Color.FromArgb(48, 48, 48);
                txtFono.BorderColor = Color.FromArgb(48, 48, 48);
                txtMsj.BorderColor = Color.FromArgb(48, 48, 48);
                cmbCaso.SelectedIndex = -1;
                txtEmail.Text = null;
                txtnombre.Text = null;
                txtFono.Text = null;
                txtMsj.Text = null;
                btnEnviar.Enabled = true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error resetcajas(): " + ex.Message);
            }
        }

        //msj de error
        private void mensajespopuperror(string txt, string titulo)
        {
            Guna2MessageDialog guna = new Guna2MessageDialog();
            guna.Buttons = MessageDialogButtons.OK;
            guna.Icon = MessageDialogIcon.Error;
            guna.Text = txt;
            guna.Caption = titulo;
            guna.Style = MessageDialogStyle.Dark;
            guna.Parent = this;

        }

        //mensaje de confirmacion
        private void mensajespopupok(string txt, string titulo)
        {
            Guna2MessageDialog guna = new Guna2MessageDialog();
            guna.Buttons = MessageDialogButtons.OK;
            guna.Icon = MessageDialogIcon.Information;
            guna.Text = txt;
            guna.Caption = titulo;
            guna.Style = MessageDialogStyle.Dark;
            guna.Parent = this;
            if (guna.Show() == DialogResult.OK)
            {
                resetcajas();
                this.panelAyuda.Visible = false;
            }
        }

        //ACCCIONES
        //btn Home
        private void guna2ImageButton1_MouseHover(object sender, EventArgs e)
        {
            if (guna2ImageButton1.Checked == false)
            {
                bHome.FillColor = Color.FromArgb(48, 48, 48);
                lblHome.BackColor = Color.FromArgb(48, 48, 48);
            }
            else
            {
                bHome.FillColor = Color.FromArgb(29, 29, 29);
            }
        }

        //btn Home
        private void guna2ImageButton1_MouseLeave(object sender, EventArgs e)
        {
            if (guna2ImageButton1.Checked == false)
            {
                bHome.FillColor = Color.FromArgb(32, 32, 32);
                lblHome.BackColor = Color.FromArgb(32, 32, 32);
                pnlLatHome.BackColor = Color.FromArgb(32, 32, 32);
            }
            else
            {
                bHome.FillColor = Color.FromArgb(48, 48, 48);
            }
        }

        //btn Home
        private void guna2ImageButton1_MouseUp(object sender, MouseEventArgs e)
        {
            uncheckView();
            uncheckManager();
            checkHome();
            mainTab.SelectTab(0);
            btnLiveViewButton.Visible = true;
            btnFullScreen.Visible = false;
            btnSemiFull.Visible = false;
            btnRefreshStream.Visible = false;
            btnCloseStream.Visible = false;
            this.guna2TileButton5.Visible = false;
            btnPanelView.Visible = false;
            this.maxgrillapanel.Visible = false;
            this.maxgrillapanelvisible = false;
            //this.sidebar.Visible = false;
            this.tableLayoutPanel1.Controls.Add(this.grilla, 1, 0);
        }

        //btn Equipos
        private void guna2ImageButton2_MouseHover(object sender, EventArgs e)
        {
            if (guna2ImageButton2.Checked == false)
            {
                bEquipos.FillColor = Color.FromArgb(48, 48, 48);
                lblEquipos.BackColor = Color.FromArgb(48, 48, 48);
            }
            else
            {
                bEquipos.FillColor = Color.FromArgb(29, 29, 29);
            }
        }

        //btn Equipos
        private void guna2ImageButton2_MouseLeave(object sender, EventArgs e)
        {
            if (guna2ImageButton2.Checked == false)
            {
                bEquipos.FillColor = Color.FromArgb(32, 32, 32);
                lblEquipos.BackColor = Color.FromArgb(32, 32, 32);
                pnlLatEquipos.BackColor = Color.FromArgb(32, 32, 32);
            }
            else
            {
                bEquipos.FillColor = Color.FromArgb(48, 48, 48);
            }
        }
        //btn Equipos
        private void guna2ImageButton2_MouseUp(object sender, MouseEventArgs e)
        {
            uncheckHome();
            uncheckManager();
            checkView();
            mainTab.SelectTab(1);
            btnFullScreen.Visible = true;
            btnPanelView.Visible = true;
            btnCloseStream.Visible = true;
            btnRefreshStream.Visible = true;
            btnSemiFull.Visible = true;
            //this.guna2TileButton5.Visible = true;
            //maxgrillapanel.Visible = true;
            //maxgrillapanel.Controls.Add(this.grilla);
            btnLiveViewButton.Visible = false;
        }

        //btn Manager
        private void guna2ImageButton3_MouseUp(object sender, MouseEventArgs e)
        {
            uncheckHome();
            uncheckView();
            checkManager();
            mainTab.SelectTab(2);
            btnLiveViewButton.Visible = true;
            btnFullScreen.Visible = false;
            btnCloseStream.Visible = false;
            btnRefreshStream.Visible = false;
            btnSemiFull.Visible = false;
            btnPanelView.Visible = false;
            this.guna2TileButton5.Visible = false;
            this.maxgrillapanel.Visible = false;
            this.maxgrillapanelvisible = false;
            this.sidebar.Visible = true;
            this.tableLayoutPanel1.Controls.Add(this.grilla, 1, 0);
        }

        //btn Manager
        private void guna2ImageButton3_MouseLeave(object sender, EventArgs e)
        {
            if (guna2ImageButton3.Checked == false)
            {
                bManager.FillColor = Color.FromArgb(32, 32, 32);
                lblManager.BackColor = Color.FromArgb(32, 32, 32);
                pnlLatManager.BackColor = Color.FromArgb(32, 32, 32);
            }
            else
            {
                bManager.FillColor = Color.FromArgb(48, 48, 48);
            }
        }

        //btn Manager
        private void guna2ImageButton3_MouseHover(object sender, EventArgs e)
        {
            if (guna2ImageButton3.Checked == false)
            {
                bManager.FillColor = Color.FromArgb(48, 48, 48);
                lblManager.BackColor = Color.FromArgb(48, 48, 48);
            }
            else
            {
                bManager.FillColor = Color.FromArgb(29, 29, 29);
            }
        }

        //boton soporte
        private void guna2ImageButton4_MouseUp(object sender, MouseEventArgs e)
        {
            if (panelAyuda.Visible)
            {
                panelAyuda.Visible = false;
                resetcajas();
                uncheckAyuda();
            }
            else
            {
                panelAyuda.Location = new Point(50, this.Height - panelAyuda.Height - guna2ImageButton4.Height + 70);
                panelAyuda.Visible = true;
                panelAyuda.BringToFront();
                checkAyuda();
            }
        }

        private void guna2ImageButton4_MouseLeave(object sender, EventArgs e)
        {
            if (guna2ImageButton4.Checked == false)
            {
                bAyuda.FillColor = Color.FromArgb(32, 32, 32);
                lblAyuda.BackColor = Color.FromArgb(32, 32, 32);
                pnlLatAyuda.BackColor = Color.FromArgb(32, 32, 32);
            }
            else
            {
                bAyuda.FillColor = Color.FromArgb(48, 48, 48);
            }
        }

        private void guna2ImageButton4_MouseHover(object sender, EventArgs e)
        {
            if (guna2ImageButton4.Checked == false)
            {
                bAyuda.FillColor = Color.FromArgb(48, 48, 48);
                lblAyuda.BackColor = Color.FromArgb(48, 48, 48);
            }
            else
            {
                bAyuda.FillColor = Color.FromArgb(29, 29, 29);
            }
        }

        //cerrar aplicacion desde icono x
        private void guna2ImageButton5_MouseUp(object sender, MouseEventArgs e)
        {
            Guna2MessageDialog guna = new Guna2MessageDialog();
            guna.Buttons = MessageDialogButtons.YesNo;
            guna.Icon = MessageDialogIcon.Question;
            guna.Text = "¿Desea Cerrar la Aplicación?";
            guna.Caption = "Confirmación";
            guna.Style = MessageDialogStyle.Dark;
            guna.Parent = this;
            if (guna.Show() == DialogResult.Yes)
            {
                this.systemRunning = false;
                CloseAllStreams();
                stopEvent.Set();
            }
        }

        private void pictureBox11_Click_1(object sender, EventArgs e)
        {
            panelAyuda.Visible = false;
            resetcajas();
            uncheckAyuda();
        }

        private void Link1_LinkClicked_1(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Process.Start("C:\\Program Files\\Google\\Chrome\\Application\\chrome.exe", "http://appfish.cl/omnivms/datasheet.pdf");
        }

        private void Link2_LinkClicked_1(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Process.Start("C:\\Program Files\\Google\\Chrome\\Application\\chrome.exe", "http://appfish.cl/omnivms/manual.pdf");
        }

        private void Link3_LinkClicked_1(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Process.Start("C:\\Program Files\\Google\\Chrome\\Application\\chrome.exe", "http://appfish.cl/omnivms/configuraciones.pdf");
        }

        private void guna2ImageButton7_MouseUp(object sender, MouseEventArgs e)
        {
            if (this.WindowState.Equals(FormWindowState.Maximized))
            {
                this.WindowState = FormWindowState.Normal;
            }
            else
            {
                this.WindowState = FormWindowState.Maximized;
                checkchangepantalla();
            }
        }

        private void checkchangepantalla()
        {
            //  Console.WriteLine("mouse down ended");
            Point locationscreen = checkBounds();
            Screen[] screens = Screen.AllScreens;
            string previousdisplay = this.displaypantalla;
            //verifica en que salida se posiciono al soltar el boton
            int posicionx = locationscreen.X + 3;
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
                    //Console.WriteLine("display window: " + screen.DeviceName);
                    newdisplay = screen.DeviceName;
                    newdisplay = newdisplay.Replace(@"\", "");
                    newdisplay = newdisplay.Replace(@".", "");
                    break;
                }
            }
            if (!previousdisplay.Equals(newdisplay))
            {
                UpdateDisplayConfiguration(newdisplay);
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

        private void guna2ImageButton6_MouseUp(object sender, MouseEventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void mousedownHeader(object sender, MouseEventArgs e)
        {
            checkchangepantalla();
        }

        private void UpdateDisplayConfiguration(string displayname)
        {
            //actualiza relacion grilla
            string actualdisplay = this.displaypantalla;
            Boolean checkscreen = this.managerPantallas.checkPantallaExists(displayname);
            if (checkscreen)
            {
                //bdd
                //si ya existe una pantalla con el display nuevo se actualiza al display anterior
                managerGrilla.updateConexionDisplayChanged(displayname, "temporal");
                //se actualizan las relaciones anteriores de las camaras con la pantalla
                managerCamaras.updateConexionCamaraCeldaDisplay(displayname, "temporal");
                //se actualiza la pantalla
                managerPantallas.updatePantallaDisplay(displayname, "temporal");
                //se actualizan las telemetrias
                managerTelemetria.updateDisplayTelemetria(displayname, "temporal");
                foreach (Secondary secondary in this.lista_pantallas_secundarias)
                {
                    if (secondary.displaypantalla.Equals(displayname))
                    {
                        secondary.displaypantalla = "temporal";
                        break;
                    }
                }
                //la conexion nueva
                managerGrilla.updateConexionDisplayChanged(actualdisplay, displayname);
                managerCamaras.updateConexionCamaraCeldaDisplay(actualdisplay, displayname);
                managerPantallas.updatePantallaDisplay(actualdisplay, displayname);
                managerTelemetria.updateDisplayTelemetria(actualdisplay, displayname);
                //se restaura la conexion temporal
                managerGrilla.updateConexionDisplayChanged("temporal", actualdisplay);
                managerCamaras.updateConexionCamaraCeldaDisplay("temporal", actualdisplay);
                managerPantallas.updatePantallaDisplay("temporal", actualdisplay);
                managerTelemetria.updateDisplayTelemetria("temporal", actualdisplay);
                foreach (Secondary secondary in this.lista_pantallas_secundarias)
                {
                    if (secondary.displaypantalla.Equals("temporal"))
                    {
                        secondary.displaypantalla = actualdisplay;
                        secondary.updateRelacionDisplay();
                        foreach (Screen screen in Screen.AllScreens)
                        {
                            try
                            {
                                string dm = screen.DeviceName;
                                dm = dm.Replace(@"\", "");
                                dm = dm.Replace(@".", "");
                                if (dm.Equals(secondary.displaypantalla))
                                {
                                    secondary.closeSecondaryScreenStreams();
                                    secondary.Dispose();
                                    lista_pantallas_secundarias.Remove(secondary);
                                    Secondary app = new Secondary(displaypantalla, 2, this, this, this);
                                    app.StartPosition = FormStartPosition.Manual;
                                    app.Location = new Point(screen.WorkingArea.X, screen.WorkingArea.Y);
                                    app.EnableDoubleBuferring();
                                    app.WindowState = FormWindowState.Maximized;
                                    app.ControlBox = false;
                                    app.Text = String.Empty;
                                    app.Show();
                                    this.lista_pantallas_secundarias.Add(app);
                                    break;
                                }
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine(ex.ToString());
                            }
                        }
                        break;
                    }
                }
            }
            else
            {
                managerGrilla.updateConexionDisplayChanged(actualdisplay, displayname);
                managerCamaras.updateConexionCamaraCeldaDisplay(actualdisplay, displayname);
                managerPantallas.updatePantallaDisplay(actualdisplay, displayname);
                managerTelemetria.updateDisplayTelemetria(actualdisplay, displayname);
            }
            this.displaypantalla = displayname;
            cargaPantallasReferencia();
        }

        private void executeCloseSesion()
        {
            this.ListenerSesion.Cerrarsesion();
        }
        private void GestionPantallas()
        {
            Screen[] screens = Screen.AllScreens;
            foreach (Pantalla pantalla in this.lista_pantallas_db)
            {
                if (pantalla.tipo == 2)
                {
                    if (pantalla.activa == 1)
                    {
                        Boolean pantallafound = false;
                        //inicia las pantallas que estan conectadas fisicamente
                        foreach (Screen screen in screens)
                        {
                            string displayname = screen.DeviceName;
                            displayname = displayname.Replace(@"\", "");
                            displayname = displayname.Replace(@".", "");
                            if (pantalla.displaypantalla.Equals(displayname))
                            {
                                pantallafound = true;
                                Secondary secondary = new Secondary(pantalla.displaypantalla, 2, this, this, this);
                                secondary.StartPosition = FormStartPosition.Manual;
                                secondary.Location = new Point(screen.WorkingArea.X, screen.WorkingArea.Y);
                                secondary.EnableDoubleBuferring();
                                secondary.WindowState = FormWindowState.Maximized;
                                secondary.ControlBox = false;
                                secondary.Text = String.Empty;
                                secondary.Show();
                                this.lista_pantallas_secundarias.Add(secondary);
                            }
                        }
                        if (!pantallafound)
                        {
                            managerPantallas.updateActiva(pantalla.displaypantalla, 0);
                            pantalla.activa = 0;

                        }
                    }
                }
            }
            foreach (Screen screem in screens)
            {
                string displayname = screem.DeviceName;
                displayname = displayname.Replace(@"\", "");
                displayname = displayname.Replace(@".", "");
                if (this.displaypantalla.Equals(displayname))
                {
                    this.ptzcontrol.StartPosition = FormStartPosition.Manual;
                    Point point = new Point(screem.WorkingArea.X, screem.WorkingArea.Y);
                    this.ptzcontrol.Location = point;
                }
            }
            cargaPantallasReferencia();
        }

        private void cargaPantallasReferencia()
        {
            try
            {
                lista_pantallas_db = managerPantallas.getPantallas();
                this.panel3.Controls.Clear();
                lista_pantallas_active.Clear();
                Screen[] lscreens = Screen.AllScreens;
                int limity = 0;
                int limitx = 0;
                int subdivide = 3 + (lscreens.Length / 2);
                //se obtiene la pantalla mas a la izquierda y arriba
                for (int i = 0; i < lscreens.Length; i++)
                {
                    Screen screen = lscreens[i];
                    int screeny = screen.Bounds.Y;
                    int screenx = screen.Bounds.X;
                    if (screeny < limity)
                    {
                        limity = screeny;
                    }
                    if (screenx < limitx)
                    {
                        limitx = screenx;
                    }
                }
                foreach (Screen screen in lscreens)
                {
                    try
                    {
                        int screeny = screen.Bounds.Y / subdivide;
                        int screenx = screen.Bounds.X / subdivide;
                        int posX = screenx + (limitx * -1) / subdivide;
                        int posY = screeny + (limity * -1) / subdivide;
                        int pWidth = screen.Bounds.Width / subdivide;
                        int pHeight = screen.Bounds.Height / subdivide;

                        PantallaActiva pantalla_ = new PantallaActiva(this);
                        pantalla_.pnlContenedor.Left = subdivide * 5;
                        pantalla_.pnlContenedor.Top = subdivide * 4;
                        pantalla_.pnlContenedor.SetBounds(posX, posY, pWidth, pHeight);

                        // pantalla_.pnlContenedor.Padding = new Padding(5);
                        //pantalla_.pnlContenedor.Margin = new Padding(5);
                        pantalla_.boundx = screen.Bounds.X;
                        pantalla_.boundy = screen.Bounds.Y;
                        string displayname = screen.DeviceName;
                        displayname = displayname.Replace(@"\", "");
                        displayname = displayname.Replace(@".", "");
                        pantalla_.displaypantalla = displayname;
                        foreach (Pantalla pantalla in lista_pantallas_db)
                        {
                            if (pantalla.displaypantalla.Equals(displayname))
                            {
                                if (pantalla.activa == 1)
                                {
                                    pantalla_.ejecucion = 1;
                                }
                                if (pantalla.tipo == 1)
                                {
                                    pantalla_.primaria = true;
                                }
                                else
                                {
                                    pantalla_.primaria = false;
                                }
                            }
                        }
                        pantalla_.width = screen.Bounds.Width;
                        pantalla_.height = screen.Bounds.Height;
                        pantalla_.buildLabel();
                        this.lista_pantallas_active.Add(pantalla_);
                        this.panel3.Controls.Add(lista_pantallas_active[^1].pnlContenedor);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Error en cargapantallasreferencia:  " + ex.Message);
                    }

                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error create pictures screen manager " + ex);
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
            try
            {
                this.comboBox2.DataSource = this.lista_grillas;
                this.comboBox2.DisplayMember = "nombre";
                int indice = 0;
                Grilla item = lista_grillas.Find(item => item.id == idgrilla);
                if (item != null)
                {
                    var nombre_grilla = item.nombre;
                    indice = comboBox2.FindStringExact(nombre_grilla);
                }
                if (indice >= 0)
                {
                    comboBox2.SelectedIndex = indice; // Establece el índice seleccionado del ComboBox al índice encontrado
                }
            }
            catch (Exception)
            {
                Console.WriteLine("no hay grillas");
            }
        }

        private void getInitialData()
        {
            this.lista_nvr = managerNVR.getNvrs();
            this.lista_camaras = managerCamaras.getCamaras();
            this.lista_grillas = managerGrilla.getGrillas();
            this.lista_celdas = managerGrilla.getCeldas();
            this.lista_conexion_camaracelda = managerCamaras.getConexionCamarasCelda();
            this.lista_conexion_pantallagrilla = managerGrilla.getConexionPantallaGrilla();
            this.lista_categorias = managerCategorias.getCategorias();
            this.lista_subcategorias = managerCategorias.getSubCategorias();
            this.lista_telemetria = managerTelemetria.getTelemetriasPantalla(this.displaypantalla);
            this.lista_grillas_embeded = managerGrilla.getGrillasEmbeded();
            this.lista_conexion_grillas_embeded = managerGrilla.getConexionGrillasEmbeded();
            this.lista_osd = this.managerOsd.getOsds();
            this.lista_pantallas_db = managerPantallas.getPantallas();
            this.lista_dispositivos = managerDispositivos.getDispositivos();
            this.centroData = managerCentro.getCentro();
            this.lista_lineas = managerAlimentacion.getLineas();
            this.lista_jaulas = managerAlimentacion.getJaulas();
            this.lista_selectoras = managerAlimentacion.getSelectoras();
            this.lista_conexion_camara_linea_jaula = managerAlimentacion.getConexionesCamaraLineaJaula();
            this.configuracionModbus = managerConfiguracion.getConfiguracionModbus();
            this.configuracion = this.managerConfiguracion.getConfiguracion();
        }

        private void configureGrilla()
        {
            this.grilla.Controls.Clear();
            this.grilla.RowStyles.Clear();
            this.grilla.ColumnStyles.Clear();
            this.grilla.BackColor = Color.FromArgb(5, 5, 5);
            foreach (ConexionPantallaGrilla conexion in this.lista_conexion_pantallagrilla)
            {
                if (!this.grillaentranteauxiliar)
                {
                    if (this.displaypantalla.Equals(conexion.displaypantalla))
                    {
                        idgrilla = conexion.idgrilla;
                    }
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
                    celda.listenerptz = this;
                    celda.panel.EnableDoubleBuferring();
                    celda.displaypantalla = this.displaypantalla;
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
                        celda.panel.BackColor = Color.FromArgb(5, 5, 5);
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

                                        //metodo donde se construye la subgrilla
                                        embededgrid.buildGrid();
                                        celda.panel.Controls.Add(embededgrid.grid);
                                        //se agregan celdas a la subgrilla
                                        foreach (Celda innercelda in this.lista_celdas)
                                        {
                                            if (innercelda.idgrilla == embededgrid.id)
                                            {
                                                innercelda.listener = this;
                                                innercelda.listenerptz = this;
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

        private void loadCamaras()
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
                                            Reproductor reproductor = new Reproductor(username, password, ip, col, row, camara.nombre, celda.id, camara.tipo, this, camara.id, celda.prioridad, 0, 0, this.displaypantalla, estadotelemetria, conexion.overlaylock, this, this, camara.transmisiontranscodificada);
                                            this.lista_reproductores.Add(reproductor);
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
                                                    Reproductor reproductor = new Reproductor(username, password, ip, col, row, camara.nombre, celda.id, camara.tipo, this, camara.id, celda.prioridad, camara.canal, nvr.id, this.displaypantalla, estadotelemetria, conexion.overlaylock, this, this, camara.transmisiontranscodificada);
                                                    this.lista_reproductores.Add(reproductor);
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
                                                                        Reproductor reproductor = new Reproductor(username, password, ip, col, row, camara.nombre, celda.id, camara.tipo, this, camara.id, celda.prioridad, 0, 0, this.displaypantalla, estadotelemetria, conexion.overlaylock, this, this, camara.transmisiontranscodificada);
                                                                        this.lista_reproductores.Add(reproductor);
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
                                                                                Reproductor reproductor = new Reproductor(username, password, ip, col, row, camara.nombre, celda.id, camara.tipo, this, camara.id, celda.prioridad, camara.canal, nvr.id, this.displaypantalla, estadotelemetria, conexion.overlaylock, this, this, camara.transmisiontranscodificada);
                                                                                this.lista_reproductores.Add(reproductor);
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
                                    if (conexion.displaypantalla == this.displaypantalla && conexion.idcelda == idoldcelda && conexion.idcamara == idcamara)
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

        private void treeView1_MouseEnter(object sender, EventArgs e)
        {
            foreach (Reproductor x in this.lista_reproductores)
            {
                x.hideControls();
            }
        }

        private void panel1_MouseEnter(object sender, EventArgs e)
        {
            foreach (Reproductor x in this.lista_reproductores)
            {
                x.hideControls();
            }
        }

        private void grilla_MouseEnter(object sender, EventArgs e)
        {
            foreach (Reproductor x in this.lista_reproductores)
            {
                x.hideControls();
            }
        }

        private void button20_Click(object sender, EventArgs e)
        {
            //this.Invoke((MethodInvoker)delegate { worker.RunWorkerAsync(); });
            cargaPantallasReferencia();
            this.button21.Text = "Seleccione Pantalla";
            this.button21.Enabled = false;
        }

        private void Main_FormClosed(object sender, FormClosedEventArgs e)
        {
            systemRunning = false;
            stopEvent.Set();
            CloseAllStreams();
        }

        private void button21_Click(object sender, EventArgs e)
        {
            gestionEstadoPantalla();
        }

        private void buttonCrearCamara_Click(object sender, EventArgs e)
        {
            if (!buttonCrearCamara.Checked)
            {
                this.pnlGridCamaras.Height = pnlGridCamaras.Height - 310;
                this.pnlMultiAccion.Visible = true;
                buttonCrearCamara.Checked = true;
                buttonCrearCamara.Enabled = false;

                NuevaCamara nuevaCamara = new NuevaCamara();
                nuevaCamara.listener = this; 
                this.pnlMultiAccion.Controls.Add(nuevaCamara);
            }
        }

        private void buttonCrearNvr_Click(object sender, EventArgs e)
        {
            if (!buttonCrearNvr.Checked)
            {
                this.pnlgridnvr.Height = pnlgridnvr.Height - 310;
                this.pnlMultiaccionNVR.Visible = true;
                buttonCrearNvr.Checked = true;
                buttonCrearNvr.Enabled = false;
                NuevoNVR nuevoNVR = new NuevoNVR();
                nuevoNVR.listener = this;
                this.pnlMultiaccionNVR.Controls.Add(nuevoNVR);
            }
        }

        private void loadCamarasCategoria()
        {
            dataGridView3.Rows.Clear();
            lista_categorias.Clear();
            lista_subcategorias.Clear();
            lista_camaras.Clear();
            lista_camaras = managerCamaras.getCamaras();
            lista_categorias = managerCategorias.getCategorias();
            lista_subcategorias = managerCategorias.getSubCategorias();
            if (!SwitchFiltroCam.Checked)
            {
                foreach (Camara camara in this.lista_camaras)
                {
                    string nombresubcat = "";
                    int idsubcat = 0;
                    bool existe = lista_subcategorias.Any(item => item.id == camara.idsubcategoria);
                    if (existe)
                    {
                        Subcategoria item = lista_subcategorias.Find(item => item.id == camara.idsubcategoria);
                        nombresubcat = item.nombre;
                        idsubcat = item.id;
                    }
                    this.dataGridView3.Rows.Add(camara.id, idsubcat, camara.nombre, nombresubcat, "Editar");
                }
            }
            else
            {
                if (cmbFiltroCategoriaCam.SelectedIndex >= 0 && cmbFiltroSubcatCam.SelectedIndex < 0)
                {
                    int catselec = ((Categoria)cmbFiltroCategoriaCam.SelectedItem).id;
                    foreach (Subcategoria subcat in lista_subcategorias)
                    {
                        if (catselec == subcat.idcategoria)
                        {
                            foreach (Camara camara in this.lista_camaras)
                            {
                                if (camara.idsubcategoria == subcat.id)
                                {
                                    this.dataGridView3.Rows.Add(camara.id, camara.idsubcategoria, camara.nombre, subcat.nombre, "Editar");
                                }
                            }
                        }
                    }
                }
                else if (cmbFiltroCategoriaCam.SelectedIndex >= 0 && cmbFiltroSubcatCam.SelectedIndex >= 0)
                {
                    int catselec = ((Categoria)cmbFiltroCategoriaCam.SelectedItem).id;
                    int subcatsel = ((Subcategoria)cmbFiltroSubcatCam.SelectedItem).id;
                    string nombresubcat = "";
                    foreach (Camara camara in this.lista_camaras)
                    {
                        bool existe = lista_subcategorias.Any(item => item.id == subcatsel);
                        if (existe)
                        {
                            Subcategoria item = lista_subcategorias.Find(item => item.id == subcatsel);
                            nombresubcat = item.nombre;
                        }
                        if (camara.idsubcategoria == subcatsel)
                        {
                            this.dataGridView3.Rows.Add(camara.id, camara.idsubcategoria, camara.nombre, nombresubcat, "Editar");
                        }
                    }
                }
            }
        }

        private void LoadSubCategorias()
        {
            lista_subcategorias.Clear();
            lista_subcategorias = managerCategorias.getSubCategorias();
            dataGridView2.Rows.Clear();
            if (!SwitchFiltroSub.Checked)
            {
                foreach (Subcategoria subcategoria in this.lista_subcategorias)
                {
                    String nombrepadre = "";
                    Categoria item = lista_categorias.Find(item => item.id == subcategoria.idcategoria);
                    if (item != null) {
                        nombrepadre = item.nombre;
                    }
                    this.dataGridView2.Rows.Add(subcategoria.id, subcategoria.idcategoria, nombrepadre, subcategoria.nombre, "Editar", "Eliminar");
                }
            }
            else
            {
                if (cmbCategorias.SelectedIndex >= 0)
                {
                    int idcat = ((Categoria)cmbCategorias.SelectedItem).id;
                    string nombrepadre = ((Categoria)cmbCategorias.SelectedItem).nombre;

                    if (idcat > 0)
                    {
                        foreach (Subcategoria subcategoria in this.lista_subcategorias)
                        {
                            if (subcategoria.idcategoria == idcat)
                            {
                                this.dataGridView2.Rows.Add(subcategoria.id, subcategoria.idcategoria, nombrepadre, subcategoria.nombre, "Editar", "Eliminar");
                            }
                        }
                    }
                }
            }
        }

        private void LoadCategorias()
        {
            lista_categorias.Clear();
            lista_categorias = managerCategorias.getCategorias();
            dataGridView1.Rows.Clear();
            foreach (Categoria categoria in this.lista_categorias)
            {
                this.dataGridView1.Rows.Add(categoria.id, categoria.nombre, "Eliminar");
            }
            carga_cmbCategorias();
        }

        private void loadListViewCamaras()
        {
            dataGridViewCamaras.Rows.Clear();
            // dataGridViewCamaras.DataSource = lista_camaras;
            lista_camaras.Clear();
            lista_nvr.Clear();
            lista_camaras = managerCamaras.getCamaras();
            lista_nvr = managerNVR.getNvrs();
            foreach (Camara camara in this.lista_camaras)
            {
                string nomnvr = "";
                var tipo = "";
                if (camara.tipo == 1)
                {
                    tipo = "PTZ";
                }
                else
                {
                    tipo = "Normal";
                }
                if (camara.idnvr != 0)
                {
                    Nvr item = lista_nvr.Find(item => item.id == camara.idnvr);
                    if (item != null)
                    {
                        nomnvr = item.nombre;
                    }
                }
                this.dataGridViewCamaras.Rows.Add(camara.id, camara.nombre, camara.ip, tipo, nomnvr, camara.canal, "Editar", "Eliminar");
            }
        }

        private void loadListViewNVR()
        {
            dataGridViewNVR.Rows.Clear();
            lista_nvr.Clear();
            lista_nvr = managerNVR.getNvrs();
            foreach (Nvr nvr in this.lista_nvr)
            {
                this.dataGridViewNVR.Rows.Add(nvr.id, nvr.nombre, nvr.ip, nvr.canales, "Editar", "Eliminar");
            }
        }

        private void loadListViewUsuarios()
        {
            dataGridViewUsuarios.Rows.Clear();
            lista_usuarios.Clear();
            lista_usuarios = managerUsuario.getListaUsuarios();
            foreach (Usuario usuario in this.lista_usuarios)
            {
                var cargoNombre = "";
                if (usuario.idTipo == 1)
                {
                    cargoNombre = "Administrador";
                }
                else
                {
                    cargoNombre = "Operario";
                }
                this.dataGridViewUsuarios.Rows.Add(usuario.id, usuario.nombre, usuario.correo, cargoNombre, "Editar", "Eliminar");
            }
        }

        private void dataGridViewCamaras_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridViewCamaras.Columns[e.ColumnIndex] is DataGridViewButtonColumn && e.RowIndex >= 0) // Excluir la fila de encabezado
            {
                // Realizar la acción correspondiente para el botón presionado
                if (dataGridViewCamaras.Columns[e.ColumnIndex].HeaderText == "Eliminar")
                {
                    // Código para eliminar la fila correspondiente
                    int id;
                    id = Convert.ToInt32(this.dataGridViewCamaras.Rows[e.RowIndex].Cells[0].Value);
                    foreach (Camara x in this.lista_camaras)
                    {
                        if (x.id == id)
                        {
                            Guna2MessageDialog guna = new Guna2MessageDialog();
                            guna.Buttons = MessageDialogButtons.YesNo;
                            guna.Icon = MessageDialogIcon.Warning;
                            guna.Text = "¿Desea eliminar esta cámara?";
                            guna.Caption = "Confirmación";
                            guna.Style = MessageDialogStyle.Dark;
                            guna.Parent = this;
                            if (guna.Show() == DialogResult.Yes)
                            {
                                managerCamaras.deleteCamara(id);
                                loadListViewCamaras();
                                //var data = dataGridViewCamaras.Rows[e.RowIndex].DataBoundItem;
                                //dataGridViewCamaras.Rows.RemoveAt(e.RowIndex);
                                //Console.WriteLine(lista_camaras);
                                return;
                            }
                            if (this.pnlMultiAccion.Visible == true)
                            {
                                this.pnlGridCamaras.Height = pnlGridCamaras.Height + 310;
                                this.pnlMultiAccion.Visible = false;
                                this.pnlMultiAccion.Controls.Clear();
                                buttonCrearCamara.Checked = false;
                            }
                        }
                    }
                    updateTablaDispositivos();
                }
                else if (dataGridViewCamaras.Columns[e.ColumnIndex].HeaderText == "Editar")
                {
                    // Código para editar la fila correspondiente
                    int id;
                    id = Convert.ToInt32(this.dataGridViewCamaras.Rows[e.RowIndex].Cells[0].Value);

                    if (this.pnlMultiAccion.Visible == true)
                    {
                        this.pnlGridCamaras.Height = pnlGridCamaras.Height + 310;
                        this.pnlMultiAccion.Visible = false;
                        this.pnlMultiAccion.Controls.Clear();
                        buttonCrearCamara.Checked = false;
                    }
                    foreach (Camara x in this.lista_camaras)
                    {
                        if (x.id == id)
                        {
                            this.pnlGridCamaras.Height = pnlGridCamaras.Height - 310;
                            this.pnlMultiAccion.Visible = true;
                            buttonCrearCamara.Enabled = false;
                            EditCamara editCamara = new EditCamara(id);
                            editCamara.listener = this;
                            this.pnlMultiAccion.Controls.Clear();
                            this.pnlMultiAccion.Controls.Add(editCamara);
                        }
                    }
                    updateTablaDispositivos();
                }
            }
        }

        private void buttonCrearUsuario_Click(object sender, EventArgs e)
        {
            //CrearUsuario crearusuario = new CrearUsuario(this);
            ////crearcamara.EnableDoubleBuferring();
            //crearusuario.UpdateEventHandle += AgregarUsuarioUpdateEventHandler;
            //crearusuario.Show();
            if (!buttonCrearUsuario.Checked)
            {
                this.pnlCrudUsuarios.Controls.Clear();
                pnlbackusuarios.Visible = true;
                buttonCrearUsuario.Checked = true;
                buttonCrearUsuario.Enabled = false;
                NuevoUsuario nuevoUsuario = new NuevoUsuario(0, 0);
                nuevoUsuario.listener = this;
                this.pnlCrudUsuarios.Controls.Add(nuevoUsuario);
            }
        }

        private void dataGridViewUsuarios_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridViewUsuarios.Columns[e.ColumnIndex] is DataGridViewButtonColumn && e.RowIndex >= 0) // Excluir la fila de encabezado
            {
                // Realizar la acción correspondiente para el botón presionado
                if (dataGridViewUsuarios.Columns[e.ColumnIndex].HeaderText == "Eliminar")
                {
                    // Código para eliminar la fila correspondiente
                    int id;
                    id = Convert.ToInt32(this.dataGridViewUsuarios.Rows[e.RowIndex].Cells[0].Value);
                    foreach (Usuario x in this.lista_usuarios)
                    {
                        if (x.id == id)
                        {
                            Guna2MessageDialog guna = new Guna2MessageDialog();
                            guna.Buttons = MessageDialogButtons.YesNo;
                            guna.Icon = MessageDialogIcon.Warning;
                            guna.Text = "¿Desea eliminar al usuario?";
                            guna.Caption = "Confirmación";
                            guna.Style = MessageDialogStyle.Dark;
                            guna.Parent = this;
                            if (guna.Show() == DialogResult.Yes)
                            {
                                managerUsuario.deleteUsuario(id);
                                //var data = dataGridViewUsuarios.Rows[e.RowIndex].DataBoundItem;
                                //dataGridViewUsuarios.Rows.RemoveAt(e.RowIndex);
                                this.pnlCrudUsuarios.Controls.Clear();
                                this.pnlbackusuarios.Visible = false;
                                buttonCrearUsuario.Checked = false;
                                buttonCrearUsuario.Enabled = true;
                                loadListViewUsuarios();
                            }
                            break;
                        }
                    }
                }
                else if (dataGridViewUsuarios.Columns[e.ColumnIndex].HeaderText == "Editar")
                {
                    // Código para editar la fila correspondiente
                    int id;
                    id = Convert.ToInt32(this.dataGridViewUsuarios.Rows[e.RowIndex].Cells[0].Value);
                    foreach (Usuario x in this.lista_usuarios)
                    {
                        if (x.id == id)
                        {
                            this.pnlCrudUsuarios.Controls.Clear();
                            pnlbackusuarios.Visible = true;
                            buttonCrearUsuario.Checked = true;
                            buttonCrearUsuario.Enabled = false;
                            NuevoUsuario nuevoUsuario = new NuevoUsuario(1, id);
                            nuevoUsuario.listener = this;
                            this.pnlCrudUsuarios.Controls.Add(nuevoUsuario);
                            //return;
                            break;
                        }
                    }
                }
            }
        }
        private void dataGridViewNVR_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridViewNVR.Columns[e.ColumnIndex] is DataGridViewButtonColumn && e.RowIndex >= 0) // Excluir la fila de encabezado
            {
                // Realizar la acción correspondiente para el botón presionado
                if (dataGridViewNVR.Columns[e.ColumnIndex].HeaderText == "Eliminar")
                {
                    // Código para eliminar la fila correspondiente
                    int id;
                    id = Convert.ToInt32(this.dataGridViewNVR.Rows[e.RowIndex].Cells[0].Value);
                    foreach (Nvr x in this.lista_nvr)
                    {
                        if (x.id == id)
                        {
                            Guna2MessageDialog guna = new Guna2MessageDialog();
                            guna.Buttons = MessageDialogButtons.YesNo;
                            guna.Icon = MessageDialogIcon.Warning;
                            guna.Text = "¿Desea eliminar el NVr seleccionado?";
                            guna.Caption = "Confirmación";
                            guna.Style = MessageDialogStyle.Dark;
                            guna.Parent = this;
                            if (guna.Show() == DialogResult.Yes)
                            {
                                managerNVR.deleteNVR(id);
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
                                foreach (Secondary secondary in this.lista_pantallas_secundarias)
                                {
                                    secondary.removeNvr(id);
                                }
                                loadListViewNVR();
                                loadNvrs();
                                // loadInterfazNVR();
                            }
                            if (this.pnlMultiaccionNVR.Visible == true)
                            {
                                this.pnlgridnvr.Height = pnlgridnvr.Height + 310;
                                this.pnlMultiaccionNVR.Controls.Clear();
                                this.pnlMultiaccionNVR.Visible = false;
                                buttonCrearNvr.Checked = false;
                            }
                            break;
                        }
                    }
                }
                else if (dataGridViewNVR.Columns[e.ColumnIndex].HeaderText == "Editar")
                {
                    // Código para editar la fila correspondiente
                    int id;
                    id = Convert.ToInt32(this.dataGridViewNVR.Rows[e.RowIndex].Cells[0].Value);
                    if (this.pnlMultiaccionNVR.Visible == true)
                    {
                        this.pnlgridnvr.Height = pnlgridnvr.Height + 310;
                        this.pnlMultiaccionNVR.Controls.Clear();
                        this.pnlMultiaccionNVR.Visible = false;
                        buttonCrearNvr.Checked = false;
                    }
                    foreach (Nvr x in this.lista_nvr)
                    {
                        if (x.id == id)
                        {
                            this.pnlgridnvr.Height = pnlgridnvr.Height - 310;
                            this.pnlMultiaccionNVR.Visible = true;
                            buttonCrearNvr.Enabled = false;
                            buttonCrearNvr.Checked = true;

                            EditNVR editnvr = new EditNVR(id);
                            editnvr.listener = this;
                            this.pnlMultiaccionNVR.Controls.Add(editnvr);
                        }
                    }
                }
            }
        }

        private void btnOrdenCamaras_MouseClick(object sender, MouseEventArgs e)
        {
            if (!btnOrdenCamaras.Checked)
            {
                try
                {
                    this.tabMenuConfiguracion.SelectTab(1);
                    // Configurar ComboBox de categorías
                    cmbFiltroCategoriaCam.DataSource = lista_categorias;
                    cmbFiltroCategoriaCam.DisplayMember = "Nombre";
                    cmbFiltroCategoriaCam.SelectedIndex = -1;
                    if (Login.tipousuario != 1)
                    {
                        this.btnNuevaCategoria.Checked = true;
                        this.cmdNuevaSubCategoria.Checked = true;
                        this.dataGridView1.Enabled = false;
                        this.dataGridView2.Enabled = false;
                        this.dataGridView3.Enabled = false;
                    }
                    LoadCategorias();
                    LoadSubCategorias();
                    loadCamarasCategoria();
                    Discheckedbutton();
                    btnOrdenCamaras.Checked = true;
                }
                catch (Exception ex)
                {
                    Console.WriteLine(" error carga de datos combo categorias " + ex);
                }
            }
        }

        private void carga_cmbCategorias()
        {
            this.cmbCategorias.DataSource = lista_categorias;
            this.cmbCategorias.DisplayMember = "nombre";
            this.cmbCategorias.SelectedIndex = -1;
            this.cmbFiltroCategoriaCam.DataSource = lista_categorias;
            this.cmbFiltroCategoriaCam.DisplayMember = "nombre";
            this.cmbFiltroCategoriaCam.SelectedIndex = 0;
        }

        private void treeView1_MouseDoubleClick_1(object sender, MouseEventArgs e)
        {
            int idcamara = 0;
            int idcelda = 0;
            //Boolean addnext = true;
            // 0: añade camara a siguiente celda diponible, 1: añade camara en celda seleccionada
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
                                            //Console.WriteLine("Selected camara " + camara.Text);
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
                        }
                    }
                    else
                    {
                        //addnext = true;
                    }
                }
            }
        }

        private void Main_LocationChanged(object sender, EventArgs e)
        {
            this.Location = checkBounds();
        }

        private Point checkBounds()
        {
            Point point = new Point();
            int checkleft = 0;
            int checkbottom = 0;
            int checktop = 0;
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
                point = new Point(this.Location.X + 11, checktop + 11);
            }
            return point;
            //Console.WriteLine(this.Location);
        }

        int idcamaragrid = 0;
        int idsubcatgrid = 0;
        string nomsub = "";

        private void dataGridView3_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridView3.Columns[e.ColumnIndex] is DataGridViewButtonColumn && e.RowIndex >= 0) // Excluir la fila de encabezado
            {
                // Realizar la acción correspondiente para el botón presionado
                if (dataGridView3.Columns[e.ColumnIndex].HeaderText == "Editar")
                {
                    // Código para eliminar la fila correspondiente
                    pnlbuttonDistribucion.Visible = true;
                    idcamaragrid = Convert.ToInt32(this.dataGridView3.Rows[e.RowIndex].Cells[0].Value);
                    idsubcatgrid = Convert.ToInt32(this.dataGridView3.Rows[e.RowIndex].Cells[1].Value);
                    //verificar si existe la subcategoria
                    bool existe = lista_subcategorias.Any(x => x.id == idsubcatgrid);
                    int indice = 0;
                    if (existe)
                    {
                        Subcategoria item = lista_subcategorias.Find(item => item.id == idsubcatgrid);
                        if (item != null)
                        {
                            int idccat = item.idcategoria;
                            nomsub = item.nombre;
                            Categoria idc = lista_categorias.Find(idc => idc.id == idccat);
                            if (idc != null)
                            {
                                string idcnom = idc.nombre;
                                cmbCatCam.DataSource = lista_categorias;
                                cmbCatCam.DisplayMember = "nombre";
                                indice = cmbCatCam.FindStringExact(idcnom);
                            }
                        }
                        if (indice >= 0)
                        {
                            this.cmbCatCam.SelectedIndex = indice;
                        }
                    }
                    else
                    {
                        cmbCatCam.DataSource = lista_categorias;
                        cmbCatCam.DisplayMember = "nombre";
                        cmbCatCam.SelectedIndex = 0;
                    }
                }
            }
        }

        int idsubcategoriaeditar = 0;
        private void dataGridView2_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridView2.Columns[e.ColumnIndex] is DataGridViewButtonColumn && e.RowIndex >= 0) // Excluir la fila de encabezado
            {
                // Realizar la acción correspondiente para el botón presionado
                if (dataGridView2.Columns[e.ColumnIndex].HeaderText == "Eliminar")
                {
                    // Código para eliminar la fila correspondiente
                    Guna2MessageDialog msj = new Guna2MessageDialog();
                    msj.Icon = MessageDialogIcon.Question;
                    msj.Text = "Confirmar acción de eliminar";
                    msj.Caption = "Eliminar Sub-Categoria";
                    msj.Buttons = MessageDialogButtons.YesNo;
                    msj.Parent = this;
                    if (msj.Show() == DialogResult.Yes)
                    {
                        int id;
                        id = Convert.ToInt32(this.dataGridView2.Rows[e.RowIndex].Cells[0].Value);
                        // Console.WriteLine("SubCategoria id: " + id);
                        managerCategorias.removeSubCategoria(id);
                        LoadCategorias();
                        LoadSubCategorias();
                        this.loadTreeView();
                        foreach (Secondary secondary in this.lista_pantallas_secundarias)
                        {
                            secondary.updateTreeView();
                        }
                    }
                }
                else if (dataGridView2.Columns[e.ColumnIndex].HeaderText == "Editar")
                {
                    int registros_categorias = lista_categorias.Count();
                    if (registros_categorias > 0)
                    {
                        pnlcmbcategorias.Visible = true;
                        //verifico si posee una categoria
                        int idcategoriagrilla = idsubcategoriaeditar = Convert.ToInt32(this.dataGridView2.Rows[e.RowIndex].Cells[1].Value);
                        //no posee categoria
                        if (idcategoriagrilla == 0)
                        {
                            //cargo el combo para seleccionar una categoria y lo dejo en el indice 0
                            lista_categorias.Clear();
                            lista_categorias = managerCategorias.getCategorias();
                            cmbCategoriasPadreEdit.DataSource = lista_categorias;
                            cmbCategoriasPadreEdit.DisplayMember = "nombre";
                            cmbCategoriasPadreEdit.SelectedIndex = 0;
                        }
                        else
                        {
                            lista_categorias.Clear();
                            lista_categorias = managerCategorias.getCategorias();
                            cmbCategoriasPadreEdit.DataSource = lista_categorias;
                            cmbCategoriasPadreEdit.DisplayMember = "nombre";
                            int indice = 0;
                            //buscar id de categoria para seleccionar el nombre
                            Categoria item = lista_categorias.Find(item => item.id == idcategoriagrilla);
                            if (item != null)
                            {
                                var nombre_cat = item.nombre; indice = cmbCategoriasPadreEdit.FindStringExact(nombre_cat);
                            }
                            if (indice >= 0)
                            {
                                this.cmbCategoriasPadreEdit.SelectedIndex = indice;
                            }
                        }
                        // Código para editar la fila correspondiente
                        this.pnlButtonSubcategoria.Visible = true;
                        this.cmdNuevaSubCategoria.Checked = true;
                        idsubcategoriaeditar = Convert.ToInt32(this.dataGridView2.Rows[e.RowIndex].Cells[0].Value);
                        Subcategoria sub = lista_subcategorias.Find(sub => sub.id == idsubcategoriaeditar);
                        if (sub != null) { this.txtNombreSubCategorias.Text = sub.nombre; }
                        cmdGrabarSubcategorias.Text = "Editar";
                    }
                }
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Verificar si la celda clicada es un botón
            if (dataGridView1.Columns[e.ColumnIndex] is DataGridViewButtonColumn &&
                e.RowIndex >= 0) // Excluir la fila de encabezado
            {
                // Realizar la acción correspondiente para el botón presionado
                if (dataGridView1.Columns[e.ColumnIndex].HeaderText == "Eliminar")
                {
                    // Código para eliminar la fila correspondiente
                    Guna2MessageDialog msj = new Guna2MessageDialog();
                    msj.Icon = MessageDialogIcon.Question;
                    msj.Text = "Confirmar acción de eliminar";
                    msj.Caption = "Eliminar Categoría";
                    msj.Buttons = MessageDialogButtons.YesNo;
                    msj.Parent = this;
                    if (msj.Show() == DialogResult.Yes)
                    {
                        int id;
                        id = Convert.ToInt32(this.dataGridView1.Rows[e.RowIndex].Cells[0].Value);
                        //Console.WriteLine("Categoria id: " + id);
                        managerCategorias.removeCategoria(id);
                        managerCategorias.updateSubcategoriasNoMain(id);
                        LoadCategorias();
                        LoadSubCategorias();
                        pnlButtonSubcategoria.Visible = false;
                        pnlbuttonCategorias.Visible = false;
                        pnlbuttonDistribucion.Visible = false;
                        cmdNuevaSubCategoria.Checked = false;
                        this.loadTreeView();
                        foreach (Secondary secondary in this.lista_pantallas_secundarias)
                        {
                            secondary.updateTreeView();
                        }
                    }
                }
            }
        }

        private void btnPanelView_MouseUp(object sender, MouseEventArgs e)
        {
            if (this.maxgrillapanel.Visible)
            {
                this.maxgrillapanel.Visible = false;
                this.sidebar.Visible = true;
                this.tableLayoutPanel1.Controls.Add(this.grilla, 1, 0);
            }
            else
            {
                maxgrillapanel.Visible = true;
                this.pnlSubHead.Visible = true;
                this.sidebar.Visible = false;
                maxgrillapanel.Controls.Add(this.grilla);
            }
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

        private void timer1_Tick(object sender, EventArgs e)
        {
            lblHora.Text = DateTime.Now.ToString("hh:mm:ss") + " " + DateTime.Now.ToLongDateString();
            lblProcesos.Text = this.numerothread.ToString();
        }

        private void guna2ImageButton23_Click(object sender, EventArgs e)
        {
            CrearDispositivo crud = new CrearDispositivo(this);
            crud.StartPosition = FormStartPosition.Manual;
            crud.TopMost = true;
            Point l = Cursor.Position;
            l.X -= 300;
            crud.Location = l;
            crud.Show();
        }

        private void button17_Click(object sender, MouseEventArgs e)
        {
            if (!btnControlDispositivos.Checked)
            {
                this.tabMenuConfiguracion.SelectTab(2);
                if (Login.tipousuario != 1)
                {
                    this.dataGridViewCamaras.Enabled = false;
                    this.dataGridViewNVR.Enabled = false;
                    this.buttonCrearCamara.Enabled = false;
                    this.buttonCrearNvr.Enabled = false;
                }
                Discheckedbutton();
                btnControlDispositivos.Checked = true;
            }

        }

        private void Discheckedbutton()
        {
            btnControlDispositivos.Checked = false;
            btnControlPantallas.Checked = false;
            btnDistribucioncentro.Checked = false;
            btnManageOsd.Checked = false;
            btnManagerCentro.Checked = false;
            btnManageUsuarios.Checked = false;
            btnOrdenCamaras.Checked = false;
        }

        private void btnControlPantallas_MouseClick(object sender, MouseEventArgs e)
        {
            if (!btnControlPantallas.Checked)
            {
                this.tabMenuConfiguracion.SelectTab(0);
                Discheckedbutton();
                btnControlPantallas.Checked = true;
            }
        }

        private void btnDistribucioncentro_MouseClick(object sender, MouseEventArgs e)
        {
            if (!btnDistribucioncentro.Checked)
            {
                this.panel6.Controls.Clear();
                this.tabMenuConfiguracion.SelectTab(5);
                CreacionGrillas gridcontrol = new CreacionGrillas(this);
                gridcontrol.Dock = DockStyle.Fill;
                this.panel6.Controls.Add(gridcontrol);
                gridcontrol.Show();
                Discheckedbutton();
                btnDistribucioncentro.Checked = true;
            }
        }

        private void btnManageOsd_MouseClick(object sender, MouseEventArgs e)
        {
            if (!btnManageOsd.Checked)
            {
                this.panel65.Controls.Clear();
                this.tabMenuConfiguracion.SelectTab(3);
                CreacionOsd crudosd = new CreacionOsd();
                crudosd.listener = this;
                this.panel65.Controls.Add(crudosd);
                crudosd.loadData();
                crudosd.Show();
                Discheckedbutton();
                btnManageOsd.Checked = true;
            }
        }

        private void btnManageUsuarios_MouseClick(object sender, MouseEventArgs e)
        {
            if (!btnManageUsuarios.Checked)
            {
                this.tabMenuConfiguracion.SelectTab(4);
                Discheckedbutton();
                btnManageUsuarios.Checked = true;
            }
        }

        private void btnManagerCentro_MouseClick(object sender, MouseEventArgs e)
        {
            if (!btnManagerCentro.Checked)
            {
                this.tabMenuConfiguracion.SelectTab(6);
                pnlContainerCentro.Controls.Clear();
                Discheckedbutton();
                btnManagerCentro.Checked = true;
                CrudCentro crud = new CrudCentro();
                crud.Dock = DockStyle.Fill;
                crud.Show();
                this.pnlContainerCentro.Controls.Add(crud);
                crud.listener = this;
                crud.tipoUsuario = tipoUsuario;
            }
        }

        private void btnNuevaCategoria_MouseUp(object sender, MouseEventArgs e)
        {
            if (!btnNuevaCategoria.Checked)
            {
                pnlbuttonCategorias.Visible = true;
                btnNuevaCategoria.Checked = true;
                txtNombreCategoria.Focus();
            }
        }

        private void btnGrabarCategoria_MouseUp(object sender, MouseEventArgs e)
        {
            string nombrecategoria = this.txtNombreCategoria.Text.Trim();

            if (nombrecategoria == "" || nombrecategoria == null)
            {
                txtNombreCategoria.BorderColor = Color.Red;
                txtNombreCategoria.PlaceholderForeColor = Color.Red;
                txtNombreCategoria.PlaceholderText = "Ingrese Categoría";
                txtNombreCategoria.Text = string.Empty;
                txtNombreCategoria.Focus();
                return;
            }
            else
            {
                bool existe = lista_categorias.Any(existe => existe.nombre == nombrecategoria);
                if (existe)
                {
                    txtNombreCategoria.BorderColor = Color.Red;
                    txtNombreCategoria.PlaceholderForeColor = Color.Red;
                    txtNombreCategoria.PlaceholderText = "Categoria ya Existe";
                    txtNombreCategoria.Text = string.Empty;
                    txtNombreCategoria.Focus();
                    return;
                }
                else
                {
                    managerCategorias.crearCategoria(nombrecategoria);
                    LoadCategorias();
                    this.loadTreeView();
                    foreach (Secondary secondary in this.lista_pantallas_secundarias)
                    {
                        secondary.updateTreeView();
                    }
                    pnlbuttonCategorias.Visible = false;
                    txtNombreCategoria.Text = string.Empty;
                    txtNombreCategoria.PlaceholderText = "";
                    txtNombreCategoria.PlaceholderForeColor = Color.Gray;
                }
                updateTablaDispositivos();
            }
        }

        private void txtNombreCategoria_TextChanged(object sender, EventArgs e)
        {
            txtNombreCategoria.BorderColor = Color.FromArgb(32, 32, 32);
            txtNombreCategoria.PlaceholderForeColor = Color.FromArgb(56, 56, 56);
            txtNombreCategoria.PlaceholderText = "";
        }

        private void cmdNuevaSubCategoria_MouseUp(object sender, MouseEventArgs e)
        {
            if (!cmdNuevaSubCategoria.Checked)
            {
                this.pnlButtonSubcategoria.Visible = true;
                this.txtNombreSubCategorias.Text = string.Empty;
                txtNombreSubCategorias.Focus();

                cmbCategoriasPadreEdit.DataSource = lista_categorias;
                cmbCategoriasPadreEdit.DisplayMember = "nombre";
                cmbCategoriasPadreEdit.SelectedItem = cmbCategorias.SelectedItem;
                cmdNuevaSubCategoria.Checked = true;
            }
        }

        private void cmdGrabarSubcategorias_MouseUp(object sender, MouseEventArgs e)
        {
            try
            {
                string subname = this.txtNombreSubCategorias.Text;
                if (subname == "" || subname == null)
                {
                    txtNombreSubCategorias.BorderColor = Color.Red;
                    txtNombreSubCategorias.PlaceholderForeColor = Color.Red;
                    txtNombreSubCategorias.PlaceholderText = "Ingrese la Subcategoría";
                    txtNombreSubCategorias.Focus();
                    return;
                }
                else
                {
                    int idcategoria = ((Categoria)cmbCategoriasPadreEdit.SelectedItem).id;
                    bool existe = lista_subcategorias.Any(existe => existe.nombre == subname && existe.idcategoria == idcategoria);
                    if (existe)
                    {
                        txtNombreSubCategorias.BorderColor = Color.Red;
                        txtNombreSubCategorias.PlaceholderForeColor = Color.Red;
                        txtNombreSubCategorias.PlaceholderText = "Subcategoría ya existe!";
                        txtNombreSubCategorias.Text = string.Empty;
                        txtNombreSubCategorias.Focus();
                        return;
                    }
                    else
                    {
                        if (idsubcategoriaeditar == 0)
                        {
                            managerCategorias.crearSubCategoria(subname, idcategoria);
                        }
                        else
                        {
                            managerCategorias.updateSubcategorias(idsubcategoriaeditar, subname, idcategoria);
                            idsubcategoriaeditar = 0;
                        }
                        LoadSubCategorias();
                        this.loadTreeView();
                        foreach (Secondary secondary in this.lista_pantallas_secundarias)
                        {
                            secondary.updateTreeView();
                        }
                        pnlButtonSubcategoria.Visible = false;
                        cmdNuevaSubCategoria.Checked = false;
                        txtNombreSubCategorias.PlaceholderForeColor = Color.Gray;
                        txtNombreSubCategorias.PlaceholderText = string.Empty;
                    }
                }
                updateTablaDispositivos();
            }
            catch (Exception)
            {
                Console.WriteLine("No se ha seleccionado categoria");
            }
        }

        private void btnGrabarDistribucion_MouseUp(object sender, MouseEventArgs e)
        {
            try
            {
                int idsub = ((Subcategoria)cmbSubCam.SelectedItem).id;
                if (idsub != 0)
                {
                    this.managerCamaras.updateCategoriaCamara(idcamaragrid, idsub);
                    this.lista_camaras = managerCamaras.getCamaras();
                    this.loadCamarasCategoria();
                    this.loadTreeView();
                    foreach (Secondary secondary in this.lista_pantallas_secundarias)
                    {
                        secondary.updateTreeView();
                    }
                    pnlbuttonDistribucion.Visible = false;
                }
                else
                {
                    cmbFiltroSubcatCam.BorderColor = Color.Red;
                    cmbFiltroSubcatCam.Focus();
                }
                updateTablaDispositivos();
            }
            catch (Exception)
            {
                //do nothing in error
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
                            break;
                        }
                    }
                }
            }
        }

        public void mostrarPtz(int idcamara)
        {
            //busca si la camara esta reproduciendo
            Boolean foundinmain = false;
            foreach (Reproductor reproductor in this.lista_reproductores)
            {
                if (reproductor.idcamara == idcamara)
                {
                    if (!this.ptzcontrol.Visible)
                    {
                        this.ptzcontrol.Visible = true;
                    }
                    foundinmain = true;
                    this.ptzcontrol.loadData(idcamara, reproductor.idcelda, this.displaypantalla, reproductor.nombre);
                    break;
                }
            }
            Boolean foundinsec = false;
            if (!foundinmain)
            {
                foreach (Secondary secondary in this.lista_pantallas_secundarias)
                {
                    Reproductor rep = secondary.checkIfCamaraStreaming(idcamara);
                    if (rep != null)
                    {
                        if (!this.ptzcontrol.Visible)
                        {
                            this.ptzcontrol.Visible = true;
                        }
                        foundinsec = true;
                        this.ptzcontrol.loadData(idcamara, rep.idcelda, rep.displaypantalla, rep.nombre);
                        break;
                    }
                }
            }
            if (!foundinsec)
            {
                this.ptzcontrol.Visible = true;
                this.ptzcontrol.loadData(idcamara, 0, "", "");
                this.ptzcontrol.notreproductor = true;
            }
        }

        private void comboBox2_SelectionChangeCommitted(object sender, EventArgs e)
        {
            //cuando se cambia la grilla
            if (!inicio_sistema)
            {
                int idnewgrilla = ((Grilla)comboBox2.SelectedItem).id;
                String nombrenewgrilla = ((Grilla)comboBox2.SelectedItem).nombre;
                if (nombrenewgrilla.Contains("Auxiliar"))
                {
                    grillaentranteauxiliar = true;
                }
                else
                {
                    grillaentranteauxiliar = false;
                }

                if (grillaentranteauxiliar)
                {
                    int actualid = this.idgrilla;
                    if (actualid != idnewgrilla)
                    {
                        this.idgrilla = idnewgrilla;
                        limpiaStreams();
                        //carga grilla
                        configureGrilla();
                        loadFrames();
                        loadCamaras();
                        //loadTelemetrias();
                        this.PaintCelda(0, 0, this.displaypantalla);
                    }
                }
                else
                {
                    int actualid = this.idgrilla;
                    this.idpreviousgrilla = actualid;
                    Boolean previusgrillawasauxiliar = false;
                    if (actualid != idnewgrilla)
                    {
                        //verifica si la grilla anterior era secundaria
                        foreach (Grilla grilla in this.lista_grillas)
                        {
                            if (grilla.id == actualid)
                            {
                                if (grilla.nombre.Contains("Auxiliar"))
                                {
                                    limpiaStreams();
                                    loadCamaras();
                                    previusgrillawasauxiliar = true;
                                }
                            }
                        }
                        this.idgrilla = idnewgrilla;
                        foreach (ConexionPantallaGrilla conexion in this.lista_conexion_pantallagrilla)
                        {
                            if (conexion.displaypantalla.Equals(this.displaypantalla))
                            {
                                conexion.idgrilla = idnewgrilla;
                                managerGrilla.updateConexionPantalaGrilla(this.displaypantalla, idnewgrilla);
                                configureGrilla();
                                loadFrames();
                                if (previusgrillawasauxiliar)
                                {
                                    this.loadCamaras();
                                }
                                adjustCamerasOnGrid();
                                //loadTelemetrias();
                            }
                        }
                        removeOldStreams = true;
                        this.PaintCelda(0, 0, this.displaypantalla);

                    }
                }
            }
        }

        private void limpiaStreams()
        {
            //quita las camaras de la grilla pero no las relaciones de la base de datos
            foreach (Reproductor reproductor in this.lista_reproductores)
            {
                reproductor.Stop();
                foreach (Celda celda in this.lista_celdas)
                {
                    if (celda.id == reproductor.idcelda)
                    {
                        celda.panel.Controls.Clear();
                        break;
                    }
                }
            }
            this.lista_reproductores.Clear();
        }

        private void btnLiveViewButton_Click(object sender, EventArgs e)
        {
            uncheckHome();
            uncheckManager();
            checkView();
            mainTab.SelectTab(1);
            btnFullScreen.Visible = true;
            btnPanelView.Visible = true;
            btnCloseStream.Visible = true;
            btnRefreshStream.Visible = true;
            btnSemiFull.Visible = true;
            //this.guna2TileButton5.Visible = true;
            btnLiveViewButton.Visible = false;
        }

        private void btnCloseStream_MouseUp(object sender, MouseEventArgs e)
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

        private void btnRefreshStream_MouseUp(object sender, MouseEventArgs e)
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

        private void btnFullScreen_Click(object sender, EventArgs e)
        {
            maxgrillapanel.Visible = true;
            maxgrillapanelvisible = true;
            this.header.Visible = false;
            this.pnlSubHead.Visible = false;
            this.pnlMenuLat.Visible = false;
            this.pnlPie.Visible = false;
            maxgrillapanel.Controls.Add(this.grilla);
            this.btnFullScreen.Select();
            btnSemiFull.Checked = false;
        }

        private void btnSemiFull_Click(object sender, EventArgs e)
        {
            if (!btnSemiFull.Checked)
            {
                maxgrillapanel.Visible = true;
                maxgrillapanelvisible = true;
                this.header.Visible = false;
                this.pnlSubHead.Visible = true;
                this.pnlPie.Visible = true;
                this.pnlMenuLat.Visible = false;
                maxgrillapanel.Controls.Add(this.grilla);
                this.btnFullScreen.Select();
                btnSemiFull.Checked = true;
                pnlPie.Padding = new Padding(10);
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
                pnlPie.Visible = true;
                pnlMenuLat.Visible = true;
                btnSemiFull.Checked = false;
                pnlPie.Padding = new Padding(130, 10, 10, 10);
            }
        }

        private void Main_FormClosing(object sender, FormClosingEventArgs e)
        {
            foreach (LoginNvr ttt in this.lista_loginnvr)
            {
                ttt.logout();
            }
            foreach (Reproductor repo in this.lista_reproductores)
            {
                repo.Logout();
            }
            systemRunning = false;
            CloseAllStreams();
            stopEvent.Set();
            // Liberar los recursos y cerrar la aplicación
            this.Dispose(); // Liberar los recursos del formulario
            Application.Exit(); // Cerrar la aplicación
        }

        private void btnMenuUsuariologin_MouseUp_1(object sender, MouseEventArgs e)
        {
            Guna2MessageDialog guna = new Guna2MessageDialog();
            guna.Buttons = MessageDialogButtons.YesNo;
            guna.Icon = MessageDialogIcon.Question;
            guna.Text = "¿Desea Cerrar Sesión?";
            guna.Caption = "Confirmación";
            guna.Style = MessageDialogStyle.Dark;
            guna.Parent = this;
            if (guna.Show() == DialogResult.Yes)
            {
                executeCloseSesion();
            }
        }

        private void guna2ToggleSwitch1_CheckedChanged(object sender, EventArgs e)
        {
            pnlButtonSubcategoria.Visible = false;

            if (!SwitchFiltroSub.Checked)
            {
                cmbCategorias.Enabled = false;
                cmbCategorias.SelectedIndex = -1;
                LoadSubCategorias();
            }
            else
            {
                cmbCategorias.Enabled = true;
                cmbCategorias.SelectedIndex = 0;
            }
        }

        private void cmbCategorias_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadSubCategorias();
        }

        private void guna2TileButton1_Click(object sender, EventArgs e)
        {
            txtNombreCategoria.PlaceholderForeColor = Color.FromArgb(0, 113, 197);
            txtNombreCategoria.PlaceholderText = "";
            btnNuevaCategoria.Checked = false;
            pnlbuttonCategorias.Visible = false;
        }

        private void guna2TileButton2_Click(object sender, EventArgs e)
        {
            txtNombreSubCategorias.PlaceholderForeColor = Color.FromArgb(0, 113, 197);
            txtNombreSubCategorias.PlaceholderText = "";
            cmdNuevaSubCategoria.Checked = false;
            pnlButtonSubcategoria.Visible = false;
        }

        private void cmbCategorias_SelectionChangeCommitted(object sender, EventArgs e)
        {
            LoadSubCategorias();
        }

        private void SwitchFiltroCam_CheckedChanged(object sender, EventArgs e)
        {
            pnlbuttonDistribucion.Visible = false;
            if (!SwitchFiltroCam.Checked)
            {
                cmbFiltroCategoriaCam.Enabled = false;
                cmbFiltroSubcatCam.Enabled = false;
            }
            else
            {
                cmbFiltroCategoriaCam.Enabled = true;
                cmbFiltroSubcatCam.Enabled = true;
                cmbFiltroCategoriaCam.SelectedIndex = 0;
                cmbFiltroSubcatCam.SelectedIndex = -1;
            }
            loadCamarasCategoria();
        }

        private void cmbFiltroCategoriaCam_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (cmbFiltroCategoriaCam.Enabled)
            {
                // Obtener el ID de la categoría seleccionada
                int categoriaId = ((Categoria)cmbFiltroCategoriaCam.SelectedItem).id;
                // Filtrar la lista de subcategorías por el ID de la categoría
                var subcategoriasFiltradas = lista_subcategorias.Where(s => s.idcategoria == categoriaId).ToList();
                // Actualizar el DataSource del ComboBox de subcategorías con la lista filtrada
                cmbFiltroSubcatCam.DataSource = subcategoriasFiltradas;
                cmbFiltroSubcatCam.DisplayMember = "nombre";
                cmbFiltroSubcatCam.SelectedIndex = -1;
                cmbFiltroSubcatCam.Enabled = true;
                loadCamarasCategoria();
            }
        }

        private void cmbFiltroSubcatCam_SelectionChangeCommitted(object sender, EventArgs e)
        {
            loadCamarasCategoria();
        }

        private void cmbCatCam_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Obtener el ID de la categoría seleccionada
            int categoriaId = ((Categoria)cmbCatCam.SelectedItem).id;
            // Filtrar la lista de subcategorías por el ID de la categoría
            var subcategoriasFiltradas = lista_subcategorias.Where(s => s.idcategoria == categoriaId).ToList();
            // Actualizar el DataSource del ComboBox de subcategorías con la lista filtrada
            cmbSubCam.DataSource = subcategoriasFiltradas;
            cmbSubCam.DisplayMember = "nombre";
            cmbSubCam.SelectedIndex = -1;
            cmbSubCam.Enabled = true;
            if (idsubcatgrid != 0)
            {
                int indice2 = cmbSubCam.FindStringExact(nomsub);

                if (indice2 >= 0)
                {
                    this.cmbSubCam.SelectedIndex = indice2;
                }
            }
        }

        private void guna2Button1_Click_1(object sender, MouseEventArgs e)
        {
            //verificar campos antes de enviar email
            try
            {
                if (cmbCaso.SelectedIndex != -1)
                {
                    cmbCaso.BorderColor = Color.FromArgb(48, 48, 48);
                    if (txtEmail.Text.Trim() == "")
                    {
                        txtEmail.BorderColor = Color.Red;
                    }
                    else
                    {
                        if (validarEmail(txtEmail.Text.Trim()))
                        {
                            txtEmail.BorderColor = Color.FromArgb(48, 48, 48);
                            if (txtnombre.Text.Trim() == "")
                            {
                                txtnombre.BorderColor = Color.Red;
                            }
                            else
                            {
                                txtnombre.BorderColor = Color.FromArgb(48, 48, 48);
                                if (txtFono.Text.Trim() == "")
                                {
                                    txtFono.BorderColor = Color.Red;
                                }
                                else
                                {
                                    txtFono.BorderColor = Color.FromArgb(48, 48, 48);
                                    if (txtMsj.Text.Trim() == "")
                                    {
                                        txtMsj.BorderColor = Color.Red;
                                    }
                                    else
                                    {
                                        txtMsj.BorderColor = Color.FromArgb(48, 48, 48);
                                        btnEnviar.Enabled = false;
                                        enviarMail();
                                    }
                                }
                            }
                        }
                        else
                        {
                            txtEmail.BorderColor = Color.Red;
                        }
                    }
                }
                else
                {
                    cmbCaso.BorderColor = Color.Red;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error guna2Button1_Click_1" + ex.Message);
            }
        }

        public void setDataConsola(string v)
        {
            try
            {
                this.Invoke((MethodInvoker)delegate
                {
                    String hourMinute = DateTime.Now.ToString("HH:mm");
                    this.textBox3.AppendText(Environment.NewLine);
                    this.textBox3.AppendText(hourMinute + "-OmniVms: " + v);
                });
            }
            catch (Exception)
            {
                Console.WriteLine("Loading Console");
            }
        }

        private void cmbAdaptadores_SelectionChangeCommitted(object sender, EventArgs e)
        {
            interfacename = cmbAdaptadores.SelectedItem.ToString();
            infoAdaptador();
        }

        //*** Start grabar nuevo preset ***//
        private void button1_Click_1(global::System.Object sender, global::System.EventArgs e)
        {
            DialogResult dialogResult = MessageBox.Show("Confirmar guardado nuevo preset                ", "New Preset", MessageBoxButtons.YesNo);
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
                                                    //成功获取显示ptz参数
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
                                                    //成功获取显示ptz参数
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
        public void updateGridCamaras()
        {
            this.updateTablaDispositivos();
        }

        //cambiar modo de alimentacion
        private void button3_Click(global::System.Object sender, global::System.EventArgs e)
        {
            int modo = this.configuracion.modo;
            if (modo == 2)
            {
                //lo desactiva
                this.managerConfiguracion.udpdateModo(0);
                this.label25.Text = "Modo Alimentacion:\n Desactivado";
                this.configuracion.modo = 0;
            }
            else
            {
                this.managerConfiguracion.udpdateModo(0);
                this.label25.Text = "Modo Alimentacion:\n Activado";
                this.configuracion.modo = 2;
            }
        }


        //acciones tabla de camaras dashboard
        private void tabla_estado_camaras_CellClick(global::System.Object sender, global::System.Windows.Forms.DataGridViewCellEventArgs e)
        {
            if (tabla_estado_camaras.Columns[e.ColumnIndex] is DataGridViewButtonColumn && e.RowIndex >= 0) // Excluir la fila de encabezado
            {
                // Realizar la acción correspondiente para el botón presionado
                if (tabla_estado_camaras.Columns[e.ColumnIndex].HeaderText == "Identificar")
                {
                    // Código para eliminar la fila correspondiente
                    int id;
                    try
                    {
                        id = Convert.ToInt32(this.dataGridViewCamaras.Rows[e.RowIndex].Cells[0].Value);
                        if (id != 0)
                        {
                            this.IdentificarCelda(id);
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Error tabla camara identificar " + ex);
                    }
                }
                else if (tabla_estado_camaras.Columns[e.ColumnIndex].HeaderText == "Maximizar")
                {
                    // Código para eliminar la fila correspondiente
                    int id;
                    try
                    {
                        id = Convert.ToInt32(this.dataGridViewCamaras.Rows[e.RowIndex].Cells[0].Value);
                        if (id != 0)
                        {
                            this.maximizarCamara(id);
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Error tabla camara maximizar " + ex);
                    }
                }
                else if (tabla_estado_camaras.Columns[e.ColumnIndex].HeaderText == "Finalizar")
                {
                    // Código para eliminar la fila correspondiente
                    int id;
                    try
                    {
                        id = Convert.ToInt32(this.dataGridViewCamaras.Rows[e.RowIndex].Cells[0].Value);
                        if (id != 0)
                        {
                            this.cerrarStreamsCamara(id);
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Error tabla camara identificar " + ex);
                    }
                }
                this.updateGridCamaras();
            }
        }

        private void guna2TileButton5_Click_1(object sender, EventArgs e)
        {
            //cambia grilla secundaria
            Boolean deleting = true;
            while (deleting)
            {
                try
                {
                    foreach (Reproductor reproductor in this.lista_reproductores)
                    {
                        foreach (Celda celda in this.lista_celdas)
                        {
                            if (celda.id == reproductor.idcelda)
                            {
                                celda.panel.Controls.Clear();
                            }
                        }
                        reproductor.Stop();
                        this.lista_reproductores.Remove(reproductor);
                    }
                    deleting = false;
                    this.guna2TileButton5.Text = "Main Grid";
                }
                catch (Exception)
                {
                    //error expected do nothing
                }
            }
        }

        public int getChannel(int idnvr)
        {
            return this.lista_nvr.Find(nvr => nvr.id == idnvr).canales;
        }

        public void callPtzFromCamera(int idcamara)
        {
            int idjaulacalling = 0;
            Camara camaracalling=new Camara();
            //busco la jaula a la que pertenece la camara
            foreach(ConexionCamaraLineaJaula cclj in this.lista_conexion_camara_linea_jaula)
            {
                if (idcamara == cclj.idcamara)
                {
                    idjaulacalling = cclj.idjaula;
                }
            }

            foreach(Camara camara in this.lista_camaras)
            {
                if (camara.id == idcamara)
                {
                    if (camara.idnvr != 0)
                    {
                        camaracalling = camara;
                    }
                }
            }

            foreach (ConexionCamaraLineaJaula cclj in this.lista_conexion_camara_linea_jaula)
            {
                if (cclj.preset != 0)
                {
                    if (cclj.idjaula == idjaulacalling)
                    {
                        int presettomove = cclj.preset;
                        int idptztomove = cclj.idcamara;

                        //realiza la llamada enseguida 
                        Console.WriteLine("linea " + cclj.idlinea + " llama camara " +idptztomove);
                        Boolean camarafound = false;

                        //preset vinculado a la jaula
                        foreach (Reproductor reproductor in lista_reproductores)
                        {
                            if (reproductor.idcamara == idptztomove)
                            {
                                if (reproductor.tipo == 1)
                                {
                                    reproductor.ptzMovePreset(presettomove);
                                    camarafound = true;
                                }
                            }
                        }

                        //si no encontro el reproductor en la pantalla principal lo busca en las secundarias
                        if (!camarafound)
                        {
                            foreach (Secondary secondary in this.lista_pantallas_secundarias)
                            {
                                camarafound = secondary.moveToPreseFromMain(idptztomove, presettomove);
                                if (camarafound)
                                {
                                    break;
                                }
                            }
                        }

                        if (!camarafound)
                        {

                            //no se encontro la camara en reproduccion por lo que se mueve de forma automatica en segundo plano
                            
                            Reproductor reproductor = new Reproductor();
                            if (camaracalling.idnvr == 0)
                            {
                                //conexion de camara directa
                                Reproductor _rep = new Reproductor();
                                _rep.DVRUserName = camaracalling.usuario;
                                _rep.DVRPassword = camaracalling.password;
                                _rep.DVRIPAddress = camaracalling.ip;
                                _rep.canal = camaracalling.canal + 32;
                                _rep.listenertextoconsola = this;
                                _rep.Login();
                                _rep.Play();
                                _rep.ptzMovePreset(presettomove);
                                _rep.Stop();
                                _rep.Logout();
                            }
                            else
                            {
                                //verifica si el nvr de la camara esta conectado
                                foreach (LoginNvr loginnvr in this.lista_loginnvr)
                                {
                                    if (camaracalling.idnvr == loginnvr.idnvr)
                                    {
                                        if (loginnvr.m_lUserID != -1)
                                        {
                                            Reproductor _rep = new Reproductor();
                                            _rep.idnvr = loginnvr.idnvr;
                                            _rep.m_lUserID = loginnvr.m_lUserID;
                                            _rep.canal = camaracalling.canal + 32;
                                            _rep.listenertextoconsola = this;
                                            _rep.Play();
                                            _rep.ptzMovePreset(presettomove);
                                            _rep.Stop();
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