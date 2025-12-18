using PTZManagement.Clases;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace PTZManagement.Componentes
{
    internal class LoginNvr
    {
        private bool m_bInitSDK = false;
        public int idnvr;
        public Int32 m_lUserID = -1;
        public string DVRIPAddress = "";
        public Int16 DVRPortNumber = 8000;
        public string DVRUserName = "";
        public string DVRPassword = "";
        public string nombre;

        public CHCNetSDK.NET_DVR_IPPARACFG_V40 m_struIpParaCfgV40;
        public CHCNetSDK.NET_DVR_DEVICEINFO_V30 DeviceInfo;
        private uint dwDChanTotalNum = 0;
        private uint dwAChanTotalNum = 0;
        public Boolean nvrError;
        private int[] iIPDevID = new int[96];
        private int[] iChannelNum = new int[96];
        public CHCNetSDK.NET_DVR_IPCHANINFO m_struChanInfo;
        public CHCNetSDK.NET_DVR_IPCHANINFO_V40 m_struChanInfoV40;
        public List<Canal> lista_canales = new List<Canal>();



        public LoginNvr()
        {
            m_bInitSDK = CHCNetSDK.NET_DVR_Init();
        }

        public void Login()
        {
            try
            {
                m_lUserID = CHCNetSDK.NET_DVR_Login_V30(DVRIPAddress, DVRPortNumber, DVRUserName, DVRPassword, ref DeviceInfo);
                if (m_lUserID != -1)
                {
                    dwAChanTotalNum = (uint)DeviceInfo.byChanNum;
                    dwDChanTotalNum = (uint)DeviceInfo.byIPChanNum + 256 * (uint)DeviceInfo.byHighDChanNum;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error conectando nvr " + this.nombre + " ErrR:" + ex);
            }

        }


        public void updateEstadoCanales()
        {
            if (this.m_lUserID != -1)
            {
                uint dwSize = (uint)Marshal.SizeOf(m_struIpParaCfgV40);

                IntPtr ptrIpParaCfgV40 = Marshal.AllocHGlobal((Int32)dwSize);
                Marshal.StructureToPtr(m_struIpParaCfgV40, ptrIpParaCfgV40, false);

                uint dwReturn = 0;
                int iGroupNo = 0;  //该Demo仅获取第一组64个通道，如果设备IP通道大于64路，需要按组号0~i多次调用NET_DVR_GET_IPPARACFG_V40获取
                if (!CHCNetSDK.NET_DVR_GetDVRConfig(m_lUserID, CHCNetSDK.NET_DVR_GET_IPPARACFG_V40, iGroupNo, ptrIpParaCfgV40, dwSize, ref dwReturn))
                {
                    nvrError = true;
                }
                else
                {
                    this.lista_canales.Clear();
                    nvrError = false;
                    m_struIpParaCfgV40 = (CHCNetSDK.NET_DVR_IPPARACFG_V40)Marshal.PtrToStructure(ptrIpParaCfgV40, typeof(CHCNetSDK.NET_DVR_IPPARACFG_V40));
                    byte byStreamType = 0;
                    uint iDChanNum = 64;

                    if (dwDChanTotalNum < 64)
                    {
                        iDChanNum = dwDChanTotalNum; //如果设备IP通道小于64路，按实际路数获取
                    }

                    for (int i = 0; i < iDChanNum; i++)
                    {
                        byStreamType = m_struIpParaCfgV40.struStreamMode[i].byGetStreamType;
                        dwSize = (uint)Marshal.SizeOf(m_struIpParaCfgV40.struStreamMode[i].uGetStream);
                        switch (byStreamType)
                        {
                            //目前NVR仅支持直接从设备取流 NVR supports only the mode: get stream from device directly
                            case 0:
                                IntPtr ptrChanInfo = Marshal.AllocHGlobal((Int32)dwSize);
                                Marshal.StructureToPtr(m_struIpParaCfgV40.struStreamMode[i].uGetStream, ptrChanInfo, false);
                                m_struChanInfo = (CHCNetSDK.NET_DVR_IPCHANINFO)Marshal.PtrToStructure(ptrChanInfo, typeof(CHCNetSDK.NET_DVR_IPCHANINFO));
                                //列出IP通道 List the IP channel
                                ListIPChannel(i + 1, m_struChanInfo.byEnable, m_struChanInfo.byIPID);
                                iIPDevID[i] = m_struChanInfo.byIPID + m_struChanInfo.byIPIDHigh * 256 - iGroupNo * 64 - 1;
                                Marshal.FreeHGlobal(ptrChanInfo);
                                break;
                            case 6:
                                IntPtr ptrChanInfoV40 = Marshal.AllocHGlobal((Int32)dwSize);
                                Marshal.StructureToPtr(m_struIpParaCfgV40.struStreamMode[i].uGetStream, ptrChanInfoV40, false);
                                m_struChanInfoV40 = (CHCNetSDK.NET_DVR_IPCHANINFO_V40)Marshal.PtrToStructure(ptrChanInfoV40, typeof(CHCNetSDK.NET_DVR_IPCHANINFO_V40));
                                //列出IP通道 List the IP channel
                                ListIPChannel(i + 1, m_struChanInfoV40.byEnable, m_struChanInfoV40.wIPID);
                                iIPDevID[i] = m_struChanInfoV40.wIPID - iGroupNo * 64 - 1;
                                Marshal.FreeHGlobal(ptrChanInfoV40);
                                break;
                            default:
                                break;
                        }
                    }
                }
                Marshal.FreeHGlobal(ptrIpParaCfgV40);
            }
            else
            {
                this.lista_canales.Clear();
                Canal canal = new Canal();
                canal.idnvr = this.idnvr;
                canal.numero = 0;
                canal.nombre = "NVR SIN CONEXION";
                lista_canales.Add(canal);

            }
        }

        public void ListIPChannel(Int32 iChanNo, byte byOnline, int byIPID)
        {
            Canal canal = new Canal();
            canal.idnvr = this.idnvr;
            canal.numero = iChanNo;
            if (byIPID == 0)
            {
                canal.estado = "vacio"; //canal esta vacio          
            }
            else
            {
                if (byOnline == 0)
                {
                    canal.estado = "offline"; //canal esta desconectado
                }
                else
                {
                    canal.estado = "online"; //canal esta conectado
                }
            }
            this.lista_canales.Add(canal);
        }

        internal void addNombreCanal(string cam, int ch)
        {
            if (ch <= 64)
            {
                foreach (Canal canal in this.lista_canales)
                {
                    if (canal.numero == ch)
                    {
                        canal.nombre = cam;
                        break;
                    }
                }
            }
        }

        internal void logout()
        {
            try
            {
                CHCNetSDK.NET_DVR_Logout_V30(this.m_lUserID);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error conectando nvr " + this.nombre + " ErrR:" + ex);
            }
        }

        internal void removeOldHandler(int oldid)
        {
            try
            {
                CHCNetSDK.NET_DVR_Logout_V30(oldid);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error conectando nvr " + this.nombre + " ErrR:" + ex);
            }
        }


    }
}
