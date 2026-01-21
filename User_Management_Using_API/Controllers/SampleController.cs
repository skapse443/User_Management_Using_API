using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Runtime.InteropServices;
using System.Web.Http;
using User_Management_Using_API.Models;

namespace User_Management_Using_API.Controllers
{
    public class SampleController : ApiController
    {
        UserContext u1 = new UserContext();

        [HttpPost]
        public string one(User u)
        {   
            u1.Users.Add(u);
            u1.SaveChanges();
            return "Registration SuccessFul";
        }

        [HttpGet]
        public List<User> GetUsers()
        {
            return u1.Users.ToList();
        }

        [HttpDelete]
        public string three(int id)
        {
           var x =  u1.Users.Find(id);
            u1.Users.Remove(x);
            u1.SaveChanges();
            return "Deleted Successfully";
        }
        [HttpGet]
        public User Four(int id)
        {
            return u1.Users.Find(id);
        }



    }
}
