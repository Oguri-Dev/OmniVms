
using Microsoft.VisualBasic.ApplicationServices;
using Org.BouncyCastle.Ocsp;
using PTZManagement.Clases;
using PTZManagement.Componentes;
using PTZManagement.ControladoresDB;
using PTZManagement.Interfaces;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Net;
using System.Windows.Forms;

namespace PTZManagement.CustomUserControls
{

    internal partial class CreacionOsd : UserControl
    {
        DBOsd managerosd = new DBOsd();
        DBCamara managercamara = new DBCamara();
        DBNVR managernvr = new DBNVR();
        List<Camara> lista_camaras = new List<Camara>();
        List<Osd> lista_osd = new List<Osd>();
        List<Nvr> lista_nvr = new List<Nvr>();

        PictureBox pictureBox1 = new PictureBox();
        string[] fuentes = new string[] { "Arial", "Calibri", "Verdana", "Segoe UI" };
        string[] estilos = new string[] { "Normal", "Negrita" };
        public InterfaceTelemetria listener;

        ColorDialog fontcolordialog = new ColorDialog();
        Color fontcolor;
        Color backcolor;
        int idosd = 0;

        public CreacionOsd()
        {
            InitializeComponent();
            //pictureBox1.Location = new Point(50, 50);
            //pictureBox1.Size = new Size(200, 200);
            //// Establece su modo de tamaño
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.Dock = DockStyle.Fill;
            pictureBox1.BackColor = Color.FromArgb(25, 25, 25);
            //this.Controls.Add(pictureBox1);
            //load combos
            this.cmbFuentes.DataSource = fuentes;
            this.cmbEstilos.DataSource = estilos;
            this.panel1.Controls.Add(pictureBox1);
            this.pictureBox1.DragEnter += pictureDragEnter;
            this.pictureBox1.DragDrop += PictureBox1_DragDrop;
            this.pictureBox1.AllowDrop = true;



        }

        private void PictureBox1_DragDrop(object sender, DragEventArgs e)
        {
            var pos = this.pictureBox1.PointToClient(Cursor.Position);
            Point p = new(pos.X, pos.Y);

            try
            {
                foreach (Osd osd in this.lista_osd)
                {
                    if (osd.ismoving)
                    {
                        int idosd = osd.id;
                        managerosd.updateOsdPosition(idosd, p.X, p.Y);
                    }
                }
                this.loadLabelsPicture();
                listener.reloadOsd();
            }
            catch (Exception)
            {
            }
        }

        private void pictureDragEnter(object sender, DragEventArgs e)
        {

            e.Effect = DragDropEffects.Copy;


        }


