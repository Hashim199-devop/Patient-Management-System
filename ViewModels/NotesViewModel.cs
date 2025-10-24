using PRMS.BLL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PRMS.ViewModels
{
    public class NotesViewModel
    {
        public NotesDto Notes { get; set; }
        public List<Patient_InfDto> patient_InfDtos { get; set; }
    }
}