using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace proyecto1_u2
{
    // Representa una refacción dentro del sistema
    public class clsRefaccion
    {
        // Identificador único de la refacción
        public int IdRefaccion { get; set; }

        // Nombre de la refacción
        public string Nombre { get; set; }

        // Marca de la refacción
        public string Marca { get; set; }

        // Precio por unidad
        public decimal PrecioUnitario { get; set; }

        // Cantidad disponible en inventario
        public int StockActual { get; set; }

        // Cantidad mínima permitida antes de alerta
        public int StockMinimo { get; set; }

        // Nombre del proveedor
        public string Proveedor { get; set; }
    }
}

