using PRMS.BLL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace PRMS.Controllers
{
    public class ProtocolController : Controller
    {
        [Authorize(Roles = "User")]
        // GET: Protocol
        public ActionResult Index()
        {
            return View();
        }
    }
}