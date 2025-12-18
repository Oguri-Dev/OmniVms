using System;

namespace PTZManagement.Clases
{
    internal class Nvr
    {
        public int id { get; set; }
        public string nombre { get; set; }
        public string usuario { get; set; }
        public string password { get; set; }
        public string ip { get; set; }

        public int canales { get; set; }
        public int latenciaAcumulada = 0;
        public int counterlatencia = 0;

        internal void addLatencia(int ms)
        {
            this.latenciaAcumulada += ms;
            this.counterlatencia++;
        }

        internal int getLatenciaAverage()
        {
            int average = 0;
            average = this.latenciaAcumulada / this.counterlatencia;
            this.latenciaAcumulada = 0;
            this.counterlatencia = 0;
            return average;
        }
    }
}