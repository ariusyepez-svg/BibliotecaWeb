using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE
{
    public class PaisBE
    {
        public int ID { get; set; }
        public string Descripcion { get; set; }

        public PaisBE() {}

        public PaisBE(int iD, string descripcion)
        {
            ID = iD;
            Descripcion = descripcion;
        }

        public PaisBE(string descripcion)
        {
            Descripcion = descripcion;
        }
    }
}
