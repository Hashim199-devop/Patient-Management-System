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
    public class Family_HistoryController : ApiController
    {
        [HttpGet]
        [Route("Api/Family_History")]
        public IHttpActionResult GetFamily_History()
        {
            var list = new Family_HistoryDto().GetFamily_History();
            return Ok(list);
        }

        [HttpGet]
        [Route("Api/Family_HistoryById/{id}")]
        public IHttpActionResult GetFamily_History(int id)
        {
            var familyHistory = new Family_HistoryDto().GetFamily_History(id);
            if (familyHistory != null)
            {
                return Ok(familyHistory);
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost]
        [Route("Api/AddFamily_History")]
        public IHttpActionResult CreateFamily_History(Family_HistoryViewModel familyHistoryViewModel)
        {
            if (familyHistoryViewModel == null || familyHistoryViewModel.Family_History == null)
            {
                return BadRequest("Invalid Data");
            }

            var isCreated = new Family_HistoryDto().CreateFamily_History(
                new Family_HistoryDto
                {
                    PatientID = familyHistoryViewModel.Family_History.PatientID,
                    Disease = familyHistoryViewModel.Family_History.Disease,
                    Relation = familyHistoryViewModel.Family_History.Relation
                }
            );

            if (isCreated)
            {
                return Created(" ", familyHistoryViewModel);
            }
            else
            {
                return BadRequest("Failed to create Family History");
            }
        }

        [HttpPut]
        [Route("Api/EditFamily_History")]
        public IHttpActionResult UpdateFamily_History(Family_HistoryViewModel familyHistoryViewModel)
        {
            var updateHistory = new Family_HistoryDto().UpdateFamily_History(
                new Family_HistoryDto
                {
                    ID = familyHistoryViewModel.Family_History.ID,
                    PatientID = familyHistoryViewModel.Family_History.PatientID,
                    Disease = familyHistoryViewModel.Family_History.Disease,
                    Relation = familyHistoryViewModel.Family_History.Relation
                }
            );
            return updateHistory ? Ok() : (IHttpActionResult)NotFound();
        }

        [HttpDelete]
        [Route("Api/DeleteFamily_History/{id}")]
        public IHttpActionResult DeleteFamily_History(int id)
        {
            var deleteHistory = new Family_HistoryDto().DeleteFamily_History(id);
            return deleteHistory ? Ok() : (IHttpActionResult)NotFound();
        }
    }
}