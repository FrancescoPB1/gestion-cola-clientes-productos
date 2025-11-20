using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto_Tienda
{
    internal class ListaProductos
    {
        public NodoLista inicio;

        public ListaProductos()
        {
            inicio = null;
        }
        public void insertarFinal(Producto valor)
        {
            NodoLista nuevoNodo, ultimo;
            nuevoNodo = new NodoLista();

            nuevoNodo.dato = valor;
            nuevoNodo.sgte = null;
            if (inicio == null)
            {
                inicio = nuevoNodo;
            }
            else
            {
                ultimo = inicio;

                while (ultimo.sgte != null)
                {
                    ultimo = ultimo.sgte;
                }

                ultimo.sgte = nuevoNodo;
            }
        }
        public int buscarStockProducto(string valor)
        {
            NodoLista actual = inicio;
            while (actual != null)
            {
                if (actual.dato.nombre == valor)
                {
                    return actual.dato.stock;
                }
                else
                {
                    actual = actual.sgte;
                }
            }
            return 0;
        }
        public void reducirStockProducto(string producto, int cantidad)
        {
            NodoLista actual = inicio;
            while (actual != null)
            {
                if (actual.dato.nombre == producto)
                {
                    actual.dato.stock = actual.dato.stock - cantidad;
                }
                actual = actual.sgte;
            }
        }
        public bool encontrarProducto(string nombreProducto)
        {
            NodoLista actual=inicio;
            while (actual != null)
            {
                if (actual.dato.nombre==nombreProducto)
                {
                    return true;
                }
                actual=actual.sgte;
            }
            return false;
        }
        public void eliminarProductoLista(string productoEliminar)
        {
            NodoLista actual=inicio;
            NodoLista anterior = null;
            while (actual!=null)
            {
                if (actual.dato.nombre==productoEliminar)
                {
                    if (anterior == null)
                    {
                        // Si el producto a eliminar está al principio de la lista
                        inicio = actual.sgte;
                    }
                    else
                    {
                        // Si el producto a eliminar está en medio o al final de la lista
                        anterior.sgte = actual.sgte;
                    }
                    actual.sgte = null; 
                    break; // Salir del bucle una vez que se elimina el producto
                }
                anterior = actual;
                actual =actual.sgte;
                
            }
        }
        public void aumentarStockProducto(string producto,int cantidad)
        {
            NodoLista actual = inicio;
            while (actual!=null)
            {
                if (actual.dato.nombre==producto)
                {
                    actual.dato.stock += cantidad;
                }
                actual = actual.sgte;
            }
        }
        
    }
}
