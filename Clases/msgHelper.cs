using System.Windows.Forms;

namespace PTZManagement.Clases
{
    class msgHelper
    {

        static Loading activeWaitForm;

        public static void Wait(string mensaje, string display)
        {
            activeWaitForm = new Loading();    // Simplemente un form no modal con un label llamado lblMensaje
            //activeWaitForm.setMensaje(mensaje);  // setMensaje es un metodo en waitForm que permite cambiar el valor de lblMensaje       
            activeWaitForm.Show();

            Application.DoEvents();
        }
        public static void Wait()   // Al sobrecargar Wait podemos usar un solo metodo para mostrar y ocultar el form
        {
            activeWaitForm.Close();
        }

    }
}
