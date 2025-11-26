using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using naukrimvcproject.Models;

namespace naukrimvcproject.Controllers
{
    public class userregController : Controller
    {
        // GET: userreg
        naukrimvcEntities obj = new naukrimvcEntities();
        public ActionResult userinsert_load()
        {
            userinsert usr = new userinsert();
            usr.myfavqual = getqualifdata();
            return View(usr);
        }
        public List<checkboxlisthelper> getqualifdata()//function for checkboxlist
        {
            List<checkboxlisthelper> sts = new List<checkboxlisthelper>//helper class
            {
                new checkboxlisthelper{value="sslc",text="sslc",ischecked=true},

                new checkboxlisthelper{value="plus2",text="plus2",ischecked=false},

                new checkboxlisthelper{value="BCA",text="BCA",ischecked=false},

                new checkboxlisthelper{value="BSc Computer Science",text="Bsc Computer Science",ischecked=false},

                new checkboxlisthelper{value="BTECH",text="BTECH",ischecked=false},
            };

            return sts;
        }
        public ActionResult userinsert_click(userinsert clsobj)
        {

            if (ModelState.IsValid)
            {

                var quid = string.Join(",", clsobj.selectedqual);//convert the array property into string and save it in the variable quid
                clsobj.quali = quid;
                clsobj.myfavqual = getqualifdata();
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
                obj.sp_userinsert(regid, clsobj.name, clsobj.age, clsobj.address, clsobj.phone, clsobj.location, clsobj.email, clsobj.gender, clsobj.quali, clsobj.exp, clsobj.skills);
                obj.sp_loginsert(regid, clsobj.username, clsobj.pwd, "user");
                clsobj.msg = "inserted";
                return View("userinsert_load", clsobj);
            }
            else
            {
                userinsert usr = new userinsert();
                usr.myfavqual = getqualifdata();
                //return View(usr);

            }

            return View("userinsert_load", clsobj);

        }
    }
}
