using PRMS.BLL;
using PRMS.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace PRMS.Controllers.Api
{
    public class NotesController : ApiController
    {
        [HttpGet]
        [Route("Api/Notes")]
        public IHttpActionResult GetNotes()
        {
            var list = new NotesDto().GetNotes();
            return Ok(list);
        }

        [HttpGet]
        [Route("Api/NotesById/{id}")]
        public IHttpActionResult GetNote(int id)
        {
            var note = new NotesDto().GetNotes(id);
            return note != null ? Ok(note) : (IHttpActionResult)NotFound();
        }

        [HttpPost]
        [Route("Api/AddNotes")]
        public IHttpActionResult CreateNote(NotesViewModel noteVM)
        {
            if (noteVM?.Notes == null)
                return BadRequest("Invalid note data");

            var isCreated = new NotesDto().CreateNotes(new NotesDto
            {
                PatientID = noteVM.Notes.PatientID,
                Type = noteVM.Notes.Type,
                Descrption = noteVM.Notes.Descrption,
                Create_Date = DateTime.Now
            });

            if (isCreated)
            {
                return Created(" ", noteVM);
            }
            else
            {
                return BadRequest("Failed to create Family History");
            }
        }

        [HttpPut]
        [Route("Api/EditNotes")]
        public IHttpActionResult UpdateNote(NotesViewModel noteVM)
        {
            if (noteVM?.Notes == null)
                return BadRequest("Invalid note data");

            var isUpdated = new NotesDto().UpdateNotes(new NotesDto
            {
                ID = noteVM.Notes.ID,
                PatientID = noteVM.Notes.PatientID,
                Type = noteVM.Notes.Type,
                Descrption = noteVM.Notes.Descrption
            });

            return isUpdated ? Ok() : (IHttpActionResult)NotFound();
        }

        [HttpDelete]
        [Route("Api/DeleteNotes/{id}")]
        public IHttpActionResult DeleteNote(int id)
        {
            var isDeleted = new NotesDto().DeleteNotes(id);
            return isDeleted ? Ok() : (IHttpActionResult)NotFound();
        }
    }
}