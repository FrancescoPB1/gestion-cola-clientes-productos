using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto_Tienda
{
    internal class Cliente
    {
        
        public int dni;
        public string nombre;
        public string apellido;
        public Cliente( int dni,string nombre, string apellido)
        {
            this.dni = dni;
            this.nombre = nombre;
            this.apellido = apellido;
        }
    }
}
