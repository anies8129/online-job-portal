using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace naukrimvcproject.Models
{
    public class companyinsert
    {
        public int cid { set; get; }
       // [Required(ErrorMessage ="enter your company name")]
        public string cname { set; get; }
       // [Required(ErrorMessage = "enter your company details")]
        public string caddr { set; get; }
        //[Required(ErrorMessage = "enter your company address")]
        public long phone { set; get; }
        public string cweb { set; get; }
        //[Required(ErrorMessage = "enter your company website")]
        public string cdesc { set; get; }
        //[Required(ErrorMessage = "enter your company username")]
        public string username { set; get; }
        public string pwd { set; get; }
       // [Compare("pwd",ErrorMessage = "passsword missmatch")]
        public string confirmpassword { set; get; }
        public string msg { set; get; }
    }
}