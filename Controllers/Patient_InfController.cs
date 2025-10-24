using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace PRMS.Controllers
{
    public class Patient_InfController : Controller
    {
        [Authorize(Roles = "User")]
        // GET: Patient_Inf
        public ActionResult Index()
        {
            return View();
        }
    }
}