using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Proyecto_Tienda
{
    internal class ColaCliente
    {
        public NodoColaCliente frente { get; set; }

        public void enqueue(Cliente valor)
        {
            if(frente == null)
            {
                frente = new NodoColaCliente(valor);
            }
            else
            {
                NodoColaCliente nuevoNodo=new NodoColaCliente(valor);
                nuevoNodo.sgte = frente;
                frente=nuevoNodo;
            }
        }
        
        public Cliente ultimoClienteDisponible()
        {
            if(frente != null)
            {
                NodoColaCliente aux= frente;
                while (aux.sgte != null)
                {
                    aux = aux.sgte;
                }
                return aux.dato;
            }
            else
            {
                Cliente nullCliente=new Cliente(0,"---","---");
                return nullCliente;
            }
        }
        public void eliminarUltimoCliente()//deque
        {
            if (frente != null)
            {
                if (frente.sgte != null)
                {
                    NodoColaCliente cliente = frente;
                    NodoColaCliente aux = cliente.sgte;
                    while (aux.sgte != null)
                    {
                        aux = aux.sgte;
                        cliente = cliente.sgte;
                    }
                    cliente.sgte = null;
                }
                else
                {
                    // Si solo queda un cliente, actualiza el puntero frente a null
                    frente = null;
                }
            }
        }
        
        
    }
}
