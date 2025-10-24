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
    public class Vital_SignController : ApiController
    {
        [HttpGet]
        [Route("Api/Vital_Sign")]
        public IHttpActionResult GetVital_Sign()
        {
            var list = new Vital_SignDto().GetVital_Sign();
            return Ok(list);
        }

        [HttpGet]
        [Route("Api/Vital_SignById/{id}")]
        public IHttpActionResult GetVital_Sign(int id)
        {
            var vitalSign = new Vital_SignDto().GetVital_Sign(id);
            if (vitalSign != null)
            {
                return Ok(vitalSign);
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost]
        [Route("Api/AddVital_Sign")]
        public IHttpActionResult CreateVital_Sign(Vital_SignViewModel vitalSignViewModel)
        {
            if (vitalSignViewModel == null || vitalSignViewModel.Vital_Sign == null)
            {
                return BadRequest("Invalid Data");
            }

            var isCreated = new Vital_SignDto().CreateVital_Sign(
                new Vital_SignDto
                {
                    PatientID = vitalSignViewModel.Vital_Sign.PatientID,
                    BP = vitalSignViewModel.Vital_Sign.BP,
                    Heart_Rate = vitalSignViewModel.Vital_Sign.Heart_Rate,
                    Temp = vitalSignViewModel.Vital_Sign.Temp
                }
            );

            if (isCreated)
            {
                return Created(" ", vitalSignViewModel);
            }
            else
            {
                return BadRequest("Failed to create Vital Sign");
            }
        }

        [HttpPut]
        [Route("Api/EditVital_Sign")]
        public IHttpActionResult UpdateVital_Sign(Vital_SignViewModel vitalSignViewModel)
        {
            var updateVital = new Vital_SignDto().UpdateVital_Sign(
                new Vital_SignDto
                {
                    ID = vitalSignViewModel.Vital_Sign.ID,
                    PatientID = vitalSignViewModel.Vital_Sign.PatientID,
                    BP = vitalSignViewModel.Vital_Sign.BP,
                    Heart_Rate = vitalSignViewModel.Vital_Sign.Heart_Rate,
                    Temp = vitalSignViewModel.Vital_Sign.Temp
                }
            );
            return updateVital ? Ok() : (IHttpActionResult)NotFound();
        }

        [HttpDelete]
        [Route("Api/DeleteVital_Sign/{id}")]
        public IHttpActionResult DeleteVital_Sign(int id)
        {
            var deleteVital = new Vital_SignDto().DeleteVital_Sign(id);
            return deleteVital ? Ok() : (IHttpActionResult)NotFound();
        }
    }
}