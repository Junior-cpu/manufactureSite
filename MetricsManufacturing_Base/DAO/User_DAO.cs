using Microsoft.Security.Application;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Configuration;
using MetricsManufacturing_Base.Entidades;
using MetricsManufacturing_Base.DTO;

namespace MetricsManufacturing_Base.DAO
{
    public class User_DAO
    {
        protected string StringConnection { get; } = WebConfigurationManager.ConnectionStrings["DatabaseCrud"].ConnectionString;

        public int SalvarUser(Usuario_DTO entity)
        {
            var resposta = 0;
            using (var conn = new SqlConnection(StringConnection))
            {
                SqlCommand cmd = new SqlCommand("[db_owner].[sp_Salva_User_Metricas]", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add(new SqlParameter("@nome", entity.Nome));
                cmd.Parameters.Add(new SqlParameter("@userflex", entity.Userflex));
                cmd.Parameters.Add(new SqlParameter("@nivel", entity.Nivel));
                cmd.Parameters.Add(new SqlParameter("@role", entity.Role));

                try
                {
                    conn.Open();
                    using (var reader = cmd.ExecuteReader(CommandBehavior.CloseConnection))
                    {

                        resposta = 1;

                    }
                }
                catch (Exception e)
                {
                    throw e;
                }
                return resposta;
            }
        }

        public int AtualizarUser(Usuario_DTO entity)
        {
            var resposta = 0;
            using (var conn = new SqlConnection(StringConnection))
            {
                SqlCommand cmd = new SqlCommand("[db_owner].[sp_Atualiza_Metricas_Users]", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add(new SqlParameter("@id", entity.Id));
                cmd.Parameters.Add(new SqlParameter("@nome", entity.Nome));
                cmd.Parameters.Add(new SqlParameter("@userflex", entity.Userflex));
                cmd.Parameters.Add(new SqlParameter("@role", entity.Role));

                List<Usuario_DTO> list = new List<Usuario_DTO>();
                Usuario_DTO p = null;
                try
                {
                    conn.Open();
                    using (var reader = cmd.ExecuteReader(CommandBehavior.CloseConnection))
                    {

                        resposta = 1;

                    }
                }
                catch (Exception e)
                {
                    throw e;
                }
                return resposta;
            }
        }


        public int DeleteUser(Usuario_DTO entity)
        {
            var resposta = 0;
            using (var conn = new SqlConnection(StringConnection))
            {
                SqlCommand cmd = new SqlCommand("[db_owner].[sp_DeletE_Metricas_User]", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add(new SqlParameter("@id", entity.Id));

                List<Usuario_DTO> list = new List<Usuario_DTO>();
                Usuario_DTO p = null;
                try
                {
                    conn.Open();
                    using (var reader = cmd.ExecuteReader(CommandBehavior.CloseConnection))
                    {

                        resposta = 1;

                    }
                }
                catch (Exception e)
                {
                    throw e;
                }
                return resposta;
            }

        }
    }
}
