using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Web;
using System.Web.Mvc;
using User_Management_Using_API.Models;

namespace User_Management_Using_API.Controllers
{   
    
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            return View();
        }

        HttpClient c1 = new HttpClient();
     
        public ActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Register(User u)
        {   
            c1.BaseAddress = new Uri("https://localhost:44361/Api/Sample");
            var postTask = c1.PostAsJsonAsync<User>("", u);
            postTask.Wait();

            return RedirectToAction("UserDetails");
        }     

        public ActionResult UserDetails()
        {
            return View();
        }
    }
}