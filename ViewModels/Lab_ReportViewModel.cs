using PRMS.BLL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PRMS.ViewModels
{
    public class Lab_ReportViewModel
    {
        public Lab_ReportDto Lab_Report { get; set; }
        public List<Patient_InfDto> patient_InfDtos { get; set; }
    }
}