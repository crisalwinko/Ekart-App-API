using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EkartAPI.Models
{
    public class Userclass
    {
    }

    public class Usersignup { 
        public int userid { get; set; }
        public string username { get; set; }
        public string password { get; set; }
        public string email { get; set; }
        public string mobile { get; set; }
    }
}