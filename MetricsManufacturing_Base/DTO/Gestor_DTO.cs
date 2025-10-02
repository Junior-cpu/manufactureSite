using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MetricsManufacturing_Base.DTO
{
    public class Gestor_DTO
    {
        public long ID { get; set; }
        public long IDTURNO { get; set; }
        public long IDFUNCAO { get; set; }
        public long IDEMPLOYEE { get; set; }
        public long IDAREA { get; set; }
        public long IDGESTOR { get; set; }
        public string NOME { get; set; }
        public string FUNCAO { get; set; }
        public string TURNO { get; set; }
        public string AREA { get; set; }
        public string WORKDAY { get; set; }
        public string NIVEL { get; set; }
        public string NOME_AREA { get; set; }

        public string USERFLEX { get; set; }
        public string ROLE { get; set; }
    }
}
