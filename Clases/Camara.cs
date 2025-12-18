namespace PTZManagement.Clases
{
    internal class Camara
    {
        public int id { get; set; }
        public string nombre { get; set; }
        public string ip { get; set; }
        public string usuario { get; set; }
        public string password { get; set; }
        //1=ptz 2=camara estatica
        public int tipo { get; set; }
        public int idnvr { get; set; }
        public int canal { get; set; }
        public int auto { get; set; }
        public int idsubcategoria { get; set; }
        public int idjaula;
        public int idlinea;
        internal int lineaactual;
        public int transmisiontranscodificada {  get; set; }
        public Camara()
        {
        }
    }
}