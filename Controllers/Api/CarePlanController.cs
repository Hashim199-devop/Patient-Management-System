using PRMS.BLL;
using PRMS.ViewModels;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace PRMS.Controllers.Api
{
    public class CarePlanController : ApiController
    {
        [HttpGet]
        [Route("Api/GetCarePlan")]
        public IHttpActionResult GetAllCarePlans()
        {
            var carePlans = new CarePlanDto().GetCarePlans();
            return Ok(carePlans);
        }

        [HttpGet]
        [Route("Api/GetCarePlanById/{id}")]
        public IHttpActionResult GetCarePlan(int id)
        {
            var carePlan = new CarePlanDto().GetCarePlan(id);
            return carePlan != null ? Ok(carePlan) : (IHttpActionResult)NotFound();
        }

        [HttpPost]
        [Route("Api/AddCarePlan")]
        public IHttpActionResult CreateCarePlan(CarePlanViewModel carePlanViewModel)
        {
            if (carePlanViewModel?.CarePlan == null)
                return BadRequest("Invalid care plan data");

            var newCarePlan = new CarePlanDto
            {
                PatientID = carePlanViewModel.CarePlan.PatientID,
                GuidelineID = carePlanViewModel.CarePlan.GuidelineID,
                Name = carePlanViewModel.CarePlan.Name,
                Description = carePlanViewModel.CarePlan.Description,
                Create_Date = DateTime.Now
            };

            var isCreated = new CarePlanDto().CreateCarePlan(newCarePlan);

            if (isCreated)
            {
                return Created(" ", carePlanViewModel);
            }
            else
            {
                return BadRequest("Failed to create new Care Plan");
            }
        }

        [HttpPut]
        [Route("Api/UpdateCarePlan")]
        public IHttpActionResult UpdateCarePlan(CarePlanViewModel carePlanViewModel)
        {
            if (carePlanViewModel?.CarePlan == null)
                return BadRequest("Invalid care plan data");

            var updatedCarePlan = new CarePlanDto
            {
                ID = carePlanViewModel.CarePlan.ID,
                PatientID = carePlanViewModel.CarePlan.PatientID,
                GuidelineID = carePlanViewModel.CarePlan.GuidelineID,
                Name = carePlanViewModel.CarePlan.Name,
                Description = carePlanViewModel.CarePlan.Description,
                Update_Date = DateTime.Now
            };

            var isUpdated = new CarePlanDto().UpdateCarePlan(updatedCarePlan);

            return isUpdated
                ? Ok(updatedCarePlan)
                : (IHttpActionResult)NotFound();
        }

        [HttpDelete]
        [Route("Api/DeleteCarePlan/{id}")]
        public IHttpActionResult DeleteCarePlan(int id)
        {
            var isDeleted = new CarePlanDto().DeleteCarePlan(id);
            return isDeleted ? Ok() : (IHttpActionResult)NotFound();
        }
    }
}