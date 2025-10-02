using MetricsManufacturing_Base.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MetricsManufacturing_Base.Repositorio
{
    public class Imagem2Repository : IRepositorio<ImagemModel2>
    {
        private readonly ImagemContext2 _context;

        public Imagem2Repository(ImagemContext2 context)
        {
            _context = context;    
        }

        public IEnumerable<ImagemModel2> GetAllImage()
        {
            return _context.Metricas_Imagens.Select(c => new ImagemModel2
            {
                Id = c.Id,
                Nome = c.Nome,
                Image = c.Image
                //Base64String = $"data:image/jpeg;base64,{Convert.ToBase64String(c.Image)}" // Converte para Base64

            }).ToList();
            //return _context.Metricas_Imagens.ToList();
        }

        public IEnumerable<ImagemModel2> GetAllRepositorio()
        {
            throw new NotImplementedException();
        }

        //public List<ImagemModel2> GetImages() 
        //{
        //    return _context.Metricas_Imagens.Select(c => new ImagemModel2
        //    {
        //        Id = c.Id,
        //        Nome = c.Nome,
        //        //Base64String = $"data:image/jpeg;base64,{Convert.ToBase64String(c.Image)}" // Converte para Base64

        //    }).ToList();
        //}
    }
}

