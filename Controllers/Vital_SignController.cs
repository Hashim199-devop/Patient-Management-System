using PRMS.BLL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace PRMS.Controllers
{
    public class Vital_SignController : Controller
    {
        [Authorize(Roles = "User")]
        // GET: Vital_Sign
        public ActionResult Index()
        {
            var pat = new PRMS.BLL.Patient_InfDto().GetPatient();
            var vm = new ViewModels.Vital_SignViewModel
            {
                patient_InfDtos = pat,
            };
            return View(vm);
        }
    }
}