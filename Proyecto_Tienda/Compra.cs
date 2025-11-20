using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto_Tienda
{
    public class Compra
    {
        public string producto;
        public int stock;
        //public int dni;
        //public string nombre;
        //public string apellido;
        public int precio;
        public Compra(string producto, int stock, int precio)
        {
            this.producto = producto;
            this.stock = stock;
            //this.dni = dni;
            //this.nombre = nombre;
            //this.apellido = apellido;
            this.precio = precio;
        }

    }
   
}