        public void loadData()
        {
            this.lista_camaras.Clear();
            this.lista_camaras = managercamara.getCamaras();

            this.lista_osd.Clear();
            this.lista_osd = managerosd.getOsds();

            lista_nvr.Clear();
            lista_nvr = managernvr.getNvrs();

            this.dataGridView1.Rows.Clear();

            this.comboBox1.DataSource = this.lista_camaras;
            this.comboBox1.DisplayMember = "nombre";
            this.comboBox1.SelectedIndex = -1;

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (this.dataGridView1.Columns[e.ColumnIndex].HeaderText == "Accion")
            {
                int id = Convert.ToInt32(this.dataGridView1.Rows[e.RowIndex].Cells[0].Value);
                Osd osd = this.lista_osd.Find(item => item.id == id);
                if (osd.activo)
                {
                    managerosd.updateEstadoOsd(id, false);
                }
                else
                {
                    managerosd.updateEstadoOsd(id, true);
                }
                listener.reloadOsd();
                this.reloadGridview();
                loadLabelsPicture();
            }
            else if (dataGridView1.Columns[e.ColumnIndex].HeaderText == "Estilo")
            {
                try
                {
                    panel2.Enabled = true;
                    idosd = Convert.ToInt32(this.dataGridView1.Rows[e.RowIndex].Cells[0].Value);
                    Osd osd = this.lista_osd.Find(item => item.id == idosd);
                    string fuente = osd.fuente.ToString();
                    string estilo = osd.estilo.ToString();
                    int fontsize = osd.tamaño;
                    string colorfuente = osd.colorfuente;
                    string colorfondo = osd.colorfuente;

                    for (int i = 0; i < fuentes.Length; i++)
                    {
                        if (fuentes[i].Equals(fuente))
                        {
                            this.cmbFuentes.SelectedIndex = i;
                        }
                    }
                    for (int i = 0; i < estilos.Length; i++)
                    {
                        if (estilos[i].Equals(estilo))
                        {
                            this.cmbEstilos.SelectedIndex = i;
                        }
                    }

                    int[] rgbnumbersfont = Array.ConvertAll(osd.colorfuente.Split(","), int.Parse);
                    int[] rgbnumbersback = Array.ConvertAll(osd.colorfondo.Split(","), int.Parse);
                    this.fontcolor = Color.FromArgb(rgbnumbersfont[0], rgbnumbersfont[1], rgbnumbersfont[2], rgbnumbersfont[3]);
                    this.backcolor = Color.FromArgb(rgbnumbersback[0], rgbnumbersback[1], rgbnumbersback[2], rgbnumbersback[3]);


                    this.txtTExtoOSD.Text = osd.texto.ToString();
                    txtTExtoOSD.SelectionStart = txtTExtoOSD.Text.Length;
                    txtTExtoOSD.Focus();
                    // this.txtTExtoOSD.Font = new Font(fuente, fontsize);

                    lblMuestra.Text = osd.texto.ToString();
                    lblMuestra.Font = new Font(fuente, fontsize);

                    lblMuestra.ForeColor = Color.FromArgb(rgbnumbersfont[0], rgbnumbersfont[1], rgbnumbersfont[2], rgbnumbersfont[3]);
                    lblMuestra.BackColor = Color.FromArgb(rgbnumbersback[0], rgbnumbersback[1], rgbnumbersback[2], rgbnumbersback[3]);

                    cmbFontSize.Value = fontsize;

                    loadLabelData();
                    loadLabelsPicture();

                }
                catch (Exception)
                {


                }


            }
        }

        private void reloadGridview()
        {
            this.lista_osd.Clear();
            this.lista_osd = managerosd.getOsds();
            this.dataGridView1.Rows.Clear();

            try
            {
                var idcamara = ((Camara)comboBox1.SelectedItem).id;
                foreach (Osd osd in this.lista_osd)
                {
                    if (osd.id_camara == idcamara)
                    {
                        String estado = "Desactivado";
                        String accion = "Activar";
                        if (osd.activo)
                        {
                            estado = "Activado";
                            accion = "Desactivar";
                        }
                        this.dataGridView1.Rows.Add(osd.id, osd.texto, estado, accion, "Editar");
                    }
                }

            }
            catch (Exception)
            {

            }

            loadLabelsPicture();
        }


        public void loadLabelData()
        {
            try
            {
                FontStyle fontStyle = new FontStyle();
                if (this.cmbEstilos.SelectedItem != null)
                {
                    if (this.cmbEstilos.SelectedItem.Equals("Normal"))
                    {
                        fontStyle = FontStyle.Regular;
                    }
                    else
                    {
                        fontStyle = FontStyle.Bold;
                    }
                    int fontsize = (int)cmbFontSize.Value;
                    Font font = new Font(new FontFamily(this.cmbFuentes.SelectedItem.ToString()), fontsize, fontStyle);
                    this.lblMuestra.Font = font;
                    this.lblMuestra.ForeColor = this.fontcolor;
                    this.lblMuestra.BackColor = this.backcolor;
                }

            }
            catch (Exception)
            {
                Console.WriteLine("error loadlabel data");
            }
        }

        public void loadLabelsPicture()
        {
            this.pictureBox1.Controls.Clear();
            this.lista_osd = managerosd.getOsds();
            int idcamara = ((Camara)comboBox1.SelectedItem).id;

            try
            {
                foreach (Osd osd in this.lista_osd)
                {
                    if (osd.id_camara == idcamara)
                    {
                        osd.createmode = true;
                        osd.ismoving = false;
                        osd.buildLabel();
                        this.pictureBox1.Controls.Add(osd.label);
                    }
                }
            }
            catch (Exception)
            {

            }

        }



