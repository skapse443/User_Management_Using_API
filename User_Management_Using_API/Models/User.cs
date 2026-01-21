using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace User_Management_Using_API.Models
{
    public class User
    {
        [Key]
        public int uid { get; set; }

        public string uname { get; set; }
        public string uemail { get; set; }
        public string upass { get; set; }


    }
}