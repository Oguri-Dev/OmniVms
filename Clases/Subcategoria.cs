using PTZManagement.Interfaces;
using System;
using System.Windows.Forms;

namespace PTZManagement.Clases
{
    internal class Subcategoria
    {


        public int id { get; set; }
        public int idcategoria { get; set; }
        public string nombre { get; set; }

        public InterfaceDispositivos listener;

        public void pauseGroupStreams(object sender, MouseEventArgs e)
        {
            Console.WriteLine("Pausa grupo "+nombre);
            listener.PauseCamarasfromCategory(id);
        }

        internal void reanudeGroupJaula(object sender, MouseEventArgs e)
        {
            Console.WriteLine("Reanudar grupo "+nombre);
            listener.ReanudeCamarasfromCategory(id);
        }
    }
}
