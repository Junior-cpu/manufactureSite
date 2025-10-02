using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MetricsManufacturing_Base.Repositorio
{
    public interface IRepositorio<T> where T : class 
    {
        IEnumerable<T> GetAllRepositorio();
        IEnumerable<T> GetAllImage();
    }
}
