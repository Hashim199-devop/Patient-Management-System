using PRMS.BLL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace PRMS.Controllers
{
    public class InstructionController : Controller
    {
        [Authorize(Roles = "User")]
        // GET: Instruction
        public ActionResult Index()
        {
            var pat = new PRMS.BLL.Patient_InfDto().GetPatient();
            var vm = new ViewModels.InstructionViewModel
            {
                patient_InfDtos = pat,
            };
            return View(vm);
        }
    }
}