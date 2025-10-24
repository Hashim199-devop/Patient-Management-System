using PRMS.BLL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace PRMS.Controllers
{
    public class Lab_ReportController : Controller
    {
        [Authorize(Roles = "User")]
        // GET: Lab_Report
        public ActionResult Index()
        {
            var pat = new PRMS.BLL.Patient_InfDto().GetPatient();
            var vm = new ViewModels.Lab_ReportViewModel
            {
                patient_InfDtos = pat,
            };
            return View(vm);
        }
    }
}