using Guna.UI2.WinForms;
using PTZManagement.Clases;
using PTZManagement.ControladoresDB;
using PTZManagement.CustomUserControls;
using PTZManagement.Interfaces;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using System.Timers;
using System.Windows.Forms;

namespace PTZManagement.Componentes
{
    class Reproductor
    {
        public int transmisiontranscodificada = 0;
        public PictureBox pictureBox = new();
        public ContextMenuStrip contextMenuStrip = new();
        public ToolStripMenuItem cambiostream = new();
        public ToolStripMenuItem cerrarStream = new();
        public ToolStripMenuItem reiniciarstream = new();
        public ToolStripMenuItem grabarStream = new();
        public ToolStripMenuItem picStream = new();
        public ToolStripMenuItem callPtz = new();

        public string disconnectedImage = Path.Combine(Application.StartupPath, "images\\errorimage.png");
        public int row;
        public int col;
        public int idcelda;
        public string nombre = "";
        public int tipo;
        public int EstadoOverlay;
        public string DVRIPAddress = "";
        public Int16 DVRPortNumber = 8000;
        public string DVRUserName = "";
        public string DVRPassword = "";
        public int idcamara = 0;
        public int prioridad = 0;
        public CHCNetSDK.NET_DVR_DEVICEINFO_V30 DeviceInfo = new CHCNetSDK.NET_DVR_DEVICEINFO_V30();
        public Int32 m_lUserID = -1;
        public CHCNetSDK.REALDATACALLBACK RealData = null;
        public Int32 m_lRealHandle = -1;
        public Int32 Oldm_lRealHandle = -1;
        public int idnvr;
        public int canal;
        public string displaypantalla;

        FlowLayoutPanel panelOverlay;

        public int counterConnection = 0;
        public int counterDisconnected = 1;

        Boolean notprimary = false;
        public IntPtr pUser = new IntPtr();
        public Boolean cameraDisconected = false;
        public CHCNetSDK.NET_DVR_PREVIEWINFO lpPreviewInfo = new CHCNetSDK.NET_DVR_PREVIEWINFO();
        public InterfaceCeldaCamara listener;
        public InterfaceTextoConsola listenertextoconsola;

        Button button = new();
        public int estadotelemetria;
        DBCamara manager = new();
        InterfacePtz listenerptz;
        //CHCNetSDK.NET_DVR_FLOW_INFO netflowinfo;

        private bool resized;
        int counterrezise = 0;
        public bool m_bRecord = false;
        Button lockpanel = new();
        Boolean panellocked = false;
        System.Timers.Timer timer = new System.Timers.Timer();
        int recordcounter = 0;

        public Panel paneldesconexion = new Panel();
        public Label lblDesconexion = new Label();
        public Label lblTituloCamara = new Label();

        public Guna2Button btnClose;
        public int tipostream { get; set; }
        Guna2Button btnLocked;
        Guna2Button btnStop;
        Guna2Button btnPic;
        Guna2Button btnRec;
        Guna2Button btnMain;
        Guna2Button btnSub;
        Guna2Button btnCallPtz;
        public Guna2Panel pnlNombre;
        public bool duplicateprocess;
        internal bool reconnectionAttempt;
        public List<Osd> listaosd = new List<Osd>();
        //private Label _label;

        public bool refreshing { get; set; }
        public Boolean alimentando;

        private int frameCount = 0;
        private double fps = 0;
        private DateTime lastTime = DateTime.Now;
        Label lblpausa = new Label();

        public Reproductor()
        {
        }

