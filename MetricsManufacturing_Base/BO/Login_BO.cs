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
    public class Login_BO
    {
        public Gestor_DTO ChecarUser(Flex_AD user)
        {
            Login_DAO loginresultDAO = new Login_DAO();
            return loginresultDAO.ChecarUser2(user);
        }

        public List<Usuario_DTO> Get_Users()
        {
            List<Usuario_DTO> list_user;
            Login_DAO dao = new Login_DAO();
            list_user = dao.Get_Users();
            return list_user;
        }

        public int SalvaUser(Usuario_DTO entity)
        {
            int resposta = 0;
            Usuario_DTO dtoCadastros = new Usuario_DTO();
            User_DAO daoCadastro = new User_DAO();

            resposta = daoCadastro.SalvarUser(entity);
            return resposta;
        }

        public int AtualizarUser(Usuario_DTO entity)
        {
            int resposta = 0;
            Usuario_DTO boCadastro = new Usuario_DTO();
            User_DAO daoCadastro = new User_DAO();
            resposta = daoCadastro.AtualizarUser(entity);
            return resposta;
        }


        public int DeleteUser(Usuario_DTO entity)
        {
            int resposta = 0;
            Usuario_DTO dto = new Usuario_DTO();
            User_DAO dao = new User_DAO();
            resposta = dao.DeleteUser(entity);
            return resposta;
        }
    }
}
