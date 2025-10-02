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
    public class Imagem_BO
    {
        public List<Imagem_DTO> Get_Images()
        {
            List<Imagem_DTO> list = new List<Imagem_DTO>();
            Imagem_DAO img = new Imagem_DAO();
            list = img.Get_Images();
            return list;
        }

        public int SalvaUpload(UploadModel entity)
        {
            int resposta = 0;
            UploadModel dto = new UploadModel();
            Imagem_DAO dao = new Imagem_DAO();

            resposta = dao.SalvarUpload(entity);
            return resposta;
        }
    }
}
