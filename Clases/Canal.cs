namespace PTZManagement.Clases
{
    internal class Canal
    {
        public int idnvr { get; set; }
        public int numero { get; set; }
        public string estado { get; set; }
        public string nombre { get; set; }
        public Canal()
        {
            idnvr = 0;
            numero = 0;
            estado = "";
            nombre = "null";
        }


    }
}
