using MVC_CODE_1ST_WEBAPI.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
//using System.Web.Mvc;

namespace MVC_CODE_1ST_WEBAPI.Controllers
{
    public class BCustomerController : ApiController
    {
        BankContext b1 = new BankContext();


        [HttpPost]
        public string add(Bank b2)  //Add Customer Data in db
        {
            b1.banks.Add(b2);
            b1.SaveChanges();
            return "Registration Successfull!!";
        }


        [HttpGet]
          public List<Bank>fetch()   //Fetch Customer Data from database
        {
            var data = b1.banks.ToList();
            return data;
        }

        [HttpGet]

        public Bank get(int id)   //Fetch record of particular ID from database
        {
            var data1 = b1.banks.Find(id);

            if(data1 == null)
            {
                return null;
            }
            return data1;
        }

        [HttpDelete]
        
        public string delete(int id)     // Delete record of particular ID from database
        {

            var del = b1.banks.Find(id);

            if(del==null)
            {
                return "Record not found";
            }

            b1.banks.Remove(del);
            b1.SaveChanges();

            return " Record Delete Successfuly!!"; 
        }

        [HttpPut]

        public string put(Bank b3)      // Update record of particular ID from database
        {

            var edit = b1.banks.Find(b3.cid);
            if(edit== null)
                {
                return "Record not found";
            }
            edit.cid = b3.cid;
            edit.cname = b3.cname;
            edit.caccno = b3.caccno;
            edit.branch = b3.branch;
            edit.cphone = b3.cphone;
            b1.SaveChanges();
            return "Record Updatted succesfully!!";
        }
    }
}
