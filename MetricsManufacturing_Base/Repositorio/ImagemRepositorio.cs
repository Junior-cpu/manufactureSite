using MetricsManufacturing_Base.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MetricsManufacturing_Base.Repositorio
{
    public class ImagemRepositorio : IRepositorio<Imagem>
    {
        private ImagemContext _context;
        public ImagemRepositorio(ImagemContext context)
        {
            _context = context;   
        }

        public IEnumerable<Imagem> GetAllImage()
        {
            throw new NotImplementedException();
        }

        public IEnumerable<Imagem> GetAllRepositorio()
        {
           return _context.Metricas_Imagens.ToList();
        }
    }
}
