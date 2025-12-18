using PTZManagement.Clases;
using PTZManagement.ControladoresDB;
using PTZManagement.Interfaces;
using System;
using System.Windows.Forms;

namespace PTZManagement.Componentes
{
    internal partial class FloatingPtzControl : Form
    {
        public InterfacePtz listener;
        int speed = 0;
        int idcamara;
        int idcelda;
        string display;

        //Boolean streaming = false;
        int[] presets = new int[25];
        Camara camara = new Camara();
        LoginNvr login = new LoginNvr();
        //int idstream;
        public CHCNetSDK.NET_DVR_PREVIEWINFO lpPreviewInfo = new CHCNetSDK.NET_DVR_PREVIEWINFO();
        public CHCNetSDK.REALDATACALLBACK RealData = null;
        public IntPtr pUser = new IntPtr();
        public Int32 m_lRealHandle = -1;

        public Boolean notreproductor;
        public FloatingPtzControl()
        {
            InitializeComponent();
            this.TopMost = true;
            this.speed = this.trackBar1.Value;

            for (int i = 0; i < 25; i++)
            {
                presets[i] = i + 1;
            }

            this.pictureBox1.Image = null;
            lpPreviewInfo.hPlayWnd = this.pictureBox1.Handle;
            lpPreviewInfo.dwStreamType = 1;
            lpPreviewInfo.dwLinkMode = 4;
            lpPreviewInfo.bBlocked = false;
            lpPreviewInfo.dwDisplayBufNum = 49;
            lpPreviewInfo.byProtoType = 1;
            lpPreviewInfo.byPreviewMode = 1;
            lpPreviewInfo.byVideoCodingType = 0;
            lpPreviewInfo.bPassbackRecord = true;
            pUser = new IntPtr();
            RealData = new CHCNetSDK.REALDATACALLBACK(RealDataCallBack);
        }

        private void RealDataCallBack(int lRealHandle, uint dwDataType, nint pBuffer, uint dwBufSize, nint pUser)
        {
        }

        private void loadStream()
        {
            closeStream();
            camara = new DBCamara().getCamaraById(idcamara);
            if (camara.idnvr == 0)
            {
                //conexion directa
                lpPreviewInfo.lChannel = 32 + camara.canal;
            }
            else
            {
                Nvr nvr = new DBNVR().getNvrById(camara.idnvr);
                this.login.DVRIPAddress = nvr.ip;
                this.login.DVRUserName = nvr.usuario;
                this.login.DVRPassword = nvr.password;
                this.login.Login();

                if (login.m_lUserID != -1)
                {
                    lpPreviewInfo.lChannel = 32 + camara.canal;
                    try
                    {
                        m_lRealHandle = CHCNetSDK.NET_DVR_RealPlay_V40(login.m_lUserID, ref lpPreviewInfo, RealData, pUser);
                        if (m_lRealHandle == -1)
                        {
                            int iLastErr = (int)CHCNetSDK.NET_DVR_GetLastError();
                            Console.WriteLine("error play camera " + iLastErr);
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex.Message);
                    }
                }
            }
        }

        private void closeStream()
        {
            this.login.logout();
            CHCNetSDK.NET_DVR_StopRealPlay(m_lRealHandle);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Visible = false;
            this.closeStream();
        }

        internal void loadData(int idcamara, int idcelda, string displaypantalla, string nombre)
        {
            this.notreproductor = false;
            this.idcamara = idcamara;
            this.idcelda = idcelda;
            this.display = displaypantalla;
            this.guna2ComboBox1.DataSource = presets;
            this.loadStream();
        }

        private void button5_MouseDown(object sender, MouseEventArgs e)
        {
            //if (this.notreproductor)
            //{
            CHCNetSDK.NET_DVR_PTZControlWithSpeed(m_lRealHandle, CHCNetSDK.TILT_UP, 0, (uint)speed);
            //}
            //else
            //{
            //    listener.startMovePtzUp(speed, idcamara, idcelda, display);
            //}
        }

        private void button5_MouseUp(object sender, MouseEventArgs e)
        {
            //if (this.notreproductor)
            //{
            CHCNetSDK.NET_DVR_PTZControlWithSpeed(m_lRealHandle, CHCNetSDK.TILT_UP, 1, (uint)0);
            //}
            //else
            //{
            //    listener.stopMovePtzUp(idcamara, idcelda, display);
            //}
        }

        private void button6_MouseDown(object sender, MouseEventArgs e)
        {
            //if (this.notreproductor)
            //{
            CHCNetSDK.NET_DVR_PTZControlWithSpeed(m_lRealHandle, CHCNetSDK.TILT_DOWN, 0, (uint)speed);
            //}
            //else
            //{
            //    listener.startMovePtzDown(speed, idcamara, idcelda, display);
            //}
        }

        private void button6_MouseUp(object sender, MouseEventArgs e)
        {
            //if (this.notreproductor)
            //{
            CHCNetSDK.NET_DVR_PTZControlWithSpeed(m_lRealHandle, CHCNetSDK.TILT_DOWN, 1, (uint)0);
            //}
            //else
            //{
            //    listener.stopMovePtzDown(idcamara, idcelda, display);
            //}
        }

