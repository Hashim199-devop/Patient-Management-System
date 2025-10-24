using PRMS.BLL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PRMS.ViewModels
{
    public class Medical_HistoryViewModel
    {
        public Medical_HistoryDto Medical_History { get; set; }
        public List<Patient_InfDto> patient_InfDtos { get; set; }
    }
}