        public Reproductor(string user, string pass, string ip, int col, int row, string nombre, int idcelda, int tipo, InterfaceCeldaCamara _interface, int idcamara, int prioridad, int canal, int idnvr, string displaypantalla, int estadotelemetria, int estadooverlay, InterfacePtz listenerptz, InterfaceTextoConsola listenertextoconsola, int transmisiontranscodificada)
        {
            this.DVRUserName = user;
            this.DVRPassword = pass;
            this.DVRIPAddress = ip;
            this.col = col;
            this.row = row;
            this.nombre = nombre;
            this.idcelda = idcelda;
            this.tipo = tipo;
            this.idcamara = idcamara;
            this.prioridad = prioridad;
            this.idnvr = idnvr;
            this.canal = canal;
            this.displaypantalla = displaypantalla;
            this.estadotelemetria = estadotelemetria;
            this.transmisiontranscodificada = transmisiontranscodificada;

            //this.EstadoOverlay= estadooverlay;
            ((System.ComponentModel.ISupportInitialize)(pictureBox)).BeginInit();
            pictureBox.AllowDrop = true;
            pictureBox.BackColor = Color.Black;
            pictureBox.Dock = DockStyle.Fill;
            pictureBox.Location = new System.Drawing.Point(4, 168);
            pictureBox.Name = "picture";
            pictureBox.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox.TabStop = false;
            pictureBox.MouseClick += new MouseEventHandler(pictureOnClick);
            pictureBox.MouseEnter += new EventHandler(pictureMouseEnter);
            pictureBox.MouseLeave += new EventHandler(pictureMouseLeave);
            pictureBox.ContextMenuStrip = this.contextMenuStrip;
            pictureBox.DoubleClick += pictureDoubleClick;
            pictureBox.MouseMove += pictureHover;
            pictureBox.SizeChanged += pictureSizeChanged;
            pictureBox.Paint += pictureBox_Paint;
            pictureBox.EnableDoubleBuferring();
            this.pictureBox.Image = null;
            ((System.ComponentModel.ISupportInitialize)(pictureBox)).EndInit();
            button.EnableDoubleBuferring();
            //m_lUserID = CHCNetSDK.NET_DVR_Login_V30(DVRIPAddress, DVRPortNumber, DVRUserName, DVRPassword, ref DeviceInfo); 
            lpPreviewInfo.hPlayWnd = pictureBox.Handle;

            //CHCNetSDK.NET_DVR_SetConnectTime(2000, 1);
            //CHCNetSDK.NET_DVR_SetReconnect(10000, 1);
            if (transmisiontranscodificada == 0)
            {
                lpPreviewInfo.dwStreamType = 1;
            }
            else
            {
                lpPreviewInfo.dwStreamType = (uint)transmisiontranscodificada;
            }
            lpPreviewInfo.dwLinkMode = 4;
            lpPreviewInfo.bBlocked = false;
            lpPreviewInfo.dwDisplayBufNum = 4;
            lpPreviewInfo.byProtoType = 1;
            lpPreviewInfo.byPreviewMode = 1;
            lpPreviewInfo.byVideoCodingType = 0;

            lpPreviewInfo.bPassbackRecord = false;
            lpPreviewInfo.byNPQMode = 1;

            if (RealData == null)
            {
                RealData = new CHCNetSDK.REALDATACALLBACK(RealDataCallBack);
            }

            this.listener = _interface;
            this.listenertextoconsola = listenertextoconsola; if (idnvr == 0)
            {
                lpPreviewInfo.lChannel = 1;
            }
            else
            {
                if (getNvrChannels(idnvr) > 32)
                {
                    lpPreviewInfo.lChannel = canal;
                }
                else
                {
                    lpPreviewInfo.lChannel = 32 + canal;
                }
            }
            contextMenuStrip.VisibleChanged += updateToolsTripInfo;
            cambiostream.MouseUp += changeStream;
            cambiostream.VisibleChanged += updateText;
            cambiostream.Text = "Cambiar a Primaria ";
            cerrarStream.Text = "Cerrar Stream";
            cerrarStream.MouseUp += closeStream;
            reiniciarstream.Text = "Reiniciar Stream";
            reiniciarstream.MouseUp += refreshStream;
            grabarStream.Text = "Grabar";
            grabarStream.MouseUp += recordStream;
            picStream.Text = "Capturar";
            picStream.MouseUp += snapshotStream;
            callPtz.Text = "Call PTZ";
            callPtz.MouseUp += callPtzFromCague;
            contextMenuStrip.Items.Add(cambiostream);
            contextMenuStrip.Items.Add(cerrarStream);
            contextMenuStrip.Items.Add(reiniciarstream);
            contextMenuStrip.Items.Add(grabarStream);
            contextMenuStrip.Items.Add(picStream);
            contextMenuStrip.Items.Add(callPtz);

            /////////////panel pricipal////////////////////
            panelOverlay = new FlowLayoutPanel();
            panelOverlay.BackColor = Color.FromArgb(32, 32, 32);
            panelOverlay.Width = 60;
            panelOverlay.Height = 60;
            panelOverlay.Padding = new Padding(2);
            panelOverlay.Location = new Point(0, 0);
            panelOverlay.Dock = DockStyle.Left;
            panelOverlay.BorderStyle = BorderStyle.None;
            panelOverlay.EnableDoubleBuferring();
            panelOverlay.MaximumSize = new Size(100, 0);
            panelOverlay.FlowDirection = FlowDirection.TopDown;

            /////////////BOTON LOCKED////////////////////
            btnLocked = new Guna2Button();
            btnLocked.Click += lockPanelOverlay;
            btnLocked.Cursor = Cursors.Hand;
            btnLocked.ImageAlign = HorizontalAlignment.Center;
            string imagePath = Path.Combine(Application.StartupPath, "images\\icons\\icons8-pin-96 (1).png");
            btnLocked.Image = Image.FromFile(imagePath);
            btnLocked.ImageSize = new Size(30, 30);
            btnLocked.Size = new Size(40, 40);
            btnLocked.BackColor = Color.FromArgb(32, 32, 32);
            btnLocked.FillColor = Color.FromArgb(48, 48, 48);
            btnLocked.BorderColor = Color.FromArgb(56, 56, 56);
            btnLocked.BorderThickness = 1;
            btnLocked.BorderRadius = 5;
            string imagePath1 = Path.Combine(Application.StartupPath, "images\\icons\\icons8-pin-96.png");
            btnLocked.HoverState.Image = Image.FromFile(imagePath1);
            btnLocked.CheckedState.Image = Image.FromFile(imagePath1);
            btnLocked.CheckedState.FillColor = Color.FromArgb(20, 20, 20);
            btnLocked.CheckedState.BorderColor = Color.FromArgb(0, 113, 197);

            /////////////BOTON STOP////////////////////
            btnStop = new Guna2Button();
            btnStop.Click += new System.EventHandler(closeStream);
            btnStop.Cursor = Cursors.Hand;
            btnStop.ImageAlign = HorizontalAlignment.Center;
            string imagePath2 = Path.Combine(Application.StartupPath, "images\\icons\\icons8-stop-96.png");
            btnStop.Image = Image.FromFile(imagePath2);
            btnStop.ImageSize = new Size(30, 30);
            btnStop.Size = new Size(40, 40);
            btnStop.BackColor = Color.FromArgb(32, 32, 32);
            btnStop.FillColor = Color.FromArgb(48, 48, 48);
            btnStop.BorderColor = Color.FromArgb(56, 56, 56);
            btnStop.BorderThickness = 1;
            btnStop.BorderRadius = 5;
            string imagePath3 = Path.Combine(Application.StartupPath, "images\\icons\\icons8-stop-96 (1).png");
            btnStop.HoverState.Image = Image.FromFile(imagePath3);
            btnStop.CheckedState.FillColor = Color.FromArgb(20, 20, 20);
            btnStop.CheckedState.BorderColor = Color.FromArgb(0, 113, 197);

            /////////////BOTON PICTURE////////////////////
            btnPic = new Guna2Button();
            btnPic.Cursor = Cursors.Hand;
            btnPic.ImageAlign = HorizontalAlignment.Center;
            string imagePath4 = Path.Combine(Application.StartupPath, "images\\icons\\icons8-unsplash-96.png");
            btnPic.Image = Image.FromFile(imagePath4);
            btnPic.ImageSize = new Size(30, 30);
            btnPic.Size = new Size(40, 40);
            btnPic.BackColor = Color.FromArgb(32, 32, 32);
            btnPic.FillColor = Color.FromArgb(48, 48, 48);
            btnPic.BorderColor = Color.FromArgb(70, 70, 70);
            btnPic.BorderThickness = 1;
            btnPic.BorderRadius = 5;
            string imagePath5 = Path.Combine(Application.StartupPath, "images\\icons\\icons8-unsplash-96 (1).png");
            btnPic.HoverState.Image = Image.FromFile(imagePath5);
            btnPic.Click += this.snapshotStreamStream;

            /////////////BOTON REC////////////////////
            btnRec = new Guna2Button();
            btnRec.Cursor = Cursors.Hand;
            btnRec.ImageAlign = HorizontalAlignment.Center;
            string imagePath6 = Path.Combine(Application.StartupPath, "images\\icons\\icons8-record-96.png");
            btnRec.Image = Image.FromFile(imagePath6);
            btnRec.ImageSize = new Size(30, 30);
            btnRec.Size = new Size(40, 40);
            btnRec.BackColor = Color.FromArgb(32, 32, 32);
            btnRec.FillColor = Color.FromArgb(48, 48, 48);
            btnRec.BorderColor = Color.FromArgb(56, 56, 56);
            btnRec.BorderThickness = 1;
            btnRec.BorderRadius = 5;
            string imagePath7 = Path.Combine(Application.StartupPath, "images\\icons\\icons8-record-96 (2).png");
            btnRec.HoverState.Image = Image.FromFile(imagePath7);
            btnRec.CheckedState.Image = Image.FromFile(imagePath7);
            btnRec.CheckedState.FillColor = Color.FromArgb(20, 20, 20);
            btnRec.CheckedState.BorderColor = Color.Red;
            btnRec.Click += this.makeRecordStreamStream;

            /////////////BOTON MAIN////////////////////
            btnMain = new Guna2Button();
            btnMain.MouseUp += changeStream;
            btnMain.Cursor = Cursors.Hand;
            btnMain.ImageAlign = HorizontalAlignment.Center;
            string imagePath8 = Path.Combine(Application.StartupPath, "images\\icons\\icons8-m-100.png");
            btnMain.Image = Image.FromFile(imagePath8);
            btnMain.ImageSize = new Size(20, 20);
            btnMain.Size = new Size(40, 40);
            btnMain.BackColor = Color.FromArgb(32, 32, 32);
            btnMain.FillColor = Color.FromArgb(48, 48, 48);
            btnMain.BorderColor = Color.FromArgb(56, 56, 56);
            btnMain.BorderThickness = 1;
            btnMain.BorderRadius = 5;
            string imagePath9 = Path.Combine(Application.StartupPath, "images\\icons\\icons8-m-100 (2).png");
            btnMain.HoverState.Image = Image.FromFile(imagePath9);
            btnMain.CheckedState.Image = Image.FromFile(imagePath9);
            btnMain.CheckedState.FillColor = Color.FromArgb(20, 20, 20);
            btnMain.CheckedState.BorderColor = Color.FromArgb(0, 113, 197);
            btnMain.Enabled = true;

            /////////////BOTON SUB////////////////////
            btnSub = new Guna2Button();
            btnSub.MouseUp += changeStream;
            btnSub.Cursor = Cursors.Hand;
            btnSub.ImageAlign = HorizontalAlignment.Center;
            string imagePath10 = Path.Combine(Application.StartupPath, "images\\icons\\icons8-s-100.png");
            btnSub.Image = Image.FromFile(imagePath10);
            btnSub.ImageSize = new Size(20, 20);
            btnSub.Size = new Size(40, 40);
            btnSub.BackColor = Color.FromArgb(32, 32, 32);
            btnSub.FillColor = Color.FromArgb(48, 48, 48);
            btnSub.BorderColor = Color.FromArgb(56, 56, 56);
            btnSub.BorderThickness = 1;
            btnSub.BorderRadius = 5;
            string imagePath11 = Path.Combine(Application.StartupPath, "images\\icons\\icons8-s-100 (2).png");
            btnSub.HoverState.Image = Image.FromFile(imagePath11);
            btnSub.CheckedState.Image = Image.FromFile(imagePath11);
            btnSub.CheckedState.FillColor = Color.FromArgb(20, 20, 20);
            btnSub.CheckedState.BorderColor = Color.FromArgb(0, 113, 197);
            btnSub.Enabled = false;

            ///////////////////////////////////////////////////
            
            btnCallPtz = new Guna2Button();
            btnCallPtz.MouseUp += callPtzFromCague;
            btnCallPtz.Cursor = Cursors.Hand;
            btnCallPtz.ImageAlign = HorizontalAlignment.Center;
            string imagePath14= Path.Combine(Application.StartupPath, "images\\icons\\icons8-ptz-camera-96.png");
            btnCallPtz.Image = Image.FromFile(imagePath14);
            btnCallPtz.ImageSize = new Size(20, 20);
            btnCallPtz.Size = new Size(40, 40);
            btnCallPtz.BackColor = Color.FromArgb(32, 32, 32);
            btnCallPtz.FillColor = Color.FromArgb(48, 48, 48);
            btnCallPtz.BorderColor = Color.FromArgb(56, 56, 56);
            btnCallPtz.BorderThickness = 1;
            btnCallPtz.BorderRadius = 5;
            string imagePath15 = Path.Combine(Application.StartupPath, "images\\icons\\icons8-ptz-camera-90.png");
            btnCallPtz.HoverState.Image = Image.FromFile(imagePath15);
            btnCallPtz.CheckedState.Image = Image.FromFile(imagePath15);
            btnCallPtz.CheckedState.FillColor = Color.FromArgb(20, 20, 20);
            btnCallPtz.CheckedState.BorderColor = Color.FromArgb(0, 113, 197);
            btnCallPtz.Enabled = true;

            paneldesconexion.BackColor = Color.FromArgb(32, 32, 32);
            paneldesconexion.Dock = DockStyle.Fill;
            paneldesconexion.Padding = new Padding(10);

            Panel pnlSup = new Panel();
            pnlSup.Dock = DockStyle.Top;
            pnlSup.Height = 80;
            pnlSup.Padding = new Padding(10);

            lblDesconexion.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            lblDesconexion.ForeColor = Color.FromArgb(0, 113, 197);
            lblDesconexion.Text = "";
            lblDesconexion.TextAlign = ContentAlignment.TopCenter;
            lblDesconexion.AutoSize = true;
            lblDesconexion.FlatStyle = FlatStyle.Flat;

            lblTituloCamara.Font = new Font("Segoe UI", 28, FontStyle.Regular);
            lblTituloCamara.ForeColor = Color.Silver;
            lblTituloCamara.Text = "";
            lblTituloCamara.TextAlign = ContentAlignment.TopCenter;
            lblTituloCamara.AutoSize = true;
            lblTituloCamara.FlatStyle = FlatStyle.Flat;
            lblTituloCamara.Dock = DockStyle.Fill;

            btnClose = new Guna2Button();
            btnClose.Click += new System.EventHandler(closeStream);
            btnClose.Cursor = Cursors.Hand;
            btnClose.ImageAlign = HorizontalAlignment.Center;
            string imagePath12 = Path.Combine(Application.StartupPath, "images\\icons\\icons8-stop-96.png");
            btnClose.Image = Image.FromFile(imagePath12);
            btnClose.ImageSize = new Size(50, 50);
            btnClose.Size = new Size(60, 60);
            btnClose.BackColor = Color.FromArgb(32, 32, 32);
            btnClose.FillColor = Color.FromArgb(48, 48, 48);
            btnClose.BorderColor = Color.FromArgb(56, 56, 56);
            btnClose.BorderThickness = 1;
            btnClose.BorderRadius = 5;
            string imagePath13 = Path.Combine(Application.StartupPath, "images\\icons\\icons8-stop-96 (1).png");
            btnClose.HoverState.Image = Image.FromFile(imagePath13);
            btnClose.CheckedState.FillColor = Color.FromArgb(20, 20, 20);
            btnClose.CheckedState.BorderColor = Color.FromArgb(0, 113, 197);
            btnClose.Dock = DockStyle.Left;
            lblTituloCamara.Controls.Add(btnClose);
            pnlSup.Controls.Add(lblTituloCamara);
            pnlSup.Controls.Add(btnClose);
            paneldesconexion.Controls.Add(pnlSup);
            paneldesconexion.Controls.Add(lblDesconexion);
            paneldesconexion.Visible = false;
            pictureBox.Controls.Add(paneldesconexion);
            pnlNombre = new Guna2Panel();
            pnlNombre.BackColor = Color.FromArgb(32, 32, 32);
            pnlNombre.BorderRadius = 5;
            pnlNombre.BorderColor = Color.FromArgb(0, 113, 197);
            pnlNombre.Padding = new Padding(5);
            Label lblNombre = new Label();
            lblNombre.Text = this.nombre;
            lblNombre.Dock = DockStyle.Fill;
            lblNombre.TextAlign = ContentAlignment.MiddleCenter;
            lblNombre.Font = new Font("Roboto Cn", 12);
            lblNombre.ForeColor = Color.White;
            pnlNombre.Controls.Add(lblNombre);
            pnlNombre.Dock = DockStyle.Top;
            pnlNombre.Height = 40;
            panelOverlay.Controls.Add(btnSub);
            panelOverlay.Controls.Add(btnMain);
            panelOverlay.Controls.Add(btnRec);
            panelOverlay.Controls.Add(btnPic);
            panelOverlay.Controls.Add(btnStop);
            panelOverlay.Controls.Add(btnLocked);
            panelOverlay.Controls.Add(btnCallPtz);
            panelOverlay.Name = "topOverlay";
            pictureBox.Controls.Add(panelOverlay);
            pictureBox.Controls.Add(pnlNombre);
            if (EstadoOverlay == 1)
            {
                panelOverlay.Visible = true;
                pnlNombre.Visible = true;
                this.panellocked = true;
                btnLocked.Checked = true;
            }
            else
            {
                panelOverlay.Visible = false;
                pnlNombre.Visible = false;
                this.panellocked = false;
                btnLocked.Checked = false;
            }
            this.listenerptz = listenerptz;
            timer.Elapsed += new ElapsedEventHandler(updateRecordCounter);
            timer.Interval = 1000;
            timer.Enabled = true;
            lblpausa = new Label();
            lblpausa.AutoSize = true;
            lblpausa.Font = new Font("Arial", 24, FontStyle.Bold);
            lblpausa.Text = "   PAUSED  ";
            Color fontcolor = Color.Yellow;
            Color backcolor = Color.Black;
            lblpausa.ForeColor = fontcolor;
            lblpausa.BackColor = backcolor;
            SetMenuFont(contextMenuStrip, new System.Drawing.Font("Arial", 13, System.Drawing.FontStyle.Regular));
        }
        private void SetMenuFont(ContextMenuStrip menu, System.Drawing.Font font)
        {
            foreach (ToolStripItem item in menu.Items)
            {
                item.Font = font;  // Cambia la fuente de cada item del menú
            }
        }


