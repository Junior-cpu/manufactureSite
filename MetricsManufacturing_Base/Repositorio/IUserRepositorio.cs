using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MetricsManufacturing_Base.Repositorio
{
    public interface IUserRepositorio<T> where T : class
    {
        IEnumerable<T> GetAllUsers();
    }
}
