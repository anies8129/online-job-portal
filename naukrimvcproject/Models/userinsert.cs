using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace naukrimvcproject.Models
{
    public class checkboxlisthelper //checkboxlist(helperclass)
    {
        public string value { get; set; }
        public string text { get; set; }
        public bool ischecked { get; set; }
    }
    public class userinsert
    {
        public userinsert()
        {
            myfavqual = new List<checkboxlisthelper>(); // Initialize to avoid null errors
        }
        public List<checkboxlisthelper> myfavqual { get; set; }
        public string[] selectedqual { get; set; }

        [Required(ErrorMessage = "enter your name")]
        public string name { get; set; }
        [Range(18, 50, ErrorMessage = "enter your age")]
        public int age { get; set; }
        [Required(ErrorMessage = "enter your address")]
        public string address { get; set; }
        [EmailAddress(ErrorMessage = "enter a vaild email adddress")]
        public string email { get; set; }
        public long phone { get; set; }
        [Required(ErrorMessage = "enter your location")]
        public string location { get; set; }

        public string gender { get; set; }

        public string quali { get; set; }
        [Required(ErrorMessage = "enter your experience")]
        public string exp { get; set; }
        [Required(ErrorMessage = "enter your skills")]
        public string skills { get; set; }
        [Required(ErrorMessage = "enter your username")]
        public string username { get; set; }
        public string pwd { get; set; }
        [Compare("pwd", ErrorMessage = "password mismatch")]
        public string confrimpwd { get; set; }
        public string msg { get; set; }
    }
}
