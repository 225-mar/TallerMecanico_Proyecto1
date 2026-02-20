using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace proyecto1_u2
{
    // Representa un servicio ofrecido en el sistema
    public class clsServicio
    {
        // Identificador único del servicio
        public int IdServicio { get; set; }

        // Nombre del servicio
        public string Nombre { get; set; }

        // Descripción breve del servicio
        public string Descripcion { get; set; }

        // Costo base del servicio
        public decimal CostoBase { get; set; }

        // Tiempo estimado para realizar el servicio (en horas)
        public decimal TiempoEstimado { get; set; }
    }
}
