using PRMS.BLL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace PRMS.Controllers
{
    public class NotesController : Controller
    {
        [Authorize(Roles = "User")]
        // GET: Notes
        public ActionResult Index()
        {
            var pat = new PRMS.BLL.Patient_InfDto().GetPatient();
            var vm = new ViewModels.NotesViewModel
            {
                patient_InfDtos = pat,
            };
            return View(vm);
        }
    }
}