        private int getNvrChannels(int idnvr)
        {
            return this.listener.getChannel(idnvr);
        }

        public void PauseLabel(int estado)
        {
            if (estado == 1)
            {
                lblpausa.Location = new Point((pictureBox.Width / 2) - lblpausa.Width, (pictureBox.Height / 2) - lblpausa.Height);
                this.pictureBox.Controls.Add(lblpausa);
            }
            else
            {
                this.pictureBox.Controls.Remove(lblpausa);
            }
            this.Stop();
        }

        private void updateText(object sender, EventArgs e)
        {
            if (lpPreviewInfo.dwStreamType == 0)
            {
                cambiostream.Text = "Cambiar a Primaria ";
            }
            else
            {
                cambiostream.Text = "Cambiar a Secundaria";
            }
        }

        private void makeRecordStreamStream(object sender, EventArgs e)
        {
            this.makeRecordStream();
        }

        private void snapshotStreamStream(object sender, EventArgs e)
        {
            this.makeSnapshotStream();
        }

        private void updateRecordCounter(object sender, ElapsedEventArgs e)
        {
            if (this.m_bRecord)
            {
                this.recordcounter++;
            }
            else
            {
                this.recordcounter = 0;
                Console.WriteLine("recording stoped by user");
                timer.Stop();
            }
            if (this.recordcounter >= 300)
            {
                if (CHCNetSDK.NET_DVR_StopSaveRealData(m_lRealHandle))
                {
                    m_bRecord = false;
                    Console.WriteLine("recording stoped");
                    timer.Stop();
                }
            }
        }

