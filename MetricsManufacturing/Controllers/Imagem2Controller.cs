using MetricsManufacturing_Base.Entidades;
using MetricsManufacturing_Base.Repositorio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace MetricsManufacturing.Controllers
{
    public class Imagem2Controller : Controller
    {
        // GET: Imagem2
        //private readonly Imagem2Repository _repository;
        private IRepositorio<ImagemModel2> _repository;
        private ImagemContext2 db = new ImagemContext2();
        public Imagem2Controller()
        {
            _repository = new Imagem2Repository(new ImagemContext2());    
        }
        public ActionResult Index()
        {
            var images = _repository.GetAllImage();
            return View(images);
        }
    }
}