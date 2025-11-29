using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Supermercado_Clases; //Referenciamos al mismo namespace para usar detalleventa

namespace Supermercado_Clases
{
    public class venta
    {
        public string nombreclienteventa { get; set; }
        public string dniclienteventa { get; set; }
        public DateTime fechaventa { get; set; }
        public double totalventa { get; set; }

        public List<detalledeventa> DetalleVentas { get; set; } //Lista para almacenar los detalles de la venta

        public venta()
        {
            DetalleVentas = new List<detalledeventa>();
            fechaventa = DateTime.Now;
        }
    }
}
