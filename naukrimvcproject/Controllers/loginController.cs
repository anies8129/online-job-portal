using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using naukrimvcproject.Models;

namespace naukrimvcproject.Controllers
{
    public class loginController : Controller
    {
        // GET: login
        naukrimvcEntities obj = new naukrimvcEntities();
        public ActionResult login_load()
        {
            return View();
        }
        public ActionResult login_click(logincls clsobj)
        {
            if (ModelState.IsValid)
            {
                var getid = obj.sp_loginidcountget(clsobj.username, clsobj.password).FirstOrDefault();
                int id = Convert.ToInt32(getid);
                if (getid >= 1)
                {
                    var logid = obj.sp_selectlogid(clsobj.username, clsobj.password).FirstOrDefault();
                    int uid = Convert.ToInt32(logid);
                    Session["lid"] = uid;
                    var log_type = obj.sp_selectusertype(clsobj.username, clsobj.password).FirstOrDefault();
                    if (log_type == "user")
                    {
                        return RedirectToAction("jobsearch_load","jobsearch");
                    }
                    else if (log_type == "company")
                    {
                        return RedirectToAction("companyhome");
                    }


                }
                else
                {
                    ModelState.Clear();
                    clsobj.msg = "inavild username and password";
                    return View("login_load", clsobj);
                }


            }
            return View("login_load", clsobj);
        }
        public ActionResult userhome()
        {
            //var result = obj.sp_jobselect().ToList();
            //var jobs = result.Select(x => new jobcls
            //{
            //    job_tit = x.job_title,
            //    exp = x.experience,
            //    skills = x.skills,
            //    salary = x.salary,
            //    lastdate = x.last_date,
            //    jbstatus = x.job_status
            //}).ToList();

            return View();
        }
        public ActionResult companyhome()
        {
            return View();
        }
    }
}
