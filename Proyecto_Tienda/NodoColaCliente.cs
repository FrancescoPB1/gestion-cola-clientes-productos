using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Proyecto_Tienda
{
    internal class NodoColaCliente
    {
        public Cliente dato {  get; set; }
        public NodoColaCliente sgte {  get; set; }
        public NodoColaCliente(Cliente dato)
        {
            this.dato = dato;
        }
        public NodoColaCliente() {
        
        }
    }
    
}
