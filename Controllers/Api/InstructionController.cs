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
using PRMS.DAL;

namespace PRMS.Controllers.Api
{
    public class InstructionController : ApiController
    {
        [HttpGet]
        [Route("Api/Instruction")]
        public IHttpActionResult GetAllInstructions()
        {
            var list = new InstructionDto().GetAllInstructions();
            return Ok(list);
        }

        [HttpGet]
        [Route("Api/InstructionById/{id}")]
        public IHttpActionResult GetInstruction(int id)
        {
            var instruction = new InstructionDto().GetInstruction(id);
            if (instruction != null)
            {
                return Ok(instruction);
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost]
        [Route("Api/AddInstruction")]
        public IHttpActionResult CreateInstruction(InstructionViewModel instructionVM)
        {
            if (instructionVM?.Instruction == null)
                return BadRequest("Invalid instruction data");

            var result = new InstructionDto().CreateInstruction(new InstructionDto
            {
                PatientID = instructionVM.Instruction.PatientID,
                Type = instructionVM.Instruction.Type,
                Descrption = instructionVM.Instruction.Descrption,
                Create_Date = instructionVM.Instruction.Create_Date,
                Update_Date = null,
            });

            if (result)
            {
                return Created(" ", instructionVM);
            }
            else
            {
                return BadRequest("Failed to create new record");
            }
        }

        [HttpPut]
        [Route("Api/UpdateInstruction")]
        public IHttpActionResult UpdateInstruction(InstructionViewModel instructionVM)
        {
            if (instructionVM?.Instruction == null)
                return BadRequest("Invalid instruction data");

            var result = new InstructionDto().UpdateInstruction(new InstructionDto
            {
                ID = instructionVM.Instruction.ID,
                PatientID = instructionVM.Instruction.PatientID,
                Type = instructionVM.Instruction.Type,
                Descrption = instructionVM.Instruction.Descrption,
                Update_Date = instructionVM.Instruction.Update_Date,
            });

            return result ? Ok() : (IHttpActionResult)NotFound();
        }

        [HttpDelete]
        [Route("Api/DeleteInstruction/{id}")]
        public IHttpActionResult DeleteInstruction(int id)
        {
            var result = new InstructionDto().DeleteInstruction(id);
            return result ? Ok() : (IHttpActionResult)NotFound();
        }
    }
}