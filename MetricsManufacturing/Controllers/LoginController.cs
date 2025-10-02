using MetricsManufacturing.Models;
using MetricsManufacturing_Base.BO;
using MetricsManufacturing_Base.DTO;
using MetricsManufacturing_Base.Repositorio;
using Microsoft.AspNet.Identity;
using Microsoft.Owin.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;

namespace MetricsManufacturing.Controllers
{
    public class LoginController : Controller
    {
        // GET: Login
        public ActionResult Index()
        {
            Login_BO boLogin = new Login_BO();
            LoginModel model = new LoginModel();
            return View(model);
        }

        public ActionResult Login(string returnURL = "Index")
        {
            @ViewBag.ReturnUrl = returnURL;
            try
            {
                var ctx = Request.GetOwinContext();
                var auth = ctx.Authentication;
                auth.SignOut(Microsoft.AspNet.Identity.DefaultAuthenticationTypes.ApplicationCookie);
                //Session.Abandon();
                //Session.Clear();
                //Session.RemoveAll();
            }
            catch (Exception) { }


            return View(new UserLoginModel());
        }

        [HttpPost]
        [AllowAnonymous]
        public ActionResult Login(UserLoginModel login, string returnUrl = "Index")
        {
            try
            {
                if (!Url.IsLocalUrl(returnUrl) || returnUrl == "Login")
                {
                    returnUrl = Url.Action("Index", "Home");
                }

                Flex_AD current_user = new Flex_AD().get_user(login.User.ToString(), login.Password.ToString());
                //Flex_AD cuuuuurrrr = current_user.get_user_by_id(login.User.ToString());

                if (current_user == null)
                {
                    @TempData["msg"] = "<script language='javascript' type='text/javascript'>alert('Usuário não Cadastrado!');</script>";
                    return RedirectToAction("Login", new { returnUrl = returnUrl });
                }
                else
                {
                    if (current_user.check_pwd == true && current_user.pwd_ok == false)
                    {
                        @TempData["msg"] = "<script language='javascript' type='text/javascript'>alert('Senha incorreta, tente novamente.');</script>";
                        return RedirectToAction("Login", new { returnUrl = returnUrl });
                    }
                }

                LoginModel model = new LoginModel();
                Gestor_DTO gestor_dto = VerificarUser(current_user);
                model.Login.ID = gestor_dto.IDGESTOR;
                List<Claim> claims = new List<Claim>()
                {
                    new Claim("UserName", current_user.user_name),
                    new Claim("SamName", current_user.sam_name),
                    new Claim("UserEmail", current_user.email),
                    new Claim("JobTitle", current_user.job_title),
                    new Claim("UserCountry", current_user.country),
                    new Claim("Workday", current_user.wd_number),
                    new Claim("ID_Gestor", model.Login.ID.ToString()),
                    new Claim(ClaimTypes.Name, current_user.user_name.ToUpper()),
                    new Claim(ClaimTypes.Email, current_user.email),
                    new Claim(ClaimTypes.NameIdentifier, current_user.sam_name),
                    new Claim(ClaimTypes.Role, gestor_dto.ROLE)
                };


                ClaimsIdentity identity = new ClaimsIdentity(claims, DefaultAuthenticationTypes.ApplicationCookie, ClaimTypes.Name, ClaimTypes.Role);
                //ClaimsPrincipal principal = new ClaimsPrincipal(new[] { identity });
                var ctx = Request.GetOwinContext();
                IAuthenticationManager auth = ctx.Authentication;
                auth.SignOut(DefaultAuthenticationTypes.ExternalCookie);
                identity.AddClaim(new Claim("LoginTime", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")));
                auth.SignIn(identity);
                Session["USER"] = current_user.user_name.ToString();
                Session["GESTOR_ID"] = model.Login.ID;


                return RedirectToAction("Index", "Home");

                //return View("~/Views/Home/Index.cshtml");
            }
            catch (Exception e)
            {
                @TempData["msg"] = "<script language='javascript' type='text/javascript'>alert('Erro ao logar');</script>";
                TempData["Error"] = "Login Fail!";
                return RedirectToAction("Login", new { returnUrl = returnUrl });
            }
        }

        public ActionResult Logout()
        {
            FormsAuthentication.SignOut();
            Session.Abandon();
            Session.Clear();
            Session.RemoveAll();

            var ctx = Request.GetOwinContext();
            var auth = ctx.Authentication;
            auth.SignOut();

            return RedirectToAction("Login", "Login");
        }
        public Gestor_DTO VerificarUser(Flex_AD current_user)
        {
            Login_BO loginBo = new Login_BO();
            return loginBo.ChecarUser(current_user);
        }

        public ActionResult Home()
        {
            return View();
        }
    }
}