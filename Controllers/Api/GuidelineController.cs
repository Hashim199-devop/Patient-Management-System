using PRMS.BLL;
using PRMS.ViewModels;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace PRMS.Controllers.Api
{
    public class GuidelineController : ApiController
    {
        [HttpGet]
        [Route("Api/GetGuideline")]
        public IHttpActionResult GetAllGuidelines()
        {
            var guidelines = new GuidelineDto().GetGuidelines();
            return Ok(guidelines);
        }

        [HttpGet]
        [Route("Api/GetGuidelineById/{id}")]
        public IHttpActionResult GetGuideline(int id)
        {
            var guideline = new GuidelineDto().GetGuideline(id);
            return guideline != null ? Ok(guideline) : (IHttpActionResult)NotFound();
        }

        [HttpPost]
        [Route("Api/AddGuideline")]
        public IHttpActionResult CreateGuideline(GuidelineViewModel guidelineViewModel)
        {
            if (guidelineViewModel?.Guideline == null)
                return BadRequest("Invalid guideline data");

            var newGuideline = new GuidelineDto
            {
                ProtocolID = guidelineViewModel.Guideline.ProtocolID,
                Name = guidelineViewModel.Guideline.Name,
                Description = guidelineViewModel.Guideline.Description,
                Create_Date = DateTime.Now
            };

            var isCreated = new GuidelineDto().CreateGuideline(newGuideline);

            if (isCreated)
            {
                return Created(" ", guidelineViewModel);
            }
            else
            {
                return BadRequest("Failed to create new Protocol");
            }
        }

        [HttpPut]
        [Route("Api/UpdateGuideline")]
        public IHttpActionResult UpdateGuideline(GuidelineViewModel guidelineViewModel)
        {
            if (guidelineViewModel?.Guideline == null)
                return BadRequest("Invalid guideline data");

            var updatedGuideline = new GuidelineDto
            {
                ID = guidelineViewModel.Guideline.ID,
                ProtocolID = guidelineViewModel.Guideline.ProtocolID,
                Name = guidelineViewModel.Guideline.Name,
                Description = guidelineViewModel.Guideline.Description,
                Update_Date = DateTime.Now
            };

            var isUpdated = new GuidelineDto().UpdateGuideline(updatedGuideline);

            return isUpdated
                ? Ok(updatedGuideline)
                : (IHttpActionResult)NotFound();
        }

        [HttpDelete]
        [Route("Api/DeleteGuideline/{id}")]
        public IHttpActionResult DeleteGuideline(int id)
        {
            var isDeleted = new GuidelineDto().DeleteGuideline(id);
            return isDeleted ? Ok() : (IHttpActionResult)NotFound();
        }
    }
}