using MetricsManufacturing_Base.DTO;
using MetricsManufacturing_Base.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MetricsManufacturing_Base.Repositorio
{
    public class UserRepositorio : IUserRepositorio<Usuario_DTO>
    {
        private UserContext _user;
        public UserRepositorio(UserContext user)
        {
            _user = user;   
        }

        public IEnumerable<Usuario_DTO> GetAllUsers()
        {
            return _user.Metricas_Users.ToList();
        }
    }
}
