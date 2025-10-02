using MetricsManufacturing.Models;
using MetricsManufacturing_Base.Entidades;
using MetricsManufacturing_Base.Repositorio;
using Microsoft.Graph;
using PagedList;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace MetricsManufacturing.Controllers
{
    public class ImagemController : Controller
    {
        private IRepositorio<Imagem> _repositorio;
        private ImagemContext db = new ImagemContext();

        public ImagemController()
        {
            _repositorio = new ImagemRepositorio(new ImagemContext());
        }
        // GET: Imagem
        public ActionResult Index(int? pagina)
        {
            int page = 10;
            int PageNumber = pagina ?? 1;
            return View(_repositorio.GetAllRepositorio().ToPagedList(PageNumber,page));
        }

       public ActionResult Create()
        {
            return View();
        }
  

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "Id,Nome,Imagem,ImagemTipo")] Imagem imagem, HttpPostedFileBase upload)
        {
            if (ModelState.IsValid)
            {
                if (upload != null && upload.ContentLength > 0)
                {
                    var arqImagem = new Imagem
                    {
                        ImagemTipo = upload.ContentType
                    };

                    using (var reader = new BinaryReader(upload.InputStream))
                    {
                        arqImagem.Image = reader.ReadBytes(upload.ContentLength);
                    }
                    imagem.Nome = upload.FileName;
                    imagem.Image = arqImagem.Image;
                    imagem.ImagemTipo = arqImagem.ImagemTipo;
                }

                db.Metricas_Imagens.Add(imagem);
                db.SaveChanges();

              
                TempData["Mensagem"] = "foto adicionanda com sucesso!!!";
                return RedirectToAction("Index");

            }

            return View(imagem);
        }

        public ActionResult ExibirImagem(int id)
        {
            using (ImagemContext db = new ImagemContext())
            {
                var arquivoRetorno = db.Metricas_Imagens.Find(id);
                return File(arquivoRetorno.Image, arquivoRetorno.ImagemTipo);
            }
        }
        public ActionResult Delete(int?id)
        {
            Imagem imagem = db.Metricas_Imagens.Find(id);
            if(imagem == null)
            {
                return HttpNotFound();
            }
            return View(imagem);
        }


        [HttpPost]
        public ActionResult Delete(int id)
        {
            Imagem imagem = db.Metricas_Imagens.Find(id);
            db.Metricas_Imagens.Remove(imagem);
            db.SaveChanges();
            TempData["Mensagem1"] = string.Format("{0} : a imagem foi excluida com sucesso", imagem.Nome);
            return RedirectToAction("Index");
        }
  


    }

}