using PRMS.BLL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace PRMS.Controllers
{
    public class CarePlanController : Controller
    {
        [Authorize(Roles = "User")]
        // GET: CarePlan
        public ActionResult Index()
        {
            var pat = new PRMS.BLL.Patient_InfDto().GetPatient();
            var cat = new PRMS.BLL.GuidelineDto().GetGuidelines();
            var vm = new ViewModels.CarePlanViewModel
            {
                patient_InfDtos = pat,
                guidelineDtos = cat,

            };
            return View(vm);
        }
    }
}