        public void changeStream(object sender, MouseEventArgs e)
        {
            if (transmisiontranscodificada == 0)
            {
                this.listenertextoconsola.setDataConsola("Cambio stream camara: " + this.nombre);
                if (lpPreviewInfo.dwStreamType == 0)
                {
                    lpPreviewInfo.dwStreamType = 1;
                    m_lRealHandle = CHCNetSDK.NET_DVR_RealPlay_V40(m_lUserID, ref lpPreviewInfo, RealData, pUser);
                    this.notprimary = true;
                    btnMain.Enabled = true;
                    btnSub.Enabled = false;
                }
                else
                {
                    lpPreviewInfo.dwStreamType = 0;
                    m_lRealHandle = CHCNetSDK.NET_DVR_RealPlay_V40(m_lUserID, ref lpPreviewInfo, RealData, pUser);
                    this.notprimary = false;
                    btnMain.Enabled = false;
                    btnSub.Enabled = true;
                }
            }
        }

        public void snapshotStream(object sender, MouseEventArgs e)
        {
            makeSnapshotStream();
        }

        private void callPtzFromCague(object sender, MouseEventArgs e)
        {
            makeCallPtzFromCague();
        }

        private void makeCallPtzFromCague()
        {
            this.listenerptz.callPtzFromCamera(this.idcamara);
        }

