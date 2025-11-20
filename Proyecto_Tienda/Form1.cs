using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.IO;
using System.Collections;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Proyecto_Tienda
{
    public partial class Form1 : Form
    {
        
        public Form1()
        {
            InitializeComponent();
        }
      
        private void btnCerrar_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnMaximizar_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            btnMaximizar.Visible = false;
            btnRestaurar.Visible = true;
        }

        private void btnRestaurar_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Normal;
            btnRestaurar.Visible = false;
            btnMaximizar.Visible = true;
        }

        private void btnMinimizar_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }
        

        ColaCliente colaCliente=new ColaCliente();

        private void pbInicio_Click(object sender, EventArgs e)
        {
            
        }


        private void Form1_Load(object sender, EventArgs e)
        {
            // Ajustar el ancho del formulario a 500 píxeles
            this.Width = 1000;

            // Ajustar la altura del formulario a 300 píxeles
            this.Height = 650;

            // Hacer que el formulario aparezca en el centro de la pantalla
            this.StartPosition = FormStartPosition.CenterScreen;

            CargarProductosDesdeArchivo();
        }

        private void btnInicio_Paint(object sender, PaintEventArgs e)
        {

        }
        //Mover formulario sin bordes
        int posY = 0;
        int posX= 0;
        private void pBarraTitulo_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left)
            {
                posX = e.X;
                posY = e.Y;
            }
            else
            {
                Left = Left + (e.X - posX);
                Top=Top + (e.Y - posY);
            }
        }

        private void btnInventario_Click(object sender, EventArgs e)
        {
            panelInventario.Visible = true;
        }
        private void btnVentas_Click(object sender, EventArgs e)
        {
            panelInventario.Visible = false;
            panelInicio.Visible = false;
            pSP.Visible = false;
            pCarrito.Visible = false;
            pRV.Visible = false;
            pRD.Visible = true;


        }
        private void pictureBox1_Click(object sender, PaintEventArgs e)
        {
            panel1.Visible = true;
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            panelInventario.Visible = false;
        }

        private void pictureBox1_Click_1(object sender, EventArgs e)
        {
            panelInicio.Visible = false;
        }

        private void btnProductos_Click(object sender, EventArgs e)
        {
            panelInventario.Visible = false;
            panelInicio.Visible = false;
            pRD.Visible = false;
            pCarrito.Visible = false;
            pRV.Visible = false;
            pSP.Visible = true;
        }

        private void btnCarro_Click(object sender, EventArgs e)
        {

            panelInventario.Visible = false;
            panelInicio.Visible = false;
            pSP.Visible = false;
            pCarrito.Visible = true;
            pRV.Visible = false;
            pRD.Visible = false;
        }

        private void btnRegistroVentas_Click(object sender, EventArgs e)
        {

            panelInventario.Visible = false;
            panelInicio.Visible = false;
            pSP.Visible = false;
            pCarrito.Visible = false;
            pRV.Visible = true;
            pRD.Visible = false;
        }
        ListaProductos listaProductos = new ListaProductos();

        private void CargarProductosDesdeArchivo()
        {

            //string filePath = "C:\\Users\\ASUS\\Desktop\\Productos.txt"; 
            //string filePath = "C:\\Debug\\Productos.txt"; 
            string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Productos.txt");

            try
            {
                string[] lineas = File.ReadAllLines(filePath);

                foreach (string linea in lineas)
                {
                    string[] tokens = linea.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
                    if (tokens.Length >= 4)
                    {
                        string nombre = tokens[0].Trim();
                        string tipo = tokens[1].Trim();
                        int precio = int.Parse(tokens[2]);
                        int stock = int.Parse(tokens[3]);

                        Producto producto = new Producto(nombre, tipo, precio, stock);
                        listaProductos.insertarFinal(producto);//Agrega los productos a la lista
                        AgregarProductosAlComboBoxProductosVentaEliminarStock();

                    }
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al leer el archivo: {ex.Message}");
            }
        }
        //Método que agrega los elementos del archivo txt a los cmb para la venta de productos
        //Eliminar del archivo y añadir stock
        private void AgregarProductosAlComboBoxProductosVentaEliminarStock()
        {
            NodoLista actual = listaProductos.inicio;

            while (actual != null)
            {
                Producto producto = actual.dato;
                if (producto.tipo == "Consolas")
                {
                    // Verificar si el producto ya está en el ComboBox
                    if (!cmbConsola.Items.Contains(producto.nombre))
                    {
                        cmbConsola.Items.Add(producto.nombre); // Agregar solo si no existe
                    }
                }
                if (producto.tipo == "Videojuegos")
                {
                    // Verificar si el producto ya está en el ComboBox
                    if (!cmbVideojuegos.Items.Contains(producto.nombre))
                    {
                        cmbVideojuegos.Items.Add(producto.nombre); // Agregar solo si no existe
                    }
                }
                if (producto.tipo == "Aparatos PC")
                {
                    // Verificar si el producto ya está en el ComboBox
                    if (!cmbPc.Items.Contains(producto.nombre))
                    {
                        cmbPc.Items.Add(producto.nombre); // Agregar solo si no existe
                    }
                }
                // Verificar si el producto ya está en el ComboBox
                if (!cmbProductoEliminar.Items.Contains(producto.nombre))
                {
                    cmbProductoEliminar.Items.Add(producto.nombre); // Agregar solo si no existe
                }
                // Verificar si el producto ya está en el ComboBox
                if (!cmbProductoAniadirStock.Items.Contains(producto.nombre))
                {
                    cmbProductoAniadirStock.Items.Add(producto.nombre); // Agregar solo si no existe
                }
                actual = actual.sgte;
            }
        }
        private void btnAgregarCola_Click(object sender, EventArgs e)
        {
            if (txtApellido.Text == "" && txtDni.Text == "" && txtNombre.Text == "")
            {
                MessageBox.Show("Ingrese los datos del cliente.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            if (txtDni.Text.Length != 8)
            {
                MessageBox.Show("El DNI debe tener exactamente 8 caracteres", "Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtNombre.Text) || string.IsNullOrWhiteSpace(txtApellido.Text))
            {
                MessageBox.Show("Por favor, ingresa el nombre y apellido del cliente", "Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            // Validación para evitar números en el campo de nombre
            if (txtNombre.Text.Any(char.IsDigit) && txtApellido.Text.Any(char.IsDigit))
            {
                MessageBox.Show("El campo de nombre y apellido no debe contener números", "Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            Cliente nuevoCliente = new Cliente(int.Parse(txtDni.Text), txtNombre.Text, txtApellido.Text);
            colaCliente.enqueue(nuevoCliente);
            mostrarListaCola();
            Cliente ultimoCliente = colaCliente.ultimoClienteDisponible();
            actualizarUltimoCliente(ultimoCliente.dni,
                ultimoCliente.nombre,
                ultimoCliente.apellido);
            txtDni.Text = null;
            txtNombre.Text = null;
            txtApellido.Text = null;

        }
        public void mostrarListaCola()
        {
            lvClientes.Clear();
            lvClientes.Size = new System.Drawing.Size(300, 100);
            lvClientes.TabIndex = 0;
            lvClientes.View = System.Windows.Forms.View.Details;
            lvClientes.HideSelection = false;
            lvClientes.HeaderStyle = ColumnHeaderStyle.Nonclickable;

            ColumnHeader columnHeader1 = new ColumnHeader();
            columnHeader1.Text = "DNI";
            columnHeader1.TextAlign = HorizontalAlignment.Left;
            columnHeader1.Width = 70;

            ColumnHeader columnHeader2 = new ColumnHeader();
            columnHeader2.Text = "Nombre";
            columnHeader2.TextAlign = HorizontalAlignment.Center;
            columnHeader2.Width = 70;

            ColumnHeader columnHeader3 = new ColumnHeader();
            columnHeader3.Text = "Apellido";
            columnHeader3.TextAlign = HorizontalAlignment.Center;
            columnHeader3.Width = 70;

            lvClientes.Columns.Add(columnHeader1);
            lvClientes.Columns.Add(columnHeader2);
            lvClientes.Columns.Add(columnHeader3);
            NodoColaCliente cliente = new NodoColaCliente();
            cliente = colaCliente.frente;
            int contador = 0;
            while (cliente != null)
            {
                contador++;
                cliente = cliente.sgte;
            }
            while (contador != 0)
            {
                cliente = colaCliente.frente;
                for (int i = 1; i < contador; i++)
                {
                    cliente = cliente.sgte;
                }
                ListViewItem fila = new ListViewItem(cliente.dato.dni.ToString());
                fila.SubItems.Add(cliente.dato.nombre);
                fila.SubItems.Add(cliente.dato.apellido);
                lvClientes.Items.Add(fila);
                contador--;
            }
        }
        public void actualizarUltimoCliente(int dni,string nombre,string apellido)
        {
            lblDni.Text = dni.ToString();
            lblNombre.Text = nombre;
            lblApellido.Text = apellido;
        }
        
        private void btnSgte_Click(object sender, EventArgs e)
        {
            colaCliente.eliminarUltimoCliente();
            Cliente ultimoCliente = colaCliente.ultimoClienteDisponible();
            actualizarUltimoCliente(ultimoCliente.dni, ultimoCliente.nombre, ultimoCliente.apellido);
            mostrarListaCola();


        }
        private void btnAgregarProductoCarrito_Click(object sender, EventArgs e)
        {

            if (lblDni.Text == "." && lblApellido.Text == "." && lblNombre.Text == ".")
            {
                MessageBox.Show("Por favor, ingresar primero los datos del cliente.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            if (lblApellido.Text == "---" && lblNombre.Text == "---")
            {
                MessageBox.Show("Por favor, ingresar primero los datos del cliente.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            if (cmbConsola.SelectedItem == null && cmbPc.SelectedItem == null && cmbVideojuegos.SelectedItem == null)
            {
                MessageBox.Show("Por favor, selecciona un producto.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            if (txtProductoSelect.Text != "")
            {
                MessageBox.Show("Ya hay un producto seleccionado.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                cmbConsola.SelectedItem = null;
                cmbVideojuegos.SelectedItem = null;
                cmbPc.SelectedItem = null;
                return;
            }
            string productoSeleccionado = "";
            if (cmbConsola.SelectedItem != null)
            {
                productoSeleccionado = cmbConsola.SelectedItem.ToString();
            }
            if (cmbVideojuegos.SelectedItem != null)
            {
                 productoSeleccionado = cmbVideojuegos.SelectedItem.ToString();
            }
            if (cmbPc.SelectedItem != null)
            {
                 productoSeleccionado = cmbPc.SelectedItem.ToString();
            }
            
            int precioProducto = ObtenerPrecioProducto(productoSeleccionado);


            // Agregar el producto al carrito
            txtProductoSelect.Text = (productoSeleccionado);

            // Actualizar el TextBox con el precio final (solo la cantidad)
            tbPrecio.Text = precioProducto.ToString(); // Muestra solo el valor numérico
            cmbConsola.SelectedItem = null;
            cmbVideojuegos.SelectedItem = null;
            cmbPc.SelectedItem = null;
        }
        private int ObtenerPrecioProducto(string nombreProducto)
        {
            NodoLista aux=listaProductos.inicio;
            int precioBase=0;
            while (aux != null)
            {
                Producto producto = aux.dato;
                if (producto.nombre == nombreProducto)
                {
                    precioBase = producto.precio;
                    return precioBase;
                }
                aux = aux.sgte;
            }
            return precioBase;

        }        
        ColaCompra colaCompra = new ColaCompra();
        private void btnAgregarRegistroVentas_Click(object sender, EventArgs e)
        {
            if (lblDni.Text == "." && lblApellido.Text == "." && lblNombre.Text == ".")
            {
                MessageBox.Show("Por favor, ingresar primero los datos del cliente.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            if (lblApellido.Text == "---" && lblNombre.Text == "---")
            {
                MessageBox.Show("Por favor, ingresar primero los datos del cliente.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            if (txtProductoSelect.Text=="" || tbPrecio.Text==null)
            {
                MessageBox.Show("Por favor, seleccionar un producto para agregar.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            if (string.IsNullOrEmpty(tbStock.Text))
            {
                MessageBox.Show("Por favor, seleccionar la cantidad que deseas del producto.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            if (string.IsNullOrEmpty(txtPrecioTotal.Text))
            {
                MessageBox.Show("Por favor, presiona el botón calcular para mostrar el precio a pagar por la cantidad deseada.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            string producto = txtProductoSelect.Text;
            int stockProductoSeleccionado = listaProductos.buscarStockProducto(producto);

            int stock = int.Parse(tbStock.Text);
            if (stock > stockProductoSeleccionado)
            {
                MessageBox.Show("La cantidad del producto seleccionado supera a las unidades disponibles.\n Elegir una cantidad menor.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            listaProductos.reducirStockProducto(producto, stock);

            int precio;
            if (!int.TryParse(txtPrecioTotal.Text, out precio))
            {
                MessageBox.Show("El valor ingresado en 'Precio Total' no es válido.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            //Crea un objeto compra y lo encola en el listview con los datos del producto
            Compra compra = new Compra(producto, stock, precio);
            colaCompra.enqueue(compra);
            colaCompra.mostrar(lvRegistro);

            txtProductoSelect.Text = "";
            tbPrecio.Text = "";
            tbStock.Text = "";
            txtPrecioTotal.Text = "";

        }
        private void btnRealizarCompra_Click(object sender, EventArgs e)
        {
            if (lblDni.Text == "." && lblApellido.Text == "." && lblNombre.Text == ".")
            {
                MessageBox.Show("Por favor, ingresar primero los datos del cliente.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            if (lblApellido.Text == "---" && lblNombre.Text == "---")
            {
                MessageBox.Show("Por favor, ingresar primero los datos del cliente.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            // Verifica si el ListView está vacío
            if (lvRegistro.Items.Count == 0)
            {
                MessageBox.Show("El carrito está vacío. Agrega productos antes de realizar la compra.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            string nombre = lblNombre.Text;
            string apellido = lblApellido.Text;
            string dni = lblDni.Text;
            colaCliente.eliminarUltimoCliente();
            Cliente ultimoCliente = colaCliente.ultimoClienteDisponible();

            actualizarUltimoCliente(ultimoCliente.dni, ultimoCliente.nombre, ultimoCliente.apellido);
            mostrarListaCola();
            // Crea un diálogo para elegir la ubicación y el nombre del archivo
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Title = "Elige la ubicación para guardar la información";
                sfd.Filter = "Archivos de texto (*.txt)|*.txt";
                // Establece el nombre de archivo predeterminado con el apellido y nombre del cliente
                sfd.FileName = $"Boleta_{apellido} {nombre}.txt";
                // Establece el directorio inicial en el escritorio del usuario
                sfd.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    // Abre el archivo para escritura
                    using (StreamWriter writer = new StreamWriter(sfd.FileName))
                    {
                        writer.WriteLine("===================================");
                        writer.WriteLine("=============GHOSTGAME=============");
                        writer.WriteLine("===================================");
                        writer.WriteLine("\n");
                        writer.WriteLine("\n");
                        writer.WriteLine("====Boleta de venta electronica====");
                        writer.WriteLine("Productos comprados: ");
                        writer.WriteLine("\n");
                        // Recorre los elementos del ListView
                        foreach (ListViewItem item in lvRegistro.Items)
                        {
                            // Escribe los datos en el archivo (puedes personalizar esto)
                            writer.WriteLine($"{item.SubItems[0].Text}. Stock: {item.SubItems[1].Text}. Precio: {item.SubItems[2].Text}");
                        }
                        writer.WriteLine("\n");
                        writer.WriteLine("=========Datos del cliente=========");
                        writer.WriteLine($"Apellido y nombre: {apellido}, {nombre}");
                        writer.WriteLine($"DNI: {dni}");
                    }

                    MessageBox.Show("Información guardada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            colaCompra.DesencolarTodo(lvRegistro);
            // Elimina todos los elementos de la lista.
            lvRegistro.Items.Clear();
            ActualizarArchivoConNuevoStock();
        }
        private void ActualizarArchivoConNuevoStock()
        {
            //string filePath = "C:\\Users\\ASUS\\Desktop\\Productos.txt";
            //string filePath = "C:\\Productos.txt";
            string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Productos.txt");

            try
            {
                using (StreamWriter writer = new StreamWriter(filePath))
                {
                    NodoLista actual = listaProductos.inicio;
                    while (actual != null)
                    {
                        writer.WriteLine($"{actual.dato.nombre},{actual.dato.tipo},{actual.dato.precio},{actual.dato.stock}");
                        actual = actual.sgte;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al escribir en el archivo: {ex.Message}");
            }
        }
        private void btnSumarCantidad_Click(object sender, EventArgs e)
        {
            if (cmbProductoAniadirStock.Text == "")
            {
                MessageBox.Show("Por favor, ingresar el nombre del producto", "Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            if (txtAniadirStockProducto.Text == "")
            {
                MessageBox.Show("Por favor, ingresar cantidad a añadir.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            string productoAniadirStock = cmbProductoAniadirStock.Text;
            int cantidadAniadir = int.Parse(txtAniadirStockProducto.Text);
            int stockAntiguo = listaProductos.buscarStockProducto(productoAniadirStock);
            listaProductos.aumentarStockProducto(productoAniadirStock, cantidadAniadir);
            ActualizarArchivoConNuevoStock();
            int stockActual = listaProductos.buscarStockProducto(productoAniadirStock);
            MessageBox.Show($"Cantidad agregada correctamente!\nCantidad anterior: {stockAntiguo}\nCantidad actual: {stockActual}", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

            txtAniadirStockProducto.Text = "";
            cmbProductoAniadirStock.Text = null;
        }
        private void btnCalcular_Click(object sender, EventArgs e)
        {
            int stock;
            if (!int.TryParse(tbStock.Text, out stock))
            {
                MessageBox.Show("El valor ingresado en 'Cantidad' no es válido.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            if (txtProductoSelect.Text=="")
            {
                MessageBox.Show("Por favor, agregue un producto al carrito.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            int precio=int.Parse(tbPrecio.Text);
            int precioTotal=stock*precio;
            txtPrecioTotal.Text=precioTotal.ToString();
        }
        private void btnAgregarProductoArchivo_Click(object sender, EventArgs e)
        {
            if (txtProductoInventario.Text == "" || cmbTipoProductoInventario.Text == "" || txtPrecioInventario.Text == "" || txtStockInventario.Text == "")
            {
                MessageBox.Show("Por favor, ingresar todos los datos del producto para agregarlo.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            // Obtener los datos ingresados por el usuario
            string producto = txtProductoInventario.Text;
            string tipo = cmbTipoProductoInventario.Text;
            int precio = int.Parse(txtPrecioInventario.Text);
            int stock = Convert.ToInt32(txtStockInventario.Text);
            bool nombreEncontrado=listaProductos.encontrarProducto(producto);
            if (nombreEncontrado==true)
            {
                MessageBox.Show("El producto ya se encuentra registrado.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                txtProductoInventario.Text = "";
                cmbTipoProductoInventario.Text = "";
                txtPrecioInventario.Text = "";
                txtStockInventario.Text = "";
                return;
            }
            // Crear una línea con el formato deseado
            string linea = $"{producto},{tipo},{precio},{stock}";

            // Guardar la línea en el archivo de texto
            //using (StreamWriter sw = File.AppendText("C:\\Users\\ASUS\\Desktop\\Productos.txt"))
            //Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Productos.txt");
            using (StreamWriter sw = File.AppendText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Productos.txt")))
            {
                sw.WriteLine(linea);
            }

            // Agregar el producto a la lista
            Producto producto2 = new Producto(producto, tipo, precio, stock);
            listaProductos.insertarFinal(producto2);
            // Agregar el producto al ComboBox
            if (tipo == "Consolas")
            {
                cmbConsola.Items.Add(producto2);
                cmbConsola.Refresh();
            }
            if (tipo=="Videojuegos")
            {
                cmbVideojuegos.Items.Add(producto2);
                cmbVideojuegos.Refresh();
            }
            if (tipo=="Aparatos PC")
            {
                cmbPc.Items.Add(producto2);
                cmbPc.Refresh();
            }
            //añadir cmb
            cmbProductoEliminar.Items.Add(producto2);
            cmbProductoAniadirStock.Items.Add(producto2);
            cmbProductoAniadirStock.Refresh();
            cmbProductoEliminar.Refresh();
            MessageBox.Show("Producto agregado correctamente.");
            txtProductoInventario.Text = "";
            cmbTipoProductoInventario.Text = null;
            txtPrecioInventario.Text = "";
            txtStockInventario.Text = "";
        }
        private void btnEliminarProductoArchivo_Click(object sender, EventArgs e)
        {
            if (cmbProductoEliminar.Text == "")
            {
                MessageBox.Show("Por favor, ingresar el nombre del producto para eliminarlo.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            string archivo = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Productos.txt"); // Ruta de tu archivo
            string productoAEliminar = cmbProductoEliminar.Text;

            // Leer todas las líneas del archivo
            List<string> lineas = File.ReadAllLines(archivo).ToList();

            // Eliminar la línea que contiene el producto (exacto)
            lineas.RemoveAll(l => l.StartsWith(productoAEliminar + ",")); // Asegura que sea el nombre exacto

            // Sobrescribir el archivo con las líneas restantes
            File.WriteAllLines(archivo, lineas);

            // Actualizar los ComboBox eliminando el producto
            cmbConsola.Items.Remove(productoAEliminar);
            cmbPc.Items.Remove(productoAEliminar);
            cmbVideojuegos.Items.Remove(productoAEliminar);
            cmbProductoEliminar.Items.Remove(productoAEliminar);
            cmbProductoEliminar.Refresh();
            cmbConsola.Refresh();
            cmbPc.Refresh();
            cmbVideojuegos.Refresh();
            // Eliminar el producto de la lista enlazada
            listaProductos.eliminarProductoLista(productoAEliminar);

            MessageBox.Show($"Producto '{productoAEliminar}' eliminado correctamente.");
            cmbProductoEliminar.Text = null;
        }
    }
}
