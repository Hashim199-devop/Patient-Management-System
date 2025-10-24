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
    
    public class Patient_InfController : ApiController
    {
        [HttpGet]
        [Route("Api/PatientList")]

        public IHttpActionResult GetPatient()
        {
            var list = new Patient_InfDto().GetPatient();
            return Ok(list);
        }

        [HttpGet]
        [Route("Api/PatientById/{id}")]
        public IHttpActionResult GetPatient(int id)
        {
            var Patient_Inf = new Patient_InfDto().GetPatient(id);
            if (Patient_Inf != null)
            {
                return Ok(Patient_Inf);
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost]
        [Route("Api/AddPatient")]
        public IHttpActionResult CreatePatient(ViewModels.Patient_InfViewModel patient_InfViewModel)
        {
            if (patient_InfViewModel == null || patient_InfViewModel.Patient_Inf == null)
            {
                return BadRequest("Invalid Data");
            }

            if (string.IsNullOrWhiteSpace(patient_InfViewModel.Patient_Inf.Name))
            {
                return BadRequest("Please Provide a Valid Name");
            }

            var isCreated = new Patient_InfDto().CreatePatient(
                new Patient_InfDto
                {
                    Name = patient_InfViewModel.Patient_Inf.Name,
                    Age = patient_InfViewModel.Patient_Inf.Age,
                    Sex = patient_InfViewModel.Patient_Inf.Sex,
                    Contact = patient_InfViewModel.Patient_Inf.Contact,
                }
            );

            if (isCreated)
            {
                return Created(" ", patient_InfViewModel);
            }
            else
            {
                return BadRequest("Failed to Create Patient");
            }
        }

        [HttpPut]
        [Route("Api/EditPatient")]
        public IHttpActionResult UpdatePatient(ViewModels.Patient_InfViewModel patient_InfViewModel)
        {
            var updatePatient = new Patient_InfDto().UpdatePatient(
                    new Patient_InfDto
                    {
                        ID = patient_InfViewModel.Patient_Inf.ID,
                        Name = patient_InfViewModel.Patient_Inf.Name,
                        Age = patient_InfViewModel.Patient_Inf.Age,
                        Sex = patient_InfViewModel.Patient_Inf.Sex,
                        Contact = patient_InfViewModel.Patient_Inf.Contact,
                    }
                );
            if (updatePatient) return Ok();
            else return NotFound();
        }

        [HttpDelete]
        [Route("Api/DeletePatient/{id}")]
        public IHttpActionResult DeletePatient(int id)
        {
            var deletePatient = new Patient_InfDto().DeletePatient(id);
            if (deletePatient) return Ok();
            else return BadRequest();
        }
    }
}
