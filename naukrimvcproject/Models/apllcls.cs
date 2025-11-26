using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace naukrimvcproject.Models
{
    public class apllcls
    {
        public int jid { get; set; }
        public int userid { get; set; }
        public string cv { get; set; }
        public int cid { get; set; }
        public string app_date { get; set; }
        public string app_status { set; get; }
        public string msg { set; get; }
    }
}