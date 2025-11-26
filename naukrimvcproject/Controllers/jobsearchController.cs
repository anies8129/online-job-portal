using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using naukrimvcproject.Models;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

namespace naukrimvcproject.Controllers
{
    public class jobsearchController : Controller
    {
        // GET: jobsearch
        naukrimvcEntities obj = new naukrimvcEntities();

        public ActionResult jobsearch_load()
        {
            return View(getjoblist());
        }
        private jobsearchcls getjoblist()
        {
            var joblists = new jobsearchcls();
            List<string> lst = new List<string>();
            var job = obj.jobs.ToList();
            foreach (var j in job)
            {
                var jbobj = new joblist();

                jbobj.jobid = j.job_id;
                jbobj.companyid = j.company_id;
                jbobj.job_title = j.job_title;
                jbobj.skills = j.skills;
                jbobj.experience = j.experience;
                jbobj.jobstatus = j.job_status;
                jbobj.lastdate = j.last_date; 
                jbobj.loc = j.location;
                jbobj.salary = j.salary;

                joblists.selectjob.Add(jbobj);
            }
            return joblists;
        }
        public ActionResult searchjob_click(jobsearchcls clsobj)
        {
            string qry = "";

            if (!string.IsNullOrWhiteSpace(clsobj.insertse.skills))
            {
                qry += " and skills like '%" + clsobj.insertse.skills + "%'";
            }
            if (!string.IsNullOrWhiteSpace(clsobj.insertse.experience))
            {
                qry = " and experience like '%" + clsobj.insertse.experience + "%'";
            }
            if (!string.IsNullOrWhiteSpace(clsobj.insertse.loc))
            {
                qry += " and location like '%" + clsobj.insertse.loc + "%'";
            }
            return View("jobsearch_load",getdata(clsobj, qry));
        }
        private jobsearchcls getdata(jobsearchcls clsobj, string qry)
        {
            using (var con = new SqlConnection(ConfigurationManager.ConnectionStrings["testcon"].ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("sp_jobsearches", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@qry", qry);
                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                var jlist = new jobsearchcls();
                while (dr.Read())
                {
                    var jobcls = new joblist();
                    jobcls.companyid = Convert.ToInt32(dr["company_id"]);
                    jobcls.job_title = dr["job_title"].ToString();
                    jobcls.jobstatus = dr["job_status"].ToString();
                    jobcls.salary = dr["salary"].ToString();
                    jobcls.experience = dr["experience"].ToString();
                    jobcls.skills = dr["skills"].ToString();
                    jobcls.loc = dr["location"].ToString();
                    jobcls.lastdate = dr["last_date"].ToString();
                    // Add more properties as needed
                    jlist.selectjob.Add(jobcls);
                }
                con.Close();
                return jlist;
            }
        }
    }
}