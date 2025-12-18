using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PTZManagement.Clases
{
    internal class Linea
    {
        public int id;
        public string nombre;
        public int estado;
        public int posicionselectora = -1;
        public int indicejaula;
        public int selectoramovimiento;
        public int dosermovimiento;
        public int direccionpocisionselectora;
        public int direccionestadoselectora;
        public int direccionestadodoser;
        public string jaulaActual;
        public Boolean camaramoved;
        public int contadorcamara;
        public int habilitada;
        public bool tiempocompletado;
        internal int tiempoenposicionobjetivo;

        public Linea() { }

        internal void aumentarContador()
        {
            this.contadorcamara++;
        }

        internal void resetContador()
        {
            contadorcamara = 0;
        }
    }
}
