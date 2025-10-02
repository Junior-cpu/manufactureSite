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
using MetricsManufacturing_Base.Entidades;

namespace MetricsManufacturing_Base.DAO
{
    public class Imagem_DAO
    {
        protected string StringConnection { get; } = WebConfigurationManager.ConnectionStrings["DatabaseCrud"].ConnectionString;

        public List<Imagem_DTO> Get_Images()
        {
            using (var conn = new SqlConnection(StringConnection))
            {
                SqlCommand cmd = new SqlCommand("[db_owner].[Metricas_Get_Img]", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                Imagem_DTO p = null;
                List<Imagem_DTO> list = new List<Imagem_DTO>();
                try
                {
                    conn.Open();
                    using (var reader = cmd.ExecuteReader(CommandBehavior.CloseConnection))
                    {
                        while (reader.Read())
                        {
                            p = new Imagem_DTO();
                            p.ID = (int)reader["ID"];
                            p.Nome = Sanitizer.GetSafeHtmlFragment(reader["nome"].ToString());
                            //p.Imagem = (byte)(reader["Imagem"]);
                            p.ImagemTipo = Sanitizer.GetSafeHtmlFragment(reader["ImagemTipo"].ToString());
                       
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

        public int SalvarUpload(UploadModel entity)
        {
            var resposta = 0;
            using (var conn = new SqlConnection(StringConnection))
            {
                SqlCommand cmd = new SqlCommand("[db_owner].[sp_Salva_Upload_Metricas]", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add(new SqlParameter("@filename", entity.FileName));
                cmd.Parameters.Add(new SqlParameter("@filedata", entity.FileData));
           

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
