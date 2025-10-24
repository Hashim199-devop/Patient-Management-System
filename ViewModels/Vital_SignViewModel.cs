using PRMS.BLL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PRMS.ViewModels
{
    public class Vital_SignViewModel
    {
        public Vital_SignDto Vital_Sign { get; set; }
        public List<Patient_InfDto> patient_InfDtos { get; set; }
    }
}