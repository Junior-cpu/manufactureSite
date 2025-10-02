using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MetricsManufacturing_Base.Entidades
{
    public class ImagemContext2 : DbContext
    {
        public ImagemContext2() : base("name = DatabaseCrud")
        {
                
        }

        public DbSet<ImagemModel2> Metricas_Imagens { get; set; }
        
    }
}
