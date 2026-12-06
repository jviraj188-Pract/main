using LoginMVC.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices.ComTypes;
using System.Security.Cryptography.X509Certificates;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;

namespace LoginMVC.Controllers
{
    public class UserController : Controller
    {
        EmpolyeeEntities ctx=new EmpolyeeEntities();

        // GET: User
        public ActionResult Index()
        {
            return View();
        }


        [HttpPost]
        public ActionResult Index(Userlogin log) 
        {

            var data = ctx.tbllogins.FirstOrDefault(s => s.LoginEmail == log.LoginEmail && s.Password == log.Password);
            if (data != null)
            {
                FormsAuthentication.SetAuthCookie(log.LoginEmail, false);
                return RedirectToAction("Welcome"); 

            }

            return RedirectToAction("Index");

           
        
        }



        [HttpGet]
        [Authorize]

        public ActionResult Welcome()
        { 
        
            return View();
        
        }


    }
}