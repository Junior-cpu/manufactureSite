using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MetricsManufacturing_Base.Entidades
{
    public class ImagemContext : DbContext
    {
        public ImagemContext() : base("name = DatabaseCrud")
        {
                
        }

        public DbSet<Imagem> Metricas_Imagens { get; set; }
        
        
    }
}
