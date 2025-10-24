using PRMS.BLL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PRMS.ViewModels
{
    public class GuidelineViewModel
    {
        public GuidelineDto Guideline { get; set; }
        public List<ProtocolDto> protocolDtos { get; set; }
    }
}