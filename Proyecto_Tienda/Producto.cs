using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto_Tienda
{
    public class Producto
    {
        public string nombre;
        public string tipo;
        public int precio;
        public int stock;


        public Producto(string nombre, string tipo, int precio, int stock)
        {
            this.nombre = nombre;
            this.tipo = tipo;
            this.precio = precio;
            this.stock = stock;
        }
        public override string ToString()
        {
            return nombre; // Cambia esto según cómo quieras mostrar el nombre del producto
        }
    }
}
