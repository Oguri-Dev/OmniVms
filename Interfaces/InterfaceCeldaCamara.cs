using System.Drawing;

namespace PTZManagement.Interfaces
{
    interface InterfaceCeldaCamara
    {
        void createNewReproductor(int prioridad, int idcamara);
        void CloseStream(int idcelda);
        void setFocusFromMaximized();
        void fullScreenCamera(int idcelda);
        void hideOtherCamerasControls(int idcelda);
        void pantallaActivaSelected(string displaypantalla);
        void refreshReproductor(int idcelda);
        Point getScreenLocation();
        void showCameraTelemetrie(int idcelda);
        int getChannel(int idnvr);
    }
}
