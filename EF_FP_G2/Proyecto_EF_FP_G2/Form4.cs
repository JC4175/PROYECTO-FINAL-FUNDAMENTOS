using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Supermercado_Clases;

namespace Proyecto_EF_FP_G2
{
    public partial class Form4 : Form
    {
        List<string[]> listaClientes = new List<string[]>();
        List<string[]> listaproductos = new List<string[]>();
        venta ventaActual = new venta();
        public Form4()
        {
            InitializeComponent();
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.ListarCLientess();
            MostrarClientes();
        }

        public void MostrarClientes()
        {
            string G2_ruta = "cliente.txt";
            // 1. Verificar si el archivo existe
            if (!System.IO.File.Exists(G2_ruta)) return; // Si no existe, se sale y no hace nada

            listaClientes.Clear();

            //mostrar el nombre y apellido del cliente en el texbox txtdniventa y el DNI en el text box txtdniventa, si presiona el boton mostrar otro cliente, si escribe el dni de un cliente mostrar el nombre y apellido en el textbox txtncventa  y el DNI en el text box txtdniventa y si no existe mostrar un mensaje de error.
            try
            {
                using (System.IO.StreamReader sr = new System.IO.StreamReader(G2_ruta))
                {

                    string G2_linea;
                    while ((G2_linea = sr.ReadLine()) != null)
                    {
                        string[] g2_array = G2_linea.Split(',');
                        listaClientes.Add(g2_array);
                    }
                    //if (listaClientes.Count > 0)
                    //{
                    //    string[] G2_cliente = listaClientes[G2_indiceCliente];
                    //    txtncventa.Text = G2_cliente[0] + " " + G2_cliente[1];
                    //    txtdniventa.Text = G2_cliente[2];
                    //    G2_indiceCliente = (G2_indiceCliente + 1) % listaClientes.Count;
                    //}
                    BuscarxDni();


                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al Mostrar Clientes: " + ex.Message);
            }
        }
        public void BuscarxDni()
        {
            string G2_dniBuscado = txtdniventa.Text;
            var G2_clienteEncontrado = listaClientes.FirstOrDefault(c => c[2] == G2_dniBuscado);
            if (G2_clienteEncontrado != null)
            {

                txtncventa.Text = G2_clienteEncontrado[0] + " " + G2_clienteEncontrado[1];
            }
            else
            {
                MessageBox.Show("Cliente no encontrado");
            }
        }
        public void Limpiar()
        {
            txtncventa.Clear();
            txtdniventa.Clear();
        }

        private void brnbuscapventa_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.ListarProductos();
            MostrarProductosVenta();
        }

