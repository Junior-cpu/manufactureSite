using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MetricsManufacturing_Base.DTO
{
    public class Login_DTO
    {
        public long ID { get; set; }
        public long ID_FUNCAO { get; set; }
        public long ID_MATRICULA { get; set; }
        public long ID_EMPLOYEE { get; set; }
        public long IDGESTOR { get; set; }
        public string LOGIN { get; set; }
        public string SENHA { get; set; }
        public bool ATIVO { get; set; }
        public string NOME { get; set; }
        public string FUNCAO { get; set; }
        public string SUPERVISOR { get; set; }
        public int MATRICULA { get; set; }
        public string COORDENADOR { get; set; }
        public string GESTOR_1 { get; set; }
        public string GESTOR_2 { get; set; }
        public string GESTOR_3 { get; set; }

        public string code { get; set; }

        public string password { get; set; }

        public string userName { get; set; }

        public string displayName { get; set; }

        public string companyId { get; set; }

        public string email { get; set; }

        public string title { get; set; }

        public string distinguishedname { get; set; }
    }
}
