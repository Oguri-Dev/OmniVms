namespace PTZManagement.Interfaces
{
    interface InterfaceManagePantallas
    {
        void notifyScreenClosed(string displaypantalla);
        void notifyNewGridCreated();
        //  void notifyCameraSelected(string display);
        void notifyScreenMoved(string olddisplay, string newdispla);
        void maximizarCamara(int idcamara);
        void cerrarStreamsCamara(int idcamara);
        void IdentificarCelda(int idcamara);
        void habilitarButton();
        void mostrarPtz(int idcamara);
        void updateGridCamaras();
    }
}
