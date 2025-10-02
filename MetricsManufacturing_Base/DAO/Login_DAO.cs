using MetricsManufacturing_Base.DTO;
using Microsoft.Security.Application;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Configuration;

namespace MetricsManufacturing_Base.DAO
{
    public class Login_DAO
    {

        protected string StringConnection { get; } = WebConfigurationManager.ConnectionStrings["DatabaseCrud"].ConnectionString;

        public Gestor_DTO ChecarUser2(Flex_AD user)
        {
            Gestor_DTO toReturn = null;
            using (var conn = new SqlConnection(StringConnection))
            {
                SqlCommand cmd = new SqlCommand("[db_owner].[sp_Devolucao_Logar_User]", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add(new SqlParameter("@username", user.sam_name));


                try
                {
                    conn.Open();
                    using (var reader = cmd.ExecuteReader(CommandBehavior.CloseConnection))
                    {
                        if (reader.HasRows && reader.Read())
                        {
                            toReturn = new Gestor_DTO();
                            toReturn.IDGESTOR = (long)reader["ID"];
                            toReturn.NOME = Sanitizer.GetSafeHtmlFragment(reader["NOME"].ToString());
                            toReturn.USERFLEX = Sanitizer.GetSafeHtmlFragment(reader["UserFlex"].ToString());
                            toReturn.NIVEL = Sanitizer.GetSafeHtmlFragment(reader["NIVEL"].ToString());
                            toReturn.ROLE = Sanitizer.GetSafeHtmlFragment(reader["ROLE"].ToString());
                        }
                    }

                }
                catch (Exception e)
                {
                    throw e;
                }
                return toReturn;
            }
        }
        public List<Usuario_DTO> Get_Users()
        {
            using (var conn = new SqlConnection(StringConnection))
            {
                SqlCommand cmd = new SqlCommand("[db_owner].[sp_Metricas_USERS]", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                Usuario_DTO p = null;
                List<Usuario_DTO> list = new List<Usuario_DTO>();
                try
                {
                    conn.Open();
                    using (var reader = cmd.ExecuteReader(CommandBehavior.CloseConnection))
                    {
                        while (reader.Read())
                        {
                            p = new Usuario_DTO();
                            p.Id = (int)reader["ID"];
                            p.Nome = Sanitizer.GetSafeHtmlFragment(reader["nome"].ToString());
                            p.Userflex = Sanitizer.GetSafeHtmlFragment(reader["userflex"].ToString());
                            //p.Nivel = Sanitizer.GetSafeHtmlFragment(reader["nivel"].ToString());
                            p.Nivel = (int)reader["nivel"];
                            p.Role = Sanitizer.GetSafeHtmlFragment(reader["role"].ToString());
                            list.Add(p);
                        }
                    }
                }
                catch (Exception e)
                {
                    throw e;
                }
                return list;
            }
        }

        //public int SalvaUser(Usuario_DTO entity)
        //{
        //    var resposta = 0;
        //    using (var conn = new SqlConnection(StringConnection))
        //    {
        //        SqlCommand cmd = new SqlCommand("[db_owner].[sp_Devolution_Insere_User]", conn);
        //        cmd.CommandType = CommandType.StoredProcedure;

        //        cmd.Parameters.Add(new SqlParameter("@nome", entity.NOME));
        //        cmd.Parameters.Add(new SqlParameter("@user", entity.USERFLEX));
        //        cmd.Parameters.Add(new SqlParameter("@role", entity.ROLE));
        //        try
        //        {
        //            conn.Open();
        //            using (var reader = cmd.ExecuteReader(CommandBehavior.CloseConnection))
        //            {
        //                resposta = 1;
        //            }
        //        }
        //        catch (Exception e)
        //        {
        //            throw e;
        //        }
        //        return resposta;
        //    }
        //}
    }
}
