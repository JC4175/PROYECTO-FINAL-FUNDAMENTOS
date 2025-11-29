using Supermercado_Clases;
using System.Data;
using System.Globalization;
using System.Text;
using System.Xml.Serialization;

namespace Proyecto_EF_FP_G2
{
    public partial class Form1 : Form
    {
        //falta terminar el código
        public List<Clientes> listaClientes = new List<Clientes>();
        public List<Productos> listaProductos = new List<Productos>();
        public List<venta> listaVentas = new List<venta>();
        
        public Form1()
        {
            InitializeComponent();

        }
        
        private void dgvListadoClientes_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void btnMostrar_Click(object sender, EventArgs e)
        {
            ListarCLientess();
            ListarProductos();
        }
        public void ListarCLientess()
        {
            string G2_ruta = "cliente.txt";
            dgvListadoClientes.Rows.Clear();
            if(!File.Exists(G2_ruta)) return;

            using (StreamReader sr = new StreamReader(G2_ruta))
            {
                ListarClientesR(sr);   // <- aquí se llama al método recursivo
            }
        }
        public void ListarClientesR(StreamReader sr)
        {
            string G2_linea = sr.ReadLine();
            if (G2_linea == null) return;  // caso base

            string[] G2_datos = G2_linea.Split(',');
            if (G2_datos.Length == 4)
            {
                dgvListadoClientes.Rows.Add(G2_datos[0], G2_datos[1], G2_datos[2], G2_datos[3]);
            }

            ListarClientesR(sr);
        }
        
        public void ListaProdR(FileStream fs, BinaryReader br)
        {
            if (fs.Position >= fs.Length) return; //caso base

            double G2_codigo = br.ReadDouble();
            string G2_nombre = br.ReadString().Trim();
            string G2_categoria = br.ReadString().Trim();
            double G2_precio = br.ReadDouble();
            int G2_stock = br.ReadInt32();
            dgvListadoProductos.Rows.Add(G2_codigo, G2_nombre, G2_categoria, G2_precio, G2_stock);
            ListaProdR(fs, br);
        }

        public void ListarProductos()
        {
            string G2_rutaP = "producto.txt";
            dgvListadoProductos.Rows.Clear();
            if (!File.Exists(G2_rutaP)) return;
            try
            {
                using (FileStream fs = new FileStream(G2_rutaP, FileMode.Open, FileAccess.Read))
                {
                    using (BinaryReader br = new BinaryReader(fs))
                    {
                        ListaProdR(fs, br); //llamamos al método recursivo
                    }
                }
            }
            catch (Exception)
            {

                MessageBox.Show("Error al leer el archivo de productos.");
            }
        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            Form2 registrarClientes = new Form2();
            registrarClientes.Show();
        }

        private void toolStripButton2_Click(object sender, EventArgs e)
        {
            Form3 registrarProducto = new Form3();
            registrarProducto.Show();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void toolStripButton3_Click(object sender, EventArgs e)
        {
            Form4 venta = new Form4();
            venta.Show();
        }

        private void toolStripButton4_Click(object sender, EventArgs e)
        {
            Lista_de_ventas listaVentas = new Lista_de_ventas();
            listaVentas.Show();
            ListadeVentas(listaVentas);
        }

        public void ListadeVentas(Lista_de_ventas G2_form)
        {
            
            
            string G2_ruta = "venta.txt";
            if (!File.Exists(G2_ruta)) return;
            
            var G2_dgv = G2_form.Controls.OfType<DataGridView>().FirstOrDefault();
            G2_dgv.DataSource = null;
            G2_dgv.Rows.Clear();

            G2_dgv.Columns.Add("Cliente", "Cliente");
            G2_dgv.Columns.Add("DNI", "DNI");
            G2_dgv.Columns.Add("Fecha", "Fecha");
            G2_dgv.Columns.Add("Producto", "Producto");
            G2_dgv.Columns.Add("Precio", "Precio");
            G2_dgv.Columns.Add("Cantidad", "Cantidad");
            G2_dgv.Columns.Add("Subtotal", "Subtotal");
            G2_dgv.Columns.Add("TotalVenta", "TotalVenta");

            string G2_cliente = "";
            string G2_dni = "";
            string G2_fecha = "";
            double G2_totalVenta = 0;

            List<string> productosTemp = new List<string>(); // esta es una lista temporal de productos por venta

            try
            {
                using (StreamReader sr = new StreamReader(G2_ruta))
                {
                    string G2_linea;
                    while ((G2_linea = sr.ReadLine()) != null)
                    {
                        G2_linea = G2_linea.Trim();

                        if (string.IsNullOrEmpty(G2_linea))
                            continue;

                        if (G2_linea.StartsWith("Cliente:"))
                        {
                            G2_cliente = G2_linea.Replace("Cliente:", "").Trim();
                        }
                        else if (G2_linea.StartsWith("DNI:"))
                        {
                            G2_dni = G2_linea.Replace("DNI:", "").Trim();
                        }
                        else if (G2_linea.StartsWith("Fecha:"))
                        {
                            G2_fecha = G2_linea.Replace("Fecha:", "").Trim();
                        }
                        else if (G2_linea.StartsWith("Detalles de la Venta:"))
                        {
                            productosTemp.Clear(); // empezar a recolectar productos para esta venta
                        }
                        else if (G2_linea.StartsWith("Total Venta:"))
                        {
                            // Parsear total y volcar productos temporales al DataGridView con el total
                            string G2_totalStr = G2_linea.Replace("Total Venta:", "").Trim();

                            double.TryParse(G2_totalStr, NumberStyles.Any, CultureInfo.InvariantCulture, out G2_totalVenta);

                            foreach (var G2_prodLinea in productosTemp)
                            {
                                if (G2_prodLinea.Contains(","))
                                {
                                    string[] g2_datos = G2_prodLinea.Split(',');
                                    if (g2_datos.Length >= 4)
                                    {
                                        G2_dgv.Rows.Add(
                                            G2_cliente,
                                            G2_dni,
                                            G2_fecha,
                                            g2_datos[0].Trim(),
                                            g2_datos[1].Trim(),
                                            g2_datos[2].Trim(),
                                            g2_datos[3].Trim(),
                                            G2_totalVenta.ToString(CultureInfo.InvariantCulture)
                                        );
                                    }
                                }
                            }

                            productosTemp.Clear(); // limpiar para la próxima venta
                                                   // NOTA: mantenemos cliente/dni/fecha hasta encontrar separador o nueva venta
                        }
                        else if (G2_linea.StartsWith("-")) // esto indica el separador de ventas
                        {
                            // resraurar los valores para la próxima venta a realizar
                            G2_cliente = "";
                            G2_dni = "";
                            G2_fecha = "";
                            G2_totalVenta = 0;
                            productosTemp.Clear();
                        }
                        else
                        {
                            // aqui indicamos la línea que podría ser un producto: "Televisor, 500, 2, 1000"
                            if (G2_linea.Contains(","))
                            {
                                productosTemp.Add(G2_linea);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al Mostrar Ventas: " + ex.Message);
            }



        }
        
    }
}
