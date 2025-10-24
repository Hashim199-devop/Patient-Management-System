using PRMS.BLL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace PRMS.Controllers
{
    public class Medical_HistoryController : Controller
    {
        [Authorize(Roles = "User")]
        // GET: Medical_History
        public ActionResult Index()
        {
            var pat = new PRMS.BLL.Patient_InfDto().GetPatient();
            var vm = new ViewModels.Medical_HistoryViewModel
            {
                patient_InfDtos = pat,
            };
            return View(vm);
        }
    }
}