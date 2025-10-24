using PRMS.BLL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PRMS.ViewModels
{
    public class CarePlanViewModel
    {
        public CarePlanDto CarePlan { get; set; }
        public List<GuidelineDto> guidelineDtos { get; set; }
        public List<Patient_InfDto> patient_InfDtos { get; set; }
    }
}