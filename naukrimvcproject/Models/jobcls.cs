using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace naukrimvcproject.Models
{
    public class jobcls
    {
        public int cid { get; set; }
        public string job_tit { get; set; }
        public string skills { get; set; }
        public string exp { get; set; }
        public string jbstatus { get; set; }
        public string lastdate { get; set; }
        public string loc { get; set; }
        public string salary { get; set; }
        public string msg { get; set; }
    }
}