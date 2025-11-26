using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace naukrimvcproject.Models
{
    public class jobsearchcls
    {
        public jobsearchcls()
        {
            selectjob = new List<joblist>();
            insertse = new joblist();
        }
        public joblist insertse { set; get; }
        public List<joblist> selectjob { get; set; }
    }
    public class joblist
    {
        public int jobid { get; set; }
        public int companyid { get; set; }
        public string job_title { get; set; }
        public string skills { get; set; }
        public string experience { get; set; }
        public string jobstatus { get; set; }
        public string lastdate { get; set; }
        public string loc { get; set; }
        public string salary { get; set; }
    }
}