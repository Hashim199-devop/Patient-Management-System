using PRMS.BLL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace PRMS.Controllers
{
    public class Medication_ListController : Controller
    {
        [Authorize(Roles = "User")]
        // GET: Medication_List
        public ActionResult Index()
        {
            var pat = new PRMS.BLL.Patient_InfDto().GetPatient();

            var vm = new ViewModels.Medication_ListViewModel
            {
                patient_InfDtos = pat,
            };
            return View(vm);
        }
    }
}