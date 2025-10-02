using MetricsManufacturing.Models;
using MetricsManufacturing_Base.BO;
using MetricsManufacturing_Base.DTO;
using MetricsManufacturing_Base.Entidades;
using MetricsManufacturing_Base.Repositorio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace MetricsManufacturing.Controllers
{
    public class UserController : Controller
    {
        public ActionResult Index()
        {
            Login_BO bo = new Login_BO();
            UsuarioModel model = new UsuarioModel();
            model.list_users = bo.Get_Users();
            return View(model);

        }

        public ActionResult Create()
        {
            Login_BO bo = new Login_BO();
            UsuarioModel model = new UsuarioModel();
            model.list_users = bo.Get_Users();
            return View(model);
        }

        [HttpPost]

        public ActionResult Create(string nome, string user, string role)
        {
      
            int nivel = 1;
            Login_BO bo = new Login_BO();
            Usuario_DTO dto = new Usuario_DTO();
            if (ModelState.IsValid)
            {
                dto.Nome = nome;
                dto.Userflex = user;
                dto.Nivel = nivel;
                dto.Role = role;

                if (bo.SalvaUser(dto) == 1)
                {
          
                    UsuarioModel modelo = new UsuarioModel();
                    modelo.list_users = bo.Get_Users();
                    return View("~/Views/User/Index.cshtml" ,modelo);
              
                }
                else
                {
                    return View("~View/User/Create.cshtml");
                }

            }
            else
            {
                return View("~View/User/Create.cshtml");
            }

        }

        public ActionResult UserUpdate(string Id, string nome,string userFlex,string role)
        {
            UsuarioModel model = new UsuarioModel();
            Usuario_DTO dto = new Usuario_DTO();
            dto.Id = Convert.ToInt32(Id);
            dto.Nome = nome;
            dto.Userflex= userFlex;
            dto.Role = role;

           
            model.user = dto;
            return View("~/Views/User/Edit.cshtml", model);
        }
        [HttpPost]
        public ActionResult UserUpdate(int id, string nome,string userFlex,string role)
        {
            if (ModelState.IsValid)
            {
                Login_BO bo = new Login_BO();
                Usuario_DTO dto = new Usuario_DTO();
                dto.Id = id;
                dto.Nome= nome;
                dto.Userflex = userFlex;
                dto.Role= role; 
 
                if (bo.AtualizarUser(dto) == 1)
                {
                    UsuarioModel modelo = new UsuarioModel();
                    modelo.list_users = bo.Get_Users();
                    return View("~/Views/User/Index.cshtml", modelo);
                }

               return View(dto);
            }

            return View();

        }


        public ActionResult UserDelete(string Id, string nome, string userFlex, string role)
        {
            UsuarioModel model = new UsuarioModel();
            Usuario_DTO dto = new Usuario_DTO();
            dto.Id = Convert.ToInt32(Id);
            dto.Nome = nome;
            dto.Userflex = userFlex;
            dto.Role = role;


            model.user = dto;
            return View("~/Views/User/Delete.cshtml", model);
        }

        [HttpPost]
        public ActionResult UserDelete(int id, string nome, string userFlex, string role)
        {

            Login_BO bo = new Login_BO();
            Usuario_DTO dto = new Usuario_DTO();
            dto.Id = id;
            dto.Nome = nome;
            dto.Userflex = userFlex;
            dto.Role = role;

            if (bo.DeleteUser(dto) == 1)
            {
                UsuarioModel modelo = new UsuarioModel();
                modelo.list_users = bo.Get_Users();
                return View("~/Views/User/Index.cshtml", modelo);
            }

            return View(dto);
        }


    }
}



