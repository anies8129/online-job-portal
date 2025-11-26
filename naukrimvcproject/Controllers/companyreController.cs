using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using naukrimvcproject.Models;

namespace naukrimvcproject.Controllers
{
    public class companyreController : Controller
    {
        // GET: jobsearch
        naukrimvcEntities obj = new naukrimvcEntities();
        public ActionResult insertcomp_load()
        {
            return View();
        }
        public ActionResult Insertcomp_click(companyinsert cls)
        {
            if (ModelState.IsValid)
            {
                var getmaxid = obj.sp_loginidmax().FirstOrDefault();
                int m = Convert.ToInt32(getmaxid);
                int regid = 0;
                if (m == 0)
                {
                    regid = 1;
                }
                else
                {
                    regid = m + 1;
                }
               obj.sp_companyinsert(regid, cls.cname, cls.cdesc, cls.caddr, cls.phone, cls.cweb);
                obj.sp_loginsert(regid, cls.username, cls.confirmpassword, "company");
                cls.msg = "registered sucessfully";
                return View("insertcomp_load", cls);
            }
            else
            {
                return View("insertcomp_load", cls);
            }
        }
    }
}
   