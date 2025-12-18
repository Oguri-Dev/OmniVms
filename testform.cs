using PTZManagement.Clases;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Text;
using System.Windows.Forms;
using System.Xml;

namespace PTZManagement
{
    public partial class testform : Form
    {
        List<CanalesNVR> miLista = new List<CanalesNVR>();
        public testform()
        {
            InitializeComponent();


        }


        private void testform_Load(object sender, EventArgs e)
        {
            XML();
        }

        public void XML()
        {


            string username = "admin";
            string password = "Omni2022";
            string ip = "192.168.10.218"; // Cambiar por la dirección IP de tu NVR Hikvision
            string uri = $"http://{ip}/ISAPI/Streaming/channels";

            // Creación del objeto de solicitud
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(uri);
            request.Method = "GET";
            request.Headers.Add("Authorization", $"Basic {Convert.ToBase64String(Encoding.Default.GetBytes($"{username}:{password}"))}");

            // Envío de la solicitud y obtención de la respuesta
            HttpWebResponse response = (HttpWebResponse)request.GetResponse();

            // Lectura de la respuesta
            Stream stream = response.GetResponseStream();
            StreamReader reader = new StreamReader(stream);
            string responseString = reader.ReadToEnd();

            // Cierre de la conexión
            reader.Close();
            stream.Close();
            response.Close();


            int idCanal = 0;
            string Channel = "";
            bool status = false;
            string Codec = "";
            string resolucion = "";
            string tasaMax = "";
            bool videoenabled = false;
            int x = 0;
            bool recorrer = false;
            int fpsMax = 0;

            // Creamos un objeto XmlDocument y lo cargamos con la respuesta
            XmlDocument xmlDoc = new XmlDocument();
            xmlDoc.LoadXml(responseString);
            try
            {
                foreach (XmlNode node in xmlDoc.DocumentElement.ChildNodes)
                {
                    //GetNodesValues(node);

                    if (node.HasChildNodes)
                    {


                        foreach (XmlNode childNode in node.ChildNodes)
                        {
                            if (childNode.Name == "id")
                            {
                                if (childNode.InnerText != "")
                                {
                                    string ultimosDos = childNode.InnerText.Substring(childNode.InnerText.Length - 2);

                                    if (ultimosDos != "04")
                                    {
                                        recorrer = true;
                                        if (childNode.InnerText.Length <= 3)
                                        {
                                            string ch = childNode.InnerText.Substring(0, 1);
                                            idCanal = Convert.ToInt32(ch);
                                        }
                                        else
                                        {
                                            string ch = childNode.InnerText.Substring(0, 2);
                                            idCanal = Convert.ToInt32(ch);
                                        }
                                        x++;
                                    }
                                    else
                                    {
                                        recorrer = false;
                                    }


                                }

                            }
                            if (recorrer)
                            {
                                if (childNode.Name == "channelName")
                                {
                                    if (childNode.InnerText != "")
                                    {
                                        Channel = childNode.InnerText;
                                        x++;
                                    }

                                }
                                if (childNode.Name == "enabled")
                                {
                                    if (childNode.InnerText != "")
                                    {
                                        status = Convert.ToBoolean(childNode.InnerText);
                                        x++;
                                    }
                                }
                                if (childNode.Name == "Video")
                                {
                                    if (childNode.HasChildNodes)
                                    {
                                        foreach (XmlNode childNode2 in childNode.ChildNodes)
                                        {
                                            if (childNode2.Name == "enabled")
                                            {
                                                if (childNode2.InnerText != "")
                                                {
                                                    videoenabled = Convert.ToBoolean(childNode2.InnerText);
                                                    x++;
                                                }
                                            }
                                            if (childNode2.Name == "videoCodecType")
                                            {
                                                if (childNode2.InnerText != "")
                                                {
                                                    Codec = childNode2.InnerText;
                                                    x++;
                                                }
                                            }
                                            if (childNode2.Name == "videoResolutionHeight")
                                            {
                                                if (childNode2.InnerText != "")
                                                {
                                                    resolucion = childNode2.InnerText;
                                                    x++;
                                                }
                                            }
                                            if (childNode2.Name == "vbrUpperCap")
                                            {
                                                if (childNode2.InnerText != "")
                                                {
                                                    tasaMax = childNode2.InnerText;
                                                    x++;
                                                }
                                            }
                                            if (childNode2.Name == "maxFrameRate")
                                            {
                                                if (childNode2.InnerText != "")
                                                {
                                                    fpsMax = Convert.ToInt32(childNode2.InnerText) / 100;
                                                    x++;
                                                }
                                            }


                                        }

                                    }


                                }
                            }

                        }


                        if (x == 8)
                        {
                            miLista.Add(new CanalesNVR
                            {
                                canal = idCanal,
                                nombre = Channel,
                                estado = status,
                                codec = Codec,
                                resolucion = resolucion,
                                tasamax = tasaMax,
                                videoenabled = videoenabled,
                                fpsmax = fpsMax
                            });

                            idCanal = 0;
                            Channel = "";
                            status = false;
                            Codec = "";
                            resolucion = "";
                            tasaMax = "";
                            videoenabled = false;
                            fpsMax = 0;
                            x = 0;
                        }


                    }


                    //Console.WriteLine("Lista de nodos y valores:");
                    //foreach (CanalesNVR lis in miLista)
                    //{
                    //    Console.WriteLine($"Canal: {lis.id} / Nombre: {lis.nombre} / Estado: {lis.estado} / Video:{lis.videoenabled} /  Codec:{lis.codec} / Resolucion:{lis.resolucion} / TasaMax:{lis.tasamax} / FPSMax:{lis.fpsmax}");
                    //}
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine("Error Canales NVR " + ex.Message);
            }




        }
    }
}
