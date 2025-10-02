using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MetricsManufacturing_Base.DTO
{
    public class Imagem_DTO
    {
        public int ID { get; set; }
        public string Nome { get; set; } = string.Empty;
        public byte[] Imagem { get; set; }
        public string ImagemTipo { get; set; } = string.Empty;
    }
}
