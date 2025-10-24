using PRMS.BLL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace PRMS.Controllers
{
    public class ProblemListController : Controller
    {
        [Authorize(Roles = "User")]
        [Authorize]
        // GET: ProblemList
        public ActionResult Index()
        {
            var pat = new PRMS.BLL.Patient_InfDto().GetPatient();

            var vm = new ViewModels.ProblemListViewModel
            {
                patient_InfDtos = pat,
            };
            return View(vm);
        }
    }
}