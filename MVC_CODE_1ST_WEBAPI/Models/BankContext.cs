using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;

namespace MVC_CODE_1ST_WEBAPI.Models
{
    public class BankContext:DbContext
    {
        public DbSet<Bank> banks { get; set; }
    }
}