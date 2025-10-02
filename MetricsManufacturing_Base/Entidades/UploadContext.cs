using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MetricsManufacturing_Base.Entidades
{
    public class UploadContext : DbContext
    {
        public UploadContext() : base("name = DatabaseCrud")
        {
                
        }
        public DbSet<UploadModel> UploadModels { get; set; }
    }
}
