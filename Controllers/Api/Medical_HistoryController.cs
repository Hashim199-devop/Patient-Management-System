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
    public class Medical_HistoryController : ApiController
    {
        [HttpGet]
        [Route("Api/Medical_History")]
        public IHttpActionResult GetMedical_History()
        {
            var list = new Medical_HistoryDto().GetMedical_History();
            return Ok(list);
        }

        [HttpGet]
        [Route("Api/Medical_HistoryById/{id}")]
        public IHttpActionResult GetMedical_History(int id)
        {
            var medicalHistory = new Medical_HistoryDto().GetMedical_History(id);
            if (medicalHistory != null)
            {
                return Ok(medicalHistory);
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost]
        [Route("Api/AddMedical_History")]
        public IHttpActionResult CreateMedical_History(Medical_HistoryViewModel medicalHistoryViewModel)
        {
            if (medicalHistoryViewModel == null || medicalHistoryViewModel.Medical_History == null)
            {
                return BadRequest("Invalid Data");
            }

            var isCreated = new Medical_HistoryDto().CreateMedical_History(
                new Medical_HistoryDto
                {
                    PatientID = medicalHistoryViewModel.Medical_History.PatientID,
                    Medicine = medicalHistoryViewModel.Medical_History.Medicine,
                    Chronic_Disease = medicalHistoryViewModel.Medical_History.Chronic_Disease,
                    Allergy = medicalHistoryViewModel.Medical_History.Allergy,
                    Surgery = medicalHistoryViewModel.Medical_History.Surgery
                }
            );

            if (isCreated)
            {
                return Created(" ", medicalHistoryViewModel);
            }
            else
            {
                return BadRequest("Failed to create Medical History");
            }
        }

        [HttpPut]
        [Route("Api/EditMedical_History")]
        public IHttpActionResult UpdateMedical_History(Medical_HistoryViewModel medicalHistoryViewModel)
        {
            var updateHistory = new Medical_HistoryDto().UpdateMedical_History(
                new Medical_HistoryDto
                {
                    ID = medicalHistoryViewModel.Medical_History.ID,
                    PatientID = medicalHistoryViewModel.Medical_History.PatientID,
                    Medicine = medicalHistoryViewModel.Medical_History.Medicine,
                    Chronic_Disease = medicalHistoryViewModel.Medical_History.Chronic_Disease,
                    Allergy = medicalHistoryViewModel.Medical_History.Allergy,
                    Surgery = medicalHistoryViewModel.Medical_History.Surgery
                }
            );
            return updateHistory ? Ok() : (IHttpActionResult)NotFound();
        }

        [HttpDelete]
        [Route("Api/DeleteMedical_History/{id}")]
        public IHttpActionResult DeleteMedical_History(int id)
        {
            var deleteHistory = new Medical_HistoryDto().DeleteMedical_History(id);
            return deleteHistory ? Ok() : (IHttpActionResult)NotFound();
        }
    }
}