        private async void obtenerPicture(int cam)
        {
            string canal = "";
            string ip = "";
            string usuario = "";
            string clave = "";
            string nombre = "";
            string cameraUrl = "";
            if (pictureBox1.Image != null)
            {
                pictureBox1.Image = null;
                pictureBox1.BackColor = Color.FromArgb(25, 25, 25);
            }

            foreach (Camara camara in lista_camaras)
            {
                if (camara.id == cam)
                {
                    nombre = camara.nombre;

                    if (camara.idnvr != 0)
                    {
                        Nvr nvr1 = this.lista_nvr.Find(item => item.id == camara.idnvr);
                        usuario = nvr1.usuario;
                        clave = nvr1.password;
                        ip = nvr1.ip;
                        canal = camara.canal + "01";
                    }
                    else
                    {
                        usuario = camara.usuario;
                        clave = camara.password;
                        ip = camara.ip;
                        canal = "101";

                    }
                    break;
                }

            }

            // URL de la cámara Hikvision
            // 192.168.10.218/ISAPI/Streaming/channels/101/picture

            cameraUrl = string.Format("http://{0}/ISAPI/Streaming/channels/{1}/picture", ip, canal);

            // Credenciales de inicio de sesión para la cámara
            string username = usuario;
            string password = clave;

            // Crear una solicitud HTTP GET
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(cameraUrl);
            request.Method = "GET";

            // Establecer las credenciales de inicio de sesión para la solicitud
            string authInfo = username + ":" + password;
            authInfo = Convert.ToBase64String(System.Text.Encoding.Default.GetBytes(authInfo));
            request.Headers["Authorization"] = "Basic " + authInfo;


            // Leer la respuesta como una secuencia de bytes y guardarla como un archivo de imagen

            try
            {
                // Enviar la solicitud y obtener la respuesta
                HttpWebResponse response = (HttpWebResponse)request.GetResponse();
                await using (Stream stream = response.GetResponseStream())
                {

                    using (MemoryStream ms = new MemoryStream())
                    {
                        byte[] buffer = new byte[2048];
                        int bytesRead;
                        while ((bytesRead = stream.Read(buffer, 0, buffer.Length)) > 0)
                        {
                            ms.Write(buffer, 0, bytesRead);
                        }
                        // Guardar la imagen en el disco
                        using (FileStream fs = new FileStream("preview.jpg", FileMode.Create))
                        {
                            ms.WriteTo(fs);
                            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
                            pictureBox1.Image = Image.FromStream(fs);
                        }
                    }
                }

                response.Close();
            }
            catch (WebException ex)
            {
                Console.WriteLine($"Error al capturar la imagen: {ex.Message}");

            }

        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.panel2.Visible = false;
        }

        private void btnFontColor_Click(object sender, EventArgs e)
        {
            fontcolordialog.Color = this.fontcolor;
            if (fontcolordialog.ShowDialog() == DialogResult.OK)
            {
                Color color = fontcolordialog.Color;
                string colorname = color.A + "," + color.R + "," + color.G + "," + color.B;
                this.fontcolor = color;
                managerosd.updateColorFuente(this.idosd, colorname);
                this.lblMuestra.ForeColor = color;
            }
            loadLabelsPicture();
            loadLabelData();
        }

        private void btnBackColor_Click(object sender, EventArgs e)
        {
            fontcolordialog.Color = this.BackColor;
            if (fontcolordialog.ShowDialog() == DialogResult.OK)
            {
                Color color = fontcolordialog.Color;
                string colorname = color.A + "," + color.R + "," + color.G + "," + color.B;
                managerosd.updateColorFondo(this.idosd, colorname);
                this.lblMuestra.BackColor = color;
                this.backcolor = color;
            }
            loadLabelsPicture();
            loadLabelData();
        }

        private void cmbFuentes_SelectedIndexChanged(object sender, EventArgs e)
        {
            loadLabelData();
        }

        private void cmbEstilos_SelectedIndexChanged(object sender, EventArgs e)
        {
            loadLabelData();
        }

        private void cmbFontSize_ValueChanged(object sender, EventArgs e)
        {
            loadLabelData();
        }

