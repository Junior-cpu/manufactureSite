using MetricsManufacturing_Base.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MetricsManufacturing_Base.Repositorio
{
    public class ImageRepositorio
    {
        private readonly ImagemContext2 _context;

        public ImageRepositorio(ImagemContext2 context)
        {
            _context = context;
        }

        public List<ImagemModel2>GetImages()
        {
            return _context.Metricas_Imagens.Select(m => new ImagemModel2
            {
                Id = m.Id,
                Nome = m.Nome,
                Image = m.Image         // $"data:image/jpeg;base64,{Convert.ToBase64String(m.)}"
            }).ToList();    
        }
    }
}
