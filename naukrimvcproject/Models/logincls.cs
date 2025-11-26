using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace naukrimvcproject.Models
{
    public class logincls
    {
        [Required(ErrorMessage = "enter your username")]
        public string username { get; set; }
        [Required(ErrorMessage = "enter your password")]
        public string password { get; set; }
        public string msg { get; set; }
    }
}