        private void btnGrabar_Click(object sender, EventArgs e)
        {
            string texto = this.txtTExtoOSD.Text;
            Osd mime = this.lista_osd.Find(item => item.id == this.idosd);
            string fuente = this.cmbFuentes.SelectedItem.ToString();
            string estilo = this.cmbEstilos.SelectedItem.ToString();
            int fontsize = (int)cmbFontSize.Value;

            string colornamefuente = fontcolor.A + "," + fontcolor.R + "," + fontcolor.G + "," + fontcolor.B;
            string colornamefondo = backcolor.A + "," + backcolor.R + "," + backcolor.G + "," + backcolor.B;
            this.managerosd.updateOsd(idosd, texto, mime.activo, mime.x, mime.y, fuente, estilo, fontsize, colornamefuente, colornamefondo);
            loadLabelsPicture();
            listener.reloadOsd();
            reloadGridview();


            panel2.Enabled = false;
            lblMuestra.Text = string.Empty;
            txtTExtoOSD.Text = string.Empty;
            cmbFuentes.SelectedIndex = 0;
            cmbFontSize.Value = 9;
            cmbEstilos.SelectedIndex = 0;
        }

        private void comboBox1_SelectionChangeCommitted(object sender, EventArgs e)
        {
            int idcam = ((Camara)comboBox1.SelectedItem).id;
            //obtenerPicture(idcam);
            makeScreenshot(idcam);
            reloadGridview();

        }

        private void makeScreenshot(int idcam)
        {
            Camara camara = this.managercamara.getCamaraById(idcam);
            if (camara.idnvr == 0)
            {
                try
                {
                    Reproductor rp = new Reproductor();
                    rp.DVRIPAddress = camara.ip;
                    rp.DVRUserName = camara.usuario;
                    rp.DVRPassword = camara.password;
                    rp.Login();
                    int m_lUserID = rp.m_lUserID;
                    int lChannel = 0;
                    CHCNetSDK.NET_DVR_JPEGPARA lpJpegPara = new CHCNetSDK.NET_DVR_JPEGPARA();
                    lpJpegPara.wPicQuality = 0;
                    lpJpegPara.wPicSize = 0xff;
                    string sJpegPicFileName;
                    sJpegPicFileName = camara.nombre + "_snapOsd.jpg";
                    sJpegPicFileName = @"C:\OmnivmsCaptures\" + sJpegPicFileName;
                    Boolean result = CHCNetSDK.NET_DVR_CaptureJPEGPicture(m_lUserID, lChannel, ref lpJpegPara, sJpegPicFileName);
                    Image imagen = Image.FromFile(sJpegPicFileName);
                    this.pictureBox1.Image = imagen;
                    rp.Logout();
                }
                catch (Exception)
                {
                    Console.WriteLine("Error screenshoot");
                }

            }
            else
            {
                try
                {
                    int idnvr = camara.idnvr;
                    Nvr nvr = this.managernvr.getNvrById(idnvr);
                    LoginNvr nvrlogin = new LoginNvr();
                    nvrlogin.DVRUserName = nvr.usuario;
                    nvrlogin.DVRPortNumber = 8000;
                    nvrlogin.DVRPassword = nvr.password;
                    nvrlogin.DVRIPAddress = nvr.ip;
                    nvrlogin.Login();
                    int m_lUserID = nvrlogin.m_lUserID;
                    int lChannel = camara.canal + 32;
                    CHCNetSDK.NET_DVR_JPEGPARA lpJpegPara = new CHCNetSDK.NET_DVR_JPEGPARA();
                    lpJpegPara.wPicQuality = 0;
                    lpJpegPara.wPicSize = 0xff;
                    string sJpegPicFileName;
                    sJpegPicFileName = camara.nombre + "_snapOsd.jpg";
                    sJpegPicFileName = @"C:\OmnivmsCaptures\" + sJpegPicFileName;
                    Boolean result = CHCNetSDK.NET_DVR_CaptureJPEGPicture(m_lUserID, lChannel, ref lpJpegPara, sJpegPicFileName);
                    Image imagen = Image.FromFile(sJpegPicFileName);
                    this.pictureBox1.Image = imagen;
                    nvrlogin.logout();
                }
                catch (Exception)
                {
                    Console.WriteLine("Error screenshoot");
                }
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txtTExtoOSD_KeyUp(object sender, KeyEventArgs e)
        {
            lblMuestra.Text = txtTExtoOSD.Text;
        }
    }
}
