using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using naukrimvcproject.Models;
using System.Data;
using System.Data.SqlClient;
using System.IO;

namespace naukrimvcproject.Controllers
{
    public class addapplicationController : Controller
    {
        // GET: addapplication
        naukrimvcEntities obj = new naukrimvcEntities();
        public ActionResult application_load(int jid, int cid)
        {
            TempData["cid"] = cid;
            Session["jid"] = jid;
            TempData["Jid"] = jid;
            int userid = Convert.ToInt32(Session["lid"]);
            int jobid = Convert.ToInt32(Session["jid"]);
            var i = obj.sp_countofappid(userid, jobid).FirstOrDefault();

            if (i == 1)
            {
                TempData["msg"] = "you have already applied for this postion";
                return RedirectToAction("jobsearch_load", "jobsearch");
            }
            return View();

        }
        public ActionResult application_click(apllcls clsobj, HttpPostedFileBase file)
        {
            if (ModelState.IsValid)
            {
                if (file.ContentLength > 0)
                {
                    string fname = Path.GetFileName(file.FileName);//to set the fileupload
                    var s = Server.MapPath("~/cv");//save the image in photo floder
                    string pa = Path.Combine(s, fname);//combine both file and photo
                    file.SaveAs(pa);//save 
                    var fullpath = Path.Combine("~/cv", fname);
                    clsobj.cv = fullpath;
                }
                DateTime cdate = DateTime.Today;
                string currentdate = Convert.ToString(cdate);
                clsobj.app_date = currentdate;
                clsobj.userid = Convert.ToInt32(Session["lid"]);
                clsobj.cid = Convert.ToInt32(TempData["cid"]);
                clsobj.jid = Convert.ToInt32(Session["jid"]);
                obj.sp_applicationisnert(clsobj.jid, clsobj.cid, clsobj.userid, clsobj.cv, clsobj.app_date, "apply");




                return RedirectToAction("jobsearch_load", "jobsearch");
            }
            else
            {
                return View("application_load", clsobj);
            }
        }
    }
}
    