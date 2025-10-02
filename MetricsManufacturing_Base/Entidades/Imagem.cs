using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MetricsManufacturing_Base.Entidades
{
    public class Imagem
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public byte[] Image { get; set; }
        public string ImagemTipo { get; set; } = string.Empty;
    }
}
