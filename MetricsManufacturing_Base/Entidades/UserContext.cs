using MetricsManufacturing_Base.DTO;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MetricsManufacturing_Base.Entidades
{
    public class UserContext :DbContext
    {
        public UserContext() : base("name = DatabaseCrud")
        {
                
        }
        public DbSet<Usuario_DTO> Metricas_Users { get; set; }
    }
}
