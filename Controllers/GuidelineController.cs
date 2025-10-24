using PRMS.BLL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace PRMS.Controllers
{
    public class GuidelineController : Controller
    {
        [Authorize(Roles = "User")]
        // GET: Guideline
        public ActionResult Index()
        {
            var pat = new PRMS.BLL.ProtocolDto().GetProtocol();
            var vm = new ViewModels.GuidelineViewModel
            {
                protocolDtos = pat,
            };
            return View(vm);
        }
    }
}