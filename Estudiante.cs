using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppWpfLogin2P2C
{
    public class Estudiante
    {
        public string Nombre { get; set; }
        public int Codigo { get; set; }

        public Estudiante()
        {
            Nombre = "No definido";
            Codigo = 0;
        }

        public Estudiante(string nom, int cod)
        {
            Nombre = nom;
            Codigo = cod;
        }

        public string verDatos()
        {
            return (Nombre + " " + Codigo.ToString());
        }
    }
}
