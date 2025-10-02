using MetricsManufacturing.Models;
using MetricsManufacturing_Base.BO;
using MetricsManufacturing_Base.Entidades;
using MetricsManufacturing_Base.Repositorio;
using PagedList;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace MetricsManufacturing.Controllers
{
    public class HomeController : Controller
    {
        private IRepositorio<Imagem> _repositorio;
        //private ImagemContext db = new ImagemContext();
        //public HomeController(ImagemContext context)
        //{
        //    db = context;
        //}
        public HomeController()
        {
            _repositorio = new ImagemRepositorio(new ImagemContext());      
        }
        public ActionResult Index(int?pagina)
        {
            //using (ImagemContext db = new ImagemContext())
            //{
            //    var imagens = db.Metricas_Imagens.ToList();
            //    return View(imagens);
            //}
            UsuarioModel model = new UsuarioModel();
            User_BO bo = new User_BO();
            model.list_users = bo.Get_Users();
            ViewBag.user = model.list_users[0].Role;


            int page = 10;
            int PageNumber = pagina ?? 1;
            return View(_repositorio.GetAllRepositorio().ToPagedList(PageNumber,page));


            //var imagens = db.Metricas_Imagens.ToList();   estou tentando carregar o model para  alimentar as fotos na pagina principal.
            // return View(/*imagens*/);

            //Imagem_BO bo = new Imagem_BO();
            //ImagemModel model = new ImagemModel();
            //model.imagem_DTOs = bo.Get_Images();
            //return View(model);    


        }
        public ActionResult Configuration()
        {
            return View();
        }
        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }

        public ActionResult ExibirImagem(int id)
        {
            using (ImagemContext db = new ImagemContext())
            {
                var arquivoRetorno = db.Metricas_Imagens.Find(id);
                return File(arquivoRetorno.Image, arquivoRetorno.ImagemTipo);
            }
        }
    }
}