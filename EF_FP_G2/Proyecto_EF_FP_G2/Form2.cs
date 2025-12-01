using Supermercado_Clases;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Proyecto_EF_FP_G2
{
    public partial class Form2 : Form
    {
        public List<Clientes> listaClientes = new List<Clientes>();
        string G2_ruta = "cliente.txt";
        public Form2()
        {
            InitializeComponent();
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            Guardar();
            Limpiar();
        }
        public void Limpiar()
        {
            txtNombre.Clear();
            txtApellidos.Clear();
            txtDni.Clear();
            txtTelefono.Clear();
            txtNombre.Focus();
        }
        public void Guardar()
        {
            if (txtNombre.Text.Any(char.IsDigit))
            {
                MessageBox.Show("No se permiten números en el apartado de Nombre.");
                txtNombre.Focus();
                return;
            }
            if (txtApellidos.Text.Any(char.IsDigit))
            {
                MessageBox.Show("No se permiten números en el apartado de  Apellidos.");
                txtApellidos.Focus();
                return;
            }
            if (txtDni.Text.Length != 8 || !txtDni.Text.All(char.IsDigit))
            {
                MessageBox.Show("El DNI debe tener exactamente 8 dígitos.");
                txtDni.Focus();
                return;
            }

            // --- Validación del Celular ---
            if (txtTelefono.Text.Length != 9 || !txtTelefono.Text.All(char.IsDigit))
            {
                MessageBox.Show("El número de celular debe tener exactamente 9 dígitos.");
                txtTelefono.Focus();
                return;
            }
            try
            {
                using (StreamWriter sw = new StreamWriter(G2_ruta, true))
                {
                    string G2_cadena = txtNombre.Text + ",";
                    G2_cadena += txtApellidos.Text + ",";
                    G2_cadena += txtDni.Text + ",";
                    G2_cadena += txtTelefono.Text;
                    sw.WriteLine(G2_cadena);

                    MessageBox.Show("Cliente registrado con éxito.");
                }
            }
            catch (Exception ex)
            {
               MessageBox.Show("Error al leer: " + ex.Message);
                throw;
            }
        }

        //public void LeerRecursivo(StreamReader G2_sr)
        //{
        //    string G2_linea = G2_sr.ReadLine();
        //    if (G2_linea == null) return;

        //    string[] G2_datos = G2_linea.Split(',');

        //    if(G2_datos.Length == 4)
        //    {
        //        Clientes c = new Clientes();
        //        c.Nombres = G2_datos[0];
        //        c.Apellidos = G2_datos[1];
        //        int.TryParse(G2_datos[2], out int dni);
        //        int.TryParse(G2_datos[3], out int cel);
        //        c.DNI = dni;
        //        c.Celular = cel;
        //        listaClientes.Add(c);
        //    }

        //}

        //public void Leer()
        //{
        //    try
        //    {
        //        using (StreamReader G2sr = new StreamReader(G2_ruta))
        //        {
        //            LeerRecursivo(G2sr);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show("Error al leer clientes: " + ex.Message);
        //    }
        //}
        //public void Leer()
        //{//lectura secuencial-cliente
        //    try
        //    {
        //        using (StreamReader sr = new StreamReader(G2_ruta))
        //        {
        //            string linea;
        //            while ((linea = sr.ReadLine()) != null)
        //            {
        //                string[] datos = linea.Split(',');
        //                // Validamos que la línea tenga los 4 datos necesarios
        //                if (datos.Length == 4)
        //                {
        //                    Clientes c = new Clientes();
        //                    c.Nombres = datos[0];
        //                    c.Apellidos = datos[1];
        //                    // Usamos TryParse para evitar que el programa explote si el archivo está corrupto
        //                    int.TryParse(datos[2], out int dni);
        //                    int.TryParse(datos[3], out int cel);
        //                    c.DNI = dni;
        //                    c.Celular = cel;

        //                    listaClientes.Add(c);
        //                }
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show("Error al leer clientes: " + ex.Message);
        //    }
        //}
    }
}
