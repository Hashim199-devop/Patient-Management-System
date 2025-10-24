using PRMS.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace PRMS.Controllers
{
    public class UserController : Controller
    {
        [Authorize(Roles = "Admin")]
        // GET: User
        public ActionResult Index()
        {
            return View();
        }
    }
}