        int oldsnapshotstream = 0;
        private void makeSnapshotStream()
        {
            int lChannel = this.canal + 32;
            CHCNetSDK.NET_DVR_JPEGPARA lpJpegPara = new CHCNetSDK.NET_DVR_JPEGPARA();
            lpJpegPara.wPicQuality = 0;
            lpJpegPara.wPicSize = 0xff;
            string sJpegPicFileName;
            DateTime date = DateTime.Now;
            sJpegPicFileName = this.nombre + "_" + date + ".jpg";
            sJpegPicFileName = sJpegPicFileName.Replace(" ", "-");
            sJpegPicFileName = sJpegPicFileName.Replace(":", "_");
            sJpegPicFileName = @"C:\OmnivmsCaptures\" + sJpegPicFileName;
            Boolean result = CHCNetSDK.NET_DVR_CaptureJPEGPicture(m_lUserID, lChannel, ref lpJpegPara, sJpegPicFileName);
            this.listenertextoconsola.setDataConsola("Screenshot stream camara: " + this.nombre);
        }

        public void recordStream(object sender, MouseEventArgs e)
        {
            makeRecordStream();
        }

        int oldrecordstream = 0;
        private void makeRecordStream()
        {
            //the path and file name to save
            string sVideoFileName;
            DateTime date = DateTime.Now;
            sVideoFileName = this.nombre + "_" + date + ".mp4";
            sVideoFileName = sVideoFileName.Replace(" ", "-");
            sVideoFileName = sVideoFileName.Replace(":", "_");
            sVideoFileName = @"C:\OmnivmsVideos\" + sVideoFileName;
            if (m_bRecord == false)
            {
                //Make one key frame
                Boolean loged = CHCNetSDK.NET_DVR_MakeKeyFrame(m_lUserID, this.canal + 32);
                if (loged)
                {
                    oldrecordstream = (int)lpPreviewInfo.dwStreamType;
                    this.lpPreviewInfo.dwStreamType = 0;
                    try
                    {
                        m_lRealHandle = CHCNetSDK.NET_DVR_RealPlay_V40(m_lUserID, ref lpPreviewInfo, RealData, pUser);
                        if (CHCNetSDK.NET_DVR_SaveRealData(m_lRealHandle, sVideoFileName))
                        {
                            m_bRecord = true;
                            btnRec.Checked = true;
                            this.cambiostream.Enabled = false;
                            this.timer.Start();
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex.Message);
                    }
                }
            }
            else
            {
                //Stop recording
                if (CHCNetSDK.NET_DVR_StopSaveRealData(m_lRealHandle))
                {
                    if (oldrecordstream != this.lpPreviewInfo.dwStreamType)
                    {
                        try
                        {
                            this.lpPreviewInfo.dwStreamType = (uint)oldrecordstream;
                            m_lRealHandle = CHCNetSDK.NET_DVR_RealPlay_V40(m_lUserID, ref lpPreviewInfo, RealData, pUser);
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine(ex.Message);
                        }
                    }
                    this.cambiostream.Enabled = true;
                    m_bRecord = false;
                    btnRec.Checked = false;
                }
            }
            this.listenertextoconsola.setDataConsola("Record stream camara: " + this.nombre);
        }

        private void refreshStream(object sender, MouseEventArgs e)
        {
            CHCNetSDK.NET_DVR_RefreshPlay(m_lRealHandle);
            this.listenertextoconsola.setDataConsola("Refresco manual stream camara: " + this.nombre);
        }

        public void cerrarStreamMethod()
        {
            this.m_bRecord = false;
            this.listener.CloseStream(this.idcelda);
        }

        private void pictureSizeChanged(object sender, EventArgs e)
        {
            this.resized = true;
        }

        private void pictureBox_Paint(object sender, PaintEventArgs e)
        {
        }

        private void lockPanelOverlay(object sender, EventArgs e)
        {
            if (!this.btnLocked.Checked)
            {
                btnLocked.Checked = true;
                manager.updateOverlayStatus(this.displaypantalla, this.idcelda, this.idcamara, 1);
            }
            else
            {
                btnLocked.Checked = false;
                manager.updateOverlayStatus(this.displaypantalla, this.idcelda, this.idcamara, 0);
            }
        }


        private void updateToolsTripInfo(object sender, EventArgs e)
        {
            if (lpPreviewInfo.dwStreamType == 0)
            {
                cambiostream.Text = "Cambiar a Secundaria";
            }
            else
            {
                cambiostream.Text = "Cambiar a Primaria";
            }
        }

        private void setRotate(object sender, EventArgs e)
        {
            // does not work
            Matrix matrix = new Matrix();
            matrix.Rotate((float)25);
        }

        private void pictureHover(object sender, EventArgs e)
        {
            pictureBox.Cursor = Cursors.Hand;
            this.panelOverlay.Visible = true;
            listener.showCameraTelemetrie(this.idcelda);
        }

        private void pictureDoubleClick(object sender, EventArgs e)
        {
            maximizeStream();
        }

        public void maximizeStream()
        {
            try
            {
                if (this.transmisiontranscodificada == 0)
                {
                    if (lpPreviewInfo.dwStreamType != 0)
                    {
                        lpPreviewInfo.dwStreamType = 0;
                        m_lRealHandle = CHCNetSDK.NET_DVR_RealPlay_V40(m_lUserID, ref lpPreviewInfo, RealData, pUser);
                        this.notprimary = true;
                        this.listenertextoconsola.setDataConsola("Maximizando stream camara: " + this.nombre);
                    }
                    else
                    {
                        if (notprimary)
                        {
                            lpPreviewInfo.dwStreamType = 1;
                            m_lRealHandle = CHCNetSDK.NET_DVR_RealPlay_V40(m_lUserID, ref lpPreviewInfo, RealData, pUser);
                            notprimary = false;
                            this.listenertextoconsola.setDataConsola("Minimizando manual stream camara: " + this.nombre);
                        }
                    }
                }
            }
            catch (Exception)
            {
                Console.WriteLine("error maximize stream");
            }
            this.listener.fullScreenCamera(this.idcelda);
        }

        private void closeStream(object sender, EventArgs e)
        {
            this.m_bRecord = false;
            this.listener.CloseStream(this.idcelda);
            this.listenertextoconsola.setDataConsola("Cierre stream camara: " + this.nombre);
        }

        private void pictureMouseLeave(object sender, EventArgs e)
        {
            pictureBox.Cursor = Cursors.Default;
        }

        private void pictureMouseEnter(object sender, EventArgs e)
        {
            this.panelOverlay.Visible = true;
            this.pnlNombre.Visible = true;
            listener.hideOtherCamerasControls(this.idcelda);
        }

        private void pictureOnClick(object sender, MouseEventArgs e)
        {
            Console.WriteLine("picture clicked");
            this.listener.setFocusFromMaximized();
            this.listenerptz.PaintCelda(this.idcelda, this.idcamara, this.displaypantalla);
        }
        public void closestreamdesconectado()
        {
            this.listener.CloseStream(this.idcelda);
        }

        public void RealDataCallBack(Int32 lRealHandle, UInt32 dwDataType, IntPtr pBuffer, UInt32 dwBufSize, IntPtr pUser)
        {
            //CalculateFPS();
            try
            {
                this.counterConnection = 1;
                if (this.m_lRealHandle != -1)
                {
                    if (lRealHandle != this.m_lRealHandle && !duplicateprocess && !this.refreshing)
                    {
                        this.Oldm_lRealHandle = lRealHandle;
                        this.duplicateprocess = true;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("error in realdatacallback: " + ex.Message);
            }
        }

        Boolean closingoldstream;
        public bool pausa;

        public void forceCloseDuplicatedStream()
        {
            if (duplicateprocess)
            {
                if (!closingoldstream)
                {
                    closingoldstream = true;
                    try
                    {
                        Boolean oldstreamended = false;
                        Console.WriteLine("closing duplicated stream celda: " + this.idcelda);
                        oldstreamended = CHCNetSDK.NET_DVR_StopRealPlay(Oldm_lRealHandle);
                        if (oldstreamended)
                        {
                            Console.WriteLine("old handler : " + this.Oldm_lRealHandle + ", ended celda: " + this.idcelda);
                            duplicateprocess = false;
                            closingoldstream = false;
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex.ToString());
                    }
                }
            }
        }

        Boolean repr;
        public void Play()
        {
            try
            {
                if (this.cameraDisconected)
                {
                    if (this.pictureBox.Image == null)
                    {
                        this.pictureBox.Image = Image.FromFile(disconnectedImage); // Carga la imagen
                    }
                    int m_lRealHandle = CHCNetSDK.NET_DVR_RealPlay_V40(m_lUserID, ref lpPreviewInfo, RealData, pUser);
                    if (this.m_lRealHandle != -1)
                    {
                        this.Oldm_lRealHandle = this.m_lRealHandle;
                        this.duplicateprocess = true;                    
                    }
                    if (m_lRealHandle != -1)
                    {
                        this.m_lRealHandle = m_lRealHandle;
                    }
                }
                else
                {
                    m_lRealHandle = CHCNetSDK.NET_DVR_RealPlay_V40(m_lUserID, ref lpPreviewInfo, RealData, pUser);
                    if (m_lRealHandle == -1)
                    {
                        int iLastErr = (int)CHCNetSDK.NET_DVR_GetLastError();
                        Console.WriteLine("error play camera " + iLastErr);
                        this.pictureBox.Image = Image.FromFile(disconnectedImage); // Carga la imagen
                    }
                    else
                    {
                        if (this.pictureBox.Image != null)
                        {
                            this.pictureBox.Image = null;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        public void Login()
        {
            try
            {
                m_lUserID = CHCNetSDK.NET_DVR_Login_V30(DVRIPAddress, DVRPortNumber, DVRUserName, DVRPassword, ref DeviceInfo);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error conectando camara " + this.nombre + " ErrR:" + ex);
            }
        }

        public void Stop()
        {
            try
            {
                CHCNetSDK.NET_DVR_StopRealPlay(m_lRealHandle);
                m_lRealHandle = -1;
                Console.WriteLine("Closed " + 2);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                this.listenertextoconsola.setDataConsola("Detencion stream camara: " + this.nombre);
            }
        }

        public void ptzMoveUpStart(int speed)
        {
            CHCNetSDK.NET_DVR_PTZControlWithSpeed(m_lRealHandle, CHCNetSDK.TILT_UP, 0, (uint)speed);
        }

        public void ptzMoveUpStop()
        {
            CHCNetSDK.NET_DVR_PTZControlWithSpeed(m_lRealHandle, CHCNetSDK.TILT_UP, 1, (uint)0);
        }

        public void ptzMoveDownStart(int speed)
        {
            CHCNetSDK.NET_DVR_PTZControlWithSpeed(m_lRealHandle, CHCNetSDK.TILT_DOWN, 0, (uint)speed);
        }

        public void ptzMoveDownStop()
        {
            CHCNetSDK.NET_DVR_PTZControlWithSpeed(m_lRealHandle, CHCNetSDK.TILT_DOWN, 1, (uint)0);
        }

        public void ptzMoveLeftStart(int speed)
        {
            CHCNetSDK.NET_DVR_PTZControlWithSpeed(m_lRealHandle, CHCNetSDK.PAN_LEFT, 0, (uint)speed);
        }

        public void ptzMoveLeftStop()
        {
            CHCNetSDK.NET_DVR_PTZControlWithSpeed(m_lRealHandle, CHCNetSDK.PAN_LEFT, 1, (uint)0);
        }

        public void ptzMoveRightStart(int speed)
        {
            CHCNetSDK.NET_DVR_PTZControlWithSpeed(m_lRealHandle, CHCNetSDK.PAN_RIGHT, 0, (uint)speed);
        }

        public void ptzMoveRightStop()
        {
            CHCNetSDK.NET_DVR_PTZControlWithSpeed(m_lRealHandle, CHCNetSDK.PAN_RIGHT, 1, (uint)0);
        }

        public void ptzZoomInStart(int speed)
        {
            CHCNetSDK.NET_DVR_PTZControlWithSpeed(m_lRealHandle, CHCNetSDK.ZOOM_IN, 0, (uint)speed);
        }

        public void ptzZoomInStop()
        {
            CHCNetSDK.NET_DVR_PTZControlWithSpeed(m_lRealHandle, CHCNetSDK.ZOOM_IN, 1, (uint)0);
        }

        public void ptzZoomOutStart(int speed)
        {
            CHCNetSDK.NET_DVR_PTZControlWithSpeed(m_lRealHandle, CHCNetSDK.ZOOM_OUT, 0, (uint)speed);
        }

        public void ptzZoomOutStop()
        {
            CHCNetSDK.NET_DVR_PTZControlWithSpeed(m_lRealHandle, CHCNetSDK.ZOOM_OUT, 1, (uint)0);
        }

        public void ptzActivateWiperStart()
        {
            CHCNetSDK.NET_DVR_PTZControlWithSpeed(m_lRealHandle, CHCNetSDK.WIPER_PWRON, 0, 0);
        }

        public void ptzActivateWiperStop()
        {
            CHCNetSDK.NET_DVR_PTZControlWithSpeed(m_lRealHandle, CHCNetSDK.WIPER_PWRON, 1, 0);
        }

        public void ptzMoveUpLeftStart(int speed)
        {
            CHCNetSDK.NET_DVR_PTZControl(m_lRealHandle, CHCNetSDK.UP_LEFT, 0);
        }

        public void ptzMoveUpLeftStop()
        {
            CHCNetSDK.NET_DVR_PTZControl(m_lRealHandle, CHCNetSDK.UP_LEFT, 1);
        }

        public void ptzMoveUpRightStart(int speed)
        {
            CHCNetSDK.NET_DVR_PTZControl(m_lRealHandle, CHCNetSDK.UP_RIGHT, 0);
        }

        public void ptzMoveUpRightStop()
        {
            CHCNetSDK.NET_DVR_PTZControl(m_lRealHandle, CHCNetSDK.UP_RIGHT, 1);
        }

        public void ptzMoveDownLeftStart(int speed)
        {
            CHCNetSDK.NET_DVR_PTZControl(m_lRealHandle, CHCNetSDK.DOWN_LEFT, 0);
        }

        public void ptzMoveDownLeftStop()
        {
            CHCNetSDK.NET_DVR_PTZControl(m_lRealHandle, CHCNetSDK.DOWN_LEFT, 1);
        }

        public void ptzMoveDownRightStart(int speed)
        {
            CHCNetSDK.NET_DVR_PTZControl(m_lRealHandle, CHCNetSDK.DOWN_RIGHT, 0);
        }

        public void ptzMoveDownRightStop()
        {
            CHCNetSDK.NET_DVR_PTZControl(m_lRealHandle, CHCNetSDK.DOWN_RIGHT, 1);
        }

        public void ptzLightsOn()
        {
            CHCNetSDK.NET_DVR_PTZControl(m_lRealHandle, CHCNetSDK.LIGHT_PWRON, 0);
        }

        public void ptzLightsOff()
        {
            CHCNetSDK.NET_DVR_PTZControl(m_lRealHandle, CHCNetSDK.LIGHT_PWRON, 1);
        }

        public void ptzFocusInStart()
        {
            CHCNetSDK.NET_DVR_PTZControl(m_lRealHandle, CHCNetSDK.FOCUS_FAR, 0);
        }

        public void ptzFocusInStop()
        {
            CHCNetSDK.NET_DVR_PTZControl(m_lRealHandle, CHCNetSDK.FOCUS_FAR, 1);
        }

        public void ptzFocusOutStart()
        {
            CHCNetSDK.NET_DVR_PTZControl(m_lRealHandle, CHCNetSDK.FOCUS_NEAR, 0);
        }

        public void ptzFocusOutStop()
        {
            CHCNetSDK.NET_DVR_PTZControl(m_lRealHandle, CHCNetSDK.FOCUS_NEAR, 1);
        }

        internal void Logout()
        {
            if (m_lUserID != -1)
            {
                CHCNetSDK.NET_DVR_Logout(m_lUserID);
            }
        }

        internal void hideControls()
        {
            if (!btnLocked.Checked)
            {
                if (this.panelOverlay.Visible)
                {
                    this.panelOverlay.Visible = false;
                    this.pnlNombre.Visible = false;
                }
            }
        }

        internal void fixImage()
        {
            this.listener.refreshReproductor(this.idcelda);
        }

        internal void removePlayer()
        {
            this.pictureBox.Parent.Controls.Remove(this.pictureBox);
        }

        internal void RefreshStream()
        {
            if (!this.m_bRecord)
            {
                try
                {
                    this.refreshing = true;
                    Console.WriteLine("Refreshing stream");
                    int previoushandler = m_lRealHandle;
                    m_lRealHandle = CHCNetSDK.NET_DVR_RealPlay_V40(m_lUserID, ref lpPreviewInfo, RealData, pUser);
                    try
                    {
                        Boolean oldstreamended = false;
                        Console.WriteLine("closing old stream " + this.idcelda);
                        oldstreamended = CHCNetSDK.NET_DVR_StopRealPlay(previoushandler);
                        if (oldstreamended)
                        {
                            Console.WriteLine("old handler : " + previoushandler + ", ended celda: " + this.idcelda);
                            this.listenertextoconsola.setDataConsola("old handler : " + previoushandler + ", ended celda: " + this.idcelda);
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex.ToString());
                    }
                    this.refreshing = false;

                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                    this.listenertextoconsola.setDataConsola("Error RefreshStream: " + ex);
                }
            }
        }

        internal void añadirOsd(Osd incomingosd)
        {
            Boolean osdfinded = false;
            foreach (Osd osd in this.listaosd)
            {
                if (incomingosd.id == osd.id)
                {
                    osdfinded = true;
                    break;
                }
            }
            if (!osdfinded)
            {
                Osd newosd = new Osd();
                newosd.id = incomingosd.id;
                newosd.x = 0;
                newosd.y = 0;
                Console.WriteLine("add osd " + newosd.id);
                this.listaosd.Add(newosd);
                this.pictureBox.Controls.Add(this.listaosd[listaosd.Count - 1].label);
            }
        }

        internal void adjustOsd(Osd incomingosd)
        {
            foreach (Osd osds in this.listaosd)
            {
                if (incomingosd.id == osds.id)
                {
                    if (incomingosd.activo)
                    {
                        if (!osds.label.Visible)
                        {
                            osds.label.Visible = true;
                        }
                    }
                    else
                    {
                        if (osds.label.Visible)
                        {
                            osds.label.Visible = false;
                        }
                    }
                    if (!osds.label.Text.Equals(incomingosd.texto))
                    {
                        osds.label.Text = incomingosd.texto;
                    }
                    if (incomingosd.x != osds.x || this.resized)
                    {
                        //ajustar posicion x
                        float porcentajexincomingosd = incomingosd.getOsdXPercentage();
                        float widthpicture = this.pictureBox.Width;
                        float nuevaposicion = (porcentajexincomingosd * widthpicture) / 100;
                        osds.label.Location = new Point((int)nuevaposicion, osds.label.Location.Y);
                        osds.x = incomingosd.x;
                        counterrezise++;
                    }
                    if (incomingosd.y != osds.y || this.resized)
                    {
                        //ajustar posicion y
                        float porcentajeyincomingosd = incomingosd.getOsdYPercentage();
                        float heightpicture = this.pictureBox.Height;
                        float nuevaposicion = (porcentajeyincomingosd * heightpicture) / 100;
                        osds.label.Location = new Point(osds.label.Location.X, (int)nuevaposicion);
                        osds.y = incomingosd.y;
                        counterrezise++;
                    }

                    if (!incomingosd.fuente.Equals(osds.fuente) || !incomingosd.estilo.Equals(osds.estilo) || incomingosd.tamaño != osds.tamaño)
                    {
                        FontStyle fontStyle = new FontStyle();
                        if (incomingosd.estilo.Equals("Normal"))
                        {
                            fontStyle = FontStyle.Regular;
                        }
                        else
                        {
                            fontStyle = FontStyle.Bold;
                        }
                        Font font = new Font(incomingosd.fuente, incomingosd.tamaño, fontStyle);
                        osds.label.Font = font;
                        osds.fuente = incomingosd.fuente;
                        osds.estilo = incomingosd.estilo;
                        osds.tamaño = incomingosd.tamaño;
                    }
                    if (!incomingosd.colorfondo.Equals(osds.colorfondo) || !incomingosd.colorfuente.Equals(osds.colorfuente))
                    {
                        int[] rgbnumbersfont = Array.ConvertAll(incomingosd.colorfuente.Split(","), int.Parse);
                        int[] rgbnumbersback = Array.ConvertAll(incomingosd.colorfondo.Split(","), int.Parse);
                        Color fontcolor = Color.FromArgb(rgbnumbersfont[0], rgbnumbersfont[1], rgbnumbersfont[2], rgbnumbersfont[3]);
                        Color backcolor = Color.FromArgb(rgbnumbersback[0], rgbnumbersback[1], rgbnumbersback[2], rgbnumbersback[3]);
                        osds.label.ForeColor = fontcolor;
                        osds.label.BackColor = backcolor;
                        osds.colorfuente = incomingosd.colorfuente;
                        osds.colorfondo = incomingosd.colorfondo;
                    }

                    //check if label is longer than picturebox
                    int width = this.pictureBox.Width;
                    int osdwidth = osds.label.Width;
                    int osdlocationx = osds.label.Location.X;
                    int widthrest = osdwidth + osdlocationx;
                    if (widthrest > width)
                    {
                        //el label esta fuera del picturebox
                        int diferencia = widthrest - width;
                        osds.label.Location = new Point(osds.label.Location.X - diferencia, osds.label.Location.Y);
                    }
                    //check if label is longer than picturebox
                    int height = this.pictureBox.Height;
                    int osdheight = osds.label.Height;
                    int osdlocationy = osds.label.Location.Y;
                    int heightrest = osdheight + osdlocationy;
                    if (heightrest > height)
                    {
                        //el label esta fuera del picturebox
                        int diferencia = heightrest - height;
                        osds.label.Location = new Point(osds.label.Location.X, osds.label.Location.Y - diferencia);
                    }
                    if (counterrezise >= 10)
                    {
                        this.resized = false;
                        counterrezise = 0;
                    }
                }
            }
        }

        internal void ptzMovePreset(int preset)
        {
            if (preset != 0)
            {
                Console.WriteLine("preset called");
                int PreSetNo = preset;
                if (this.idnvr == 0)
                {
                    Boolean result = CHCNetSDK.NET_DVR_PTZPreset_Other(m_lUserID, 1, CHCNetSDK.GOTO_PRESET, (UInt32)(preset));
                    if (!result)
                    {
                        int iLastErr = (int)CHCNetSDK.NET_DVR_GetLastError();
                        Console.WriteLine("error preset");
                    }
                }
                else
                {
                    Boolean result = CHCNetSDK.NET_DVR_PTZPreset(this.m_lRealHandle, CHCNetSDK.GOTO_PRESET, (UInt32)(preset));
                    if (!result)
                    {
                        int iLastErr = (int)CHCNetSDK.NET_DVR_GetLastError();
                        Console.WriteLine("error preset");
                    }
                }
                this.listenertextoconsola.setDataConsola("Preset camara: " + this.nombre + " preset");
            }
        }

        internal void updatePreviewConnectionConfig()
        {
            lpPreviewInfo.lChannel = 32 + this.canal;
        }

        internal void setPreset(int preSetNo)
        {
            if (this.idnvr != 0)
            {
                if (!CHCNetSDK.NET_DVR_PTZPreset_Other(this.m_lUserID, this.canal + 32, CHCNetSDK.SET_PRESET, (uint)preSetNo))
                {
                    uint iLastErr = CHCNetSDK.NET_DVR_GetLastError();
                    Console.WriteLine("Error seteando datos de preset");
                }
            }
            else
            {
                if (!CHCNetSDK.NET_DVR_PTZPreset_Other(this.m_lUserID, -1, CHCNetSDK.SET_PRESET, (uint)preSetNo))
                {
                    uint iLastErr = CHCNetSDK.NET_DVR_GetLastError();
                    Console.WriteLine("Error seteando datos de preset");
                }
            }
        }
    }
}
