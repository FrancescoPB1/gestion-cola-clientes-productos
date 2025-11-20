using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Proyecto_Tienda
{
    public class ColaCompra
    {
        public NodoColaCompra frente;
        public NodoColaCompra fin;

        public ColaCompra()
        {
            frente = null;
            fin = null;
        }
        public void enqueue(Compra valor)
        {
            NodoColaCompra nuevoNodo;
            nuevoNodo = new NodoColaCompra();
            nuevoNodo.dato = valor;
            nuevoNodo.sgte = null;

            if (frente == null)
            {
                frente = nuevoNodo;
            }
            else
            {
                fin.sgte = nuevoNodo;
            }
            fin = nuevoNodo;
        }
        public void mostrar(ListView lstv)
        {
            lstv.Clear();
            lstv.Size = new System.Drawing.Size(300, 100);
            lstv.TabIndex = 0;
            lstv.View = System.Windows.Forms.View.Details;
            lstv.MultiSelect = true;
            lstv.HideSelection = false;
            lstv.HeaderStyle = ColumnHeaderStyle.Nonclickable;


            lstv.Columns.Add("Producto", 100, HorizontalAlignment.Right);
            lstv.Columns.Add("Stock", 100, HorizontalAlignment.Right);
            lstv.Columns.Add("Precio", 100, HorizontalAlignment.Center);

            NodoColaCompra actual = frente;
            while (actual != null)
            {

                ListViewItem listItem = new ListViewItem(actual.dato.producto.ToString());

                listItem.SubItems.Add(actual.dato.stock.ToString());
                listItem.SubItems.Add(actual.dato.precio.ToString());


                lstv.Items.Add(listItem);

                actual = actual.sgte;
            }
        }
        public void DesencolarTodo(ListView lstv)
        {
            frente = null; // Vacía la cola
            fin = null; // Actualiza el puntero fin a null
            lstv.Items.Clear();
        }

    }
}
