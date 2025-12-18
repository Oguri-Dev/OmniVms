using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PTZManagement.Clases
{
    internal class Configuracion
    {
        public int modo; //1: server and writer to db, 2: listener bdd. 3: desactivated

        //data 
        public string ipserver;
        public string userserver;
        public string passwordserver;


             
        public Configuracion() { }
    }
}