        private void button8_MouseDown(object sender, MouseEventArgs e)
        {
            //if (this.notreproductor)
            //{
            CHCNetSDK.NET_DVR_PTZControlWithSpeed(m_lRealHandle, CHCNetSDK.PAN_RIGHT, 0, (uint)speed);
            //}
            //else
            //{
            //    listener.startMovePtzRight(speed, idcamara, idcelda, display);
            //}
        }

        private void button8_MouseUp(object sender, MouseEventArgs e)
        {
            //if (this.notreproductor)
            //{
            CHCNetSDK.NET_DVR_PTZControlWithSpeed(m_lRealHandle, CHCNetSDK.PAN_RIGHT, 1, (uint)speed);
            //}
            //else
            //{
            //    listener.stopMovePtzRight(idcamara, idcelda, display);
            //}
        }

        private void button7_MouseDown(object sender, MouseEventArgs e)
        {
            //    if (this.notreproductor)
            //    {
            CHCNetSDK.NET_DVR_PTZControlWithSpeed(m_lRealHandle, CHCNetSDK.PAN_LEFT, 0, (uint)speed);
            //    }
            //    else
            //    {
            //        listener.startMovePtzLeft(speed, idcamara, idcelda, display);
            //    }
        }

        private void button7_MouseUp(object sender, MouseEventArgs e)
        {
            //if (this.notreproductor)
            //{
            CHCNetSDK.NET_DVR_PTZControlWithSpeed(m_lRealHandle, CHCNetSDK.PAN_LEFT, 1, (uint)0);
            //}
            //else
            //{
            //    listener.stopMovePtzLeft(idcamara, idcelda, display);
            //}
        }

        private void button12_MouseDown(object sender, MouseEventArgs e)
        {
            //if (this.notreproductor)
            //{
            CHCNetSDK.NET_DVR_PTZControl(m_lRealHandle, CHCNetSDK.UP_RIGHT, 0);
            //}
            //else
            //{
            //    listener.startMovePtzUpRight(speed, idcamara, idcelda, display);
            //}
        }

        private void button12_MouseUp(object sender, MouseEventArgs e)
        {
            //if (this.notreproductor)
            //{
            CHCNetSDK.NET_DVR_PTZControl(m_lRealHandle, CHCNetSDK.UP_RIGHT, 1);
            //}
            //else
            //{
            //    listener.stopMovePtzUpRight(idcamara, idcelda, display);
            //}
        }

        private void button14_MouseDown(object sender, MouseEventArgs e)
        {
            //if (this.notreproductor)
            //{
            CHCNetSDK.NET_DVR_PTZControl(m_lRealHandle, CHCNetSDK.DOWN_RIGHT, 0);
            //}
            //else
            //{
            //    listener.startMovePtzDownRight(speed, idcamara, idcelda, display);
            //}
        }

        private void button14_MouseUp(object sender, MouseEventArgs e)
        {
            //if (this.notreproductor)
            //{
            CHCNetSDK.NET_DVR_PTZControl(m_lRealHandle, CHCNetSDK.DOWN_RIGHT, 1);
            //}
            //else
            //{
            //    listener.stopMovePtzDownRight(idcamara, idcelda, display);
            //}
        }

        private void button11_MouseDown(object sender, MouseEventArgs e)
        {
            //if (this.notreproductor)
            //{
            CHCNetSDK.NET_DVR_PTZControl(m_lRealHandle, CHCNetSDK.UP_LEFT, 0);
            //}
            //else
            //{
            //    listener.startMovePtzUpLeft(speed, idcamara, idcelda, display);
            //}
        }

        private void button11_MouseUp(object sender, MouseEventArgs e)
        {
            //if (this.notreproductor)
            //{
            CHCNetSDK.NET_DVR_PTZControl(m_lRealHandle, CHCNetSDK.UP_LEFT, 1);
            //}
            //else
            //{
            //    listener.stopMovePtzUpLeft(idcamara, idcelda, display);
            //}
        }

        private void button13_MouseDown(object sender, MouseEventArgs e)
        {
            //if (this.notreproductor)
            //{
            CHCNetSDK.NET_DVR_PTZControl(m_lRealHandle, CHCNetSDK.DOWN_LEFT, 0);
            //}
            //else
            //{
            //    listener.startMovePtzDownLeft(speed, idcamara, idcelda, display);
            //}
        }

        private void button13_MouseUp(object sender, MouseEventArgs e)
        {
            //if (this.notreproductor)
            //{
            CHCNetSDK.NET_DVR_PTZControl(m_lRealHandle, CHCNetSDK.DOWN_LEFT, 1);
            //}
            //else
            //{
            //    listener.stopMovePtzDownLeft(idcamara, idcelda, display);
            //}
        }

        private void button10_MouseDown(object sender, MouseEventArgs e)
        {
            //if (this.notreproductor)
            //{
            CHCNetSDK.NET_DVR_PTZControlWithSpeed(m_lRealHandle, CHCNetSDK.ZOOM_IN, 0, (uint)speed);
            //}
            //else
            //{
            //    listener.startZoom(speed, idcamara, idcelda, display);
            //}
        }

        private void button10_MouseUp(object sender, MouseEventArgs e)
        {
            //if (this.notreproductor)
            //{
            Boolean a = CHCNetSDK.NET_DVR_PTZControlWithSpeed(m_lRealHandle, CHCNetSDK.ZOOM_IN, 1, (uint)speed);
            //}
            //else
            //{
            //    listener.stopZoom(idcamara, idcelda, display);
            //}
        }

        private void button9_MouseDown(object sender, MouseEventArgs e)
        {
            //if (this.notreproductor)
            //{
            CHCNetSDK.NET_DVR_PTZControlWithSpeed(m_lRealHandle, CHCNetSDK.ZOOM_OUT, 0, (uint)speed);
            //}
            //else
            //{
            //    listener.startZoomOut(speed, idcamara, idcelda, display);
            //}
        }

        private void button9_MouseUp(object sender, MouseEventArgs e)
        {
            //if (this.notreproductor)
            //{
            CHCNetSDK.NET_DVR_PTZControlWithSpeed(m_lRealHandle, CHCNetSDK.ZOOM_OUT, 1, (uint)speed);
            //}
            //else
            //{
            //    listener.stopZoomOut(idcamara, idcelda, display);
            //}
        }

        private void button15_MouseDown(object sender, MouseEventArgs e)
        {
            //if (this.notreproductor)
            //{

            CHCNetSDK.NET_DVR_PTZControlWithSpeed(m_lRealHandle, CHCNetSDK.WIPER_PWRON, 1, 0);
            //}
            //else
            //{
            //    listener.startWiper(speed, idcamara, idcelda, display);
            //}
        }

        private void button15_MouseUp(object sender, MouseEventArgs e)
        {
            //if (this.notreproductor)
            //{
            CHCNetSDK.NET_DVR_PTZControlWithSpeed(m_lRealHandle, CHCNetSDK.WIPER_PWRON, 0, 0);
            //}
            //else
            //{
            //    listener.stopWiper(idcamara, idcelda, display);
            //}
        }

        private void button1_MouseDown(object sender, MouseEventArgs e)
        {
            //if (this.notreproductor)
            //{

            CHCNetSDK.NET_DVR_PTZControl(m_lRealHandle, CHCNetSDK.FOCUS_FAR, 1);
            //}
            //else
            //{
            //    listener.startFocusIn(speed, idcamara, idcelda, display);
            //}
        }

        private void button1_MouseUp(object sender, MouseEventArgs e)
        {
            //if (this.notreproductor)
            //{
            CHCNetSDK.NET_DVR_PTZControl(m_lRealHandle, CHCNetSDK.FOCUS_FAR, 0);
            //}
            //else
            //{
            //    listener.stopFocusIn(idcamara, idcelda, display);
            //}
        }

        private void button2_MouseDown(object sender, MouseEventArgs e)
        {
            //if (this.notreproductor)
            //{
            CHCNetSDK.NET_DVR_PTZControl(m_lRealHandle, CHCNetSDK.FOCUS_NEAR, 1);
            //}
            //else
            //{
            //    listener.startFocusOut(speed, idcamara, idcelda, display);
            //}
        }

        private void button2_MouseUp(object sender, MouseEventArgs e)
        {
            //if (this.notreproductor)
            //{
            CHCNetSDK.NET_DVR_PTZControl(m_lRealHandle, CHCNetSDK.FOCUS_NEAR, 0);
            //}
            //else
            //{
            //    listener.stopFocusOut(idcamara, idcelda, display);
            //}
        }

        private void trackBar1_ValueChanged(object sender, EventArgs e)
        {
            this.speed = this.trackBar1.Value;
            Console.WriteLine("speed: " + speed);
        }

        private void guna2ComboBox1_SelectedValueChanged(object sender, EventArgs e)
        {
            movePtzPreset();
        }


        private void movePtzPreset()
        {
            //int preset = ComboBox.getSelectedIndex();
            int preset = this.guna2ComboBox1.SelectedIndex + 1;
            //if (this.notreproductor)
            //{
            ptzMovePreset(preset);
            //}
            //else
            //{
            //    listener.movePtzPreset(preset, idcamara, idcelda, display);
            //}
        }

        private void FloatingPtzControl_FormClosing(object sender, FormClosingEventArgs e)
        {
            this.closeStream();
        }

        internal void HideControl()
        {
            this.Visible = false;
            this.closeStream();
        }

        internal void ptzMovePreset(int preset)
        {
            int PreSetNo = preset;
            if (this.camara.idnvr == 0)
            {
                Boolean result = CHCNetSDK.NET_DVR_PTZPreset_Other(this.login.m_lUserID, 1, CHCNetSDK.GOTO_PRESET, (UInt32)(preset));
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
        }
    }
}