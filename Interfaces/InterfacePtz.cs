namespace PTZManagement.Interfaces
{
    interface InterfacePtz
    {
        void PaintCelda(int idcelda, int idcamara, string displaypantalla);
        void startMovePtzUp(int speed, int idcamara, int idcelda, string display);
        void stopMovePtzUp(int idcamara, int idcelda, string display);
        void startMovePtzDown(int speed, int idcamara, int idcelda, string display);
        void stopMovePtzDown(int idcamara, int idcelda, string display);
        void startMovePtzRight(int speed, int idcamara, int idcelda, string display);
        void stopMovePtzRight(int idcamara, int idcelda, string display);
        void startMovePtzLeft(int speed, int idcamara, int idcelda, string display);
        void stopMovePtzLeft(int idcamara, int idcelda, string display);
        void startMovePtzUpRight(int speed, int idcamara, int idcelda, string display);
        void stopMovePtzUpRight(int idcamara, int idcelda, string display);
        void startMovePtzDownRight(int speed, int idcamara, int idcelda, string display);
        void stopMovePtzDownRight(int idcamara, int idcelda, string display);
        void startMovePtzUpLeft(int speed, int idcamara, int idcelda, string display);
        void stopMovePtzUpLeft(int idcamara, int idcelda, string display);
        void startMovePtzDownLeft(int speed, int idcamara, int idcelda, string display);
        void stopMovePtzDownLeft(int idcamara, int idcelda, string display);
        void startZoomOut(int speed, int idcamara, int idcelda, string display);
        void startZoom(int speed, int idcamara, int idcelda, string display);
        void stopZoom(int idcamara, int idcelda, string display);
        void stopZoomOut(int idcamara, int idcelda, string display);
        void startWiper(int speed, int idcamara, int idcelda, string display);
        void stopWiper(int idcamara, int idcelda, string display);
        void startFocusIn(int speed, int idcamara, int idcelda, string display);
        void stopFocusIn(int idcamara, int idcelda, string display);
        void startFocusOut(int speed, int idcamara, int idcelda, string display);
        void stopFocusOut(int idcamara, int idcelda, string display);
        void movePtzPreset(int preset, int idcamara, int idcelda, string display);
        void callPtzFromCamera(int idcamara);
    }
}
