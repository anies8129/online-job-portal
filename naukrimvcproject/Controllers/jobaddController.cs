using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using naukrimvcproject.Models;

namespace naukrimvcproject.Controllers
{
    public class jobaddController : Controller
    {
        // GET: jobadd
        naukrimvcEntities obj = new naukrimvcEntities();
        public ActionResult job_load()
        {
            return View();
        }
        public ActionResult job_insertclick(jobcls clsobj)
        {
            if (ModelState.IsValid)
            {
                obj.sp_jobinsert(Convert.ToInt32(Session["lid"]), clsobj.skills, clsobj.exp, clsobj.job_tit,clsobj.lastdate, clsobj.loc, clsobj.salary, "open");
                clsobj.msg = "job added sucessfully";
                return View("job_load", clsobj);
            }
            return View("job_load", clsobj);
        }
    }
}
