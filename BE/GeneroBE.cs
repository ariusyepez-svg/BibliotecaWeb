using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE
{
    public class GeneroBE
    {
        public int ID { get; set; }
        public string Descripcion { get; set; }

        public GeneroBE() {}

        public GeneroBE(int iD, string descripcion)
        {
            ID = iD;
            Descripcion = descripcion;
        }

        public GeneroBE(string descripcion)
        {            
            Descripcion = descripcion;
        }
    }
}
