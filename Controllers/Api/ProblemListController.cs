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
    public class ProblemListController : ApiController
    {

        [HttpGet]
        [Route("Api/ProblemList")]
        public IHttpActionResult GetProblem()
        {
            var list = new ProblemListDto().GetProblem();
            return Ok(list);
        }

        [HttpGet]
        [Route("Api/ProblemById/{id}")]
        public IHttpActionResult GetProblem(int id)
        {
            var ProblemList = new ProblemListDto().GetProblem(id);
            if(ProblemList != null)
            {
                return Ok(ProblemList);
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost]
        [Route("Api/AddProblem")]
        public IHttpActionResult CreateProblem(ViewModels.ProblemListViewModel problemListViewModel)
        {
            if (problemListViewModel == null || problemListViewModel.ProblemList == null)
            {
                return BadRequest("Invalid Data");
            }

            var isCreated = new ProblemListDto().CreateProblem(
                new ProblemListDto
                {
                    PatientID = problemListViewModel.ProblemList.PatientID,
                    Description = problemListViewModel.ProblemList.Description,
                    Status = problemListViewModel.ProblemList.Status,
                }
                );

            if (isCreated)
            {
                return Created(" ", problemListViewModel);
            }
            else
            {
                return BadRequest("Failed to create Problem List");
            }
        }

        [HttpPut]
        [Route("Api/EditProblem")]
        public IHttpActionResult UpdateProblem(ViewModels.ProblemListViewModel problemListViewModel)
        {
            var updateProblem = new ProblemListDto().UpdateProblem(
                    new ProblemListDto
                    {
                        ID = problemListViewModel.ProblemList.ID, // Add this line
                        PatientID = problemListViewModel.ProblemList.PatientID, // Ensure this is included
                        Description = problemListViewModel.ProblemList.Description,
                        Status = problemListViewModel.ProblemList.Status,
                    }
                );
            if (updateProblem) return Ok();
            else return NotFound();
        }

        [HttpDelete]
        [Route("Api/DeleteProblem/{id}")]
        public IHttpActionResult DeleteProblem(int id)
        {
            var deleteProblem = new ProblemListDto().DeleteProblem(id);
            if (deleteProblem) return Ok();
            else return NotFound();
        }
    }
}
