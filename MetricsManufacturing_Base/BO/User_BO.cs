using MetricsManufacturing_Base.DAO;
using MetricsManufacturing_Base.DTO;
using MetricsManufacturing_Base.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MetricsManufacturing_Base.BO
{
    public class User_BO
    {
        public int SalvaUser(Usuario_DTO entity)
        {
            int resposta = 0;
            Usuario_DTO dtoCadastros = new Usuario_DTO();
            User_DAO daoCadastro = new User_DAO();

            resposta = daoCadastro.SalvarUser(entity);
            return resposta;
        }
        public List<Usuario_DTO> Get_Users()
        {
            List<Usuario_DTO> list_user;
            Login_DAO dao = new Login_DAO();
            list_user = dao.Get_Users();
            return list_user;
        }
    }
}