        public void MostrarProductosVenta()
        {
            string G2_rutaP = "producto.txt";
            // 1. Verificar si el archivo existe
            if (!System.IO.File.Exists(G2_rutaP)) return; // Si no existe, se sale y no hace nada
            listaproductos.Clear();
            try
            {
                using (FileStream fsp = new FileStream(G2_rutaP, FileMode.Open, FileAccess.Read))
                using (System.IO.BinaryReader brp = new System.IO.BinaryReader(fsp))
                {
                    while (fsp.Position < fsp.Length)
                    {
                        double G2_codProducto = brp.ReadDouble();
                        string G2_nombreProducto = brp.ReadString();
                        string G2_descripcionProducto = brp.ReadString();
                        double G2_precioProducto = brp.ReadDouble();
                        int G2_stockProducto = brp.ReadInt32();
                        string[] g2_arrayP = new string[] { G2_codProducto.ToString(), G2_nombreProducto, G2_descripcionProducto, G2_precioProducto.ToString(), G2_stockProducto.ToString() };
                        listaproductos.Add(g2_arrayP);
                    }
                    BuscarxCodProducto();
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al Mostrar Productos: " + ex.Message);
            }
        }

        public void BuscarxCodProducto()
        {
            int G2_codBuscado = int.Parse(txtcodventa.Text);

            var G2_productoEncontrado = listaproductos.FirstOrDefault(p => int.Parse(p[0]) == G2_codBuscado);

            if (G2_productoEncontrado != null)
            {
                txtpventa.Text = G2_productoEncontrado[1];
                txtprecioventa.Text = G2_productoEncontrado[3];
                txtstockpventa.Text = G2_productoEncontrado[4];
            }
            else
            {
                MessageBox.Show("Producto no encontrado");
            }
        }
        //*********************VENTA*************************
        private void btnagregarp_Click(object sender, EventArgs e)
        {
            var G2_detalle = CrearDetalleDesdeFormulario();
            if (G2_detalle != null)
            {
                AgregaDetalleVenta(G2_detalle);
            }
        }

        //metodo para  leer los datos y crear un objeto detalledeventa
        public detalledeventa CrearDetalleDesdeFormulario()
        {
            //validamos los campos vasios 
            if (string.IsNullOrWhiteSpace(txtpventa.Text) || string.IsNullOrWhiteSpace(txtprecioventa.Text) ||
                string.IsNullOrWhiteSpace(txtcantpventa.Text))
            {
                MessageBox.Show("Los campos de producto no pueden estar vacios, realice la busqueda con codigo para llenar");
                return null;
            }

            //convertimos los datos a los tipos correspondientes

            double G2_precioProducto = double.Parse(txtprecioventa.Text);
            int G2_cantidadProducto = int.Parse(txtcantpventa.Text);
            int G2_stockProducto = int.Parse(txtstockpventa.Text);


            if (!(G2_cantidadProducto > 0 && G2_cantidadProducto <= G2_stockProducto))
            {
                MessageBox.Show("Cantidad invalida, debe ser mayor a 0 y menor o igual al stock disponible");
                return null;
            }

            if (!double.TryParse(txtprecioventa.Text, out G2_precioProducto) ||
                !int.TryParse(txtcantpventa.Text, out G2_cantidadProducto) ||
                !int.TryParse(txtstockpventa.Text, out G2_stockProducto))
            {
                MessageBox.Show("Error en el formato de precio,cantidad o stock");
                return null;
            }
            //validar el stock disponible
            if (G2_cantidadProducto <= 0 || G2_cantidadProducto > G2_stockProducto)
            {
                MessageBox.Show("Cantidad solicitada excede el stock disponible");
                return null;
            }

            double subtotal = G2_precioProducto * G2_cantidadProducto;

            //crear el objeto detalledeventa <-----------

            detalledeventa G2_detalle = new detalledeventa
            {
                NombreProductov = txtpventa.Text,
                PrecioUnitariov = G2_precioProducto,
                Cantidadv = G2_cantidadProducto,
                Subtotalv = G2_precioProducto * G2_cantidadProducto
            };
            return G2_detalle;
        }

        public void AgregaDetalleVenta(detalledeventa G2_detalle)
        {
            if (G2_detalle == null) return;

            ventaActual.DetalleVentas.Add(G2_detalle);
            MostrarVenta();  //muestra los datos en el datagriedview
            CalcularTotalVenta();
        }

        public void MostrarVenta()
        {
            dgvventa.Rows.Clear(); // Limpia la tabla

            foreach (var G2_det in ventaActual.DetalleVentas)
            {
                dgvventa.Rows.Add(
                    G2_det.NombreProductov,
                    G2_det.PrecioUnitariov,
                    G2_det.Cantidadv,
                    G2_det.Subtotalv
                );
            }

        }

        public void CalcularTotalVenta()
        {
            double G2_total = ventaActual.DetalleVentas.Sum(d => d.Subtotalv);
            txtgastado.Text = G2_total.ToString("F2"); // Formatea a 2 decimales
        }
        //************************************************************************************************
        //************************************************************************************************
        // ******************BOTON PARA FINALIZAR LA VENTA Y GUARDARLA EN UN ARCHIVO DE TEXTO*************
        private void btnventa_Click(object sender, EventArgs e)
        {
            Guardarventa();
        }

        public void Guardarventa()
        {
            if (ventaActual == null)
            ventaActual = new venta(); //Asegurarse de que ventaActual no sea nulo
            string G2_rutaV = "venta.txt";

            //validaciones
            if (string.IsNullOrWhiteSpace(txtncventa.Text) || string.IsNullOrWhiteSpace(txtdniventa.Text))
            {
                MessageBox.Show("Debe ingresar los datos del cliente");
                return;
            }
            if (ventaActual.DetalleVentas.Count == 0)
            {
                MessageBox.Show("No hay productos en la venta");
                return;
            }
            try
            {
                using (System.IO.StreamWriter G2_sw = new System.IO.StreamWriter(G2_rutaV, true))
                {
                    // Guardar los datos de la venta
                    G2_sw.WriteLine("Cliente: " + txtncventa.Text);
                    G2_sw.WriteLine("DNI: " + txtdniventa.Text);
                    G2_sw.WriteLine("Fecha: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture));
                    G2_sw.WriteLine("Detalles de la Venta:");

                    foreach (var G2_detalle in ventaActual.DetalleVentas)
                    {
                        G2_sw.WriteLine(string.Format(CultureInfo.InvariantCulture,"{0},{1},{2},{3}", G2_detalle.NombreProductov, G2_detalle.PrecioUnitariov,
                            G2_detalle.Cantidadv, G2_detalle.Subtotalv));
                    }
                    G2_sw.WriteLine("Total Venta: " + double.Parse(txtgastado.Text, CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture));
                    G2_sw.WriteLine("--------------------------------------------------");
                }
                MessageBox.Show("Venta guardada exitosamente");

                // Limpiar la venta actual
                ventaActual = new venta();
                MostrarVenta();
                CalcularTotalVenta();
                Limpiar();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar la venta: " + ex.Message);
            }
        }
    }
}



