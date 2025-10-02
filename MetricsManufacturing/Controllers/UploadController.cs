using MetricsManufacturing.Models;
using MetricsManufacturing_Base.BO;
using MetricsManufacturing_Base.DTO;
using MetricsManufacturing_Base.Entidades;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace MetricsManufacturing.Controllers
{
    public class UploadController : Controller
    {
        private UploadContext db = new UploadContext(); 
        // GET: Upload
        public ActionResult Upload()
        {
            return View(db.UploadModels.ToList());
        }
        public ActionResult Create()
        {
            return View();
        }

        //[HttpPost]
        //public ActionResult Upload(HttpPostedFileBase file)
        //{
        //    if (file != null && file.ContentLength > 0)
        //    {
        //        //var allowedExtensions = new[] { ".pptx" };
        //        //var extension = Path.GetExtension(file.FileName);
        //        //if (!allowedExtensions.Contains(extension.ToLower()))
        //        //{
        //        //    ModelState.AddModelError("File", "Somente arquivos PowerPoint são permitidos.");
        //        //    return View();
        //        //}

        //        using (var binaryReader = new BinaryReader(file.InputStream))
        //        {
        //            var fileData = binaryReader.ReadBytes(file.ContentLength);

        //            var uploadModel = new UploadModel();

        //            uploadModel.FileName = file.FileName;
        //            uploadModel.FileData = fileData;


        //            db.Uploads.Add(uploadModel);
        //            db.SaveChanges();
        //            ViewBag.Message = "Arquivo salvo com sucesso!";
        //        }
        //    }
        //    return View();
        //}

        //[HttpPost]

        //public ActionResult Upload(HttpPostedFileBase file)
        //{


        //    Imagem_BO bo = new Imagem_BO();
        //    UploadModel dto = new UploadModel();
        //    if (ModelState.IsValid)
        //    {

        //        using (var binaryReader = new BinaryReader(file.InputStream))
        //        {
        //            var fileData = binaryReader.ReadBytes(file.ContentLength);



        //            dto.FileName = file.FileName;
        //            dto.FileData = fileData;

        //        }


        //        if (bo.SalvaUpload(dto) == 1)
        //        {

        //            //UsuarioModel modelo = new UsuarioModel();
        //            //modelo.list_users = bo.Get_Users();
        //            return View();

        //        }
        //        else
        //        {
        //            return View();
        //        }

        //    }
        //    else
        //    {
        //        return View();
        //    }

        //}

        [HttpPost]
        public ActionResult Create(HttpPostedFileBase file)
        {
            if (file != null && file.ContentLength > 0)
            {
                var allowedExtensions = new[] { ".pptx", ".ppt" };
                var extension = Path.GetExtension(file.FileName);
                if (!allowedExtensions.Contains(extension.ToLower()))
                {
                    ModelState.AddModelError("File", "Somente arquivos PowerPoint são permitidos.");
                    return View();
                }

                using (var binaryReader = new BinaryReader(file.InputStream))
                {
                    var fileData = binaryReader.ReadBytes(file.ContentLength);
                    var uploadModel = new UploadModel
                    {
                        FileName = file.FileName,
                        FileData = fileData
                    };

                    db.UploadModels.Add(uploadModel);
                    db.SaveChanges();
                    ViewBag.Message = "Arquivo salvo com sucesso!";
                }
            }
            return View();
        }

        public ActionResult Download(int id)
        {
            // Busca o arquivo no banco de dados pelo ID
            var file = db.UploadModels.Find(id);
            if (file != null)
            {
                // Retorna o arquivo como um resultado de arquivo
                return File(file.FileData, "application/vnd.openxmlformats-officedocument.presentationml.presentation", file.FileName);
            }
            // Retorna um erro se o arquivo não for encontrado
            return HttpNotFound();
        }
    }
}