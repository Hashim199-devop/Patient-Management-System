using PRMS.BLL;
using PRMS.ViewModels;
using Microsoft.Ajax.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using WebGrease.ImageAssemble;
using System.Data.Entity.Core.Metadata.Edm;

namespace PRMS.Controllers.Api
{
    public class Medication_ListController : ApiController
    {

        [HttpGet]
        [Route("Api/MedicationList")]
        public IHttpActionResult GetMedicine()
        {
            var list = new Medication_ListDto().GetMedicine();
            return Ok(list);
        }

        [HttpGet]
        [Route("Api/MedicationById/{id}")]
        public IHttpActionResult GetMedicine(int id)
        {
            var Medication_List = new Medication_ListDto().GetMedicine(id);
            if(Medication_List != null)
            {
                return Ok(Medication_List);
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost]
        [Route("Api/AddMedication")]
        public IHttpActionResult CreateMedicine(ViewModels.Medication_ListViewModel medication_ListViewModel)
        {
            if(medication_ListViewModel == null || medication_ListViewModel.Medication_List == null)
            {
                return BadRequest("Invalid Data");
            }
            var isCreated = new Medication_ListDto().CreateMedicine
                (
                    new Medication_ListDto
                    {
                        PatientID = medication_ListViewModel.Medication_List.PatientID,
                        Name = medication_ListViewModel.Medication_List.Name,
                        Dosage = medication_ListViewModel.Medication_List.Dosage,
                        Dc_name = medication_ListViewModel.Medication_List.Dc_name,
                    }
                );

            if (isCreated)
            {
                return Created(" ", medication_ListViewModel);
            }
            else
            {
                return BadRequest("Failed to Add Medication List");
            }
        }

        [HttpPut]
        [Route("Api/EditMedication")]
        public IHttpActionResult UpdateMedicine(ViewModels.Medication_ListViewModel medication_ListViewModel)
        {
            var updateMedicine = new Medication_ListDto().UpdateMedicine(
                    new Medication_ListDto
                    {
                        ID = medication_ListViewModel.Medication_List.ID,
                        PatientID = medication_ListViewModel.Medication_List.PatientID,
                        Name = medication_ListViewModel.Medication_List.Name,
                        Dosage = medication_ListViewModel.Medication_List.Dosage,
                        Dc_name = medication_ListViewModel.Medication_List.Dc_name,
                    }
                );
            if (updateMedicine) return Ok();
            else return NotFound();
        }

        [HttpDelete]
        [Route("Api/DeleteMedication/{id}")]
        public IHttpActionResult DeleteMedicine(int id)
        {
            var deleteMedicine = new Medication_ListDto().DeleteMedicine(id);
            if (deleteMedicine) return Ok();
            else return NotFound();
        }
    }
}
