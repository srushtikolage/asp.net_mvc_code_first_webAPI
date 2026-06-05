using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace MVC_CODE_1ST_WEBAPI.Models
{
    public class Bank
    {
        [Key]
        public int cid { get; set; }

        public string cname { get; set; }

        public string caccno { get; set; }

        public string branch { get; set; }

        public string cphone { get; set; }


    }
}