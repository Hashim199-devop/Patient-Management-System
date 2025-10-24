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
    public class ProtocolController : ApiController
    {
        [HttpGet]
        [Route("Api/GetProtocol")]
        public IHttpActionResult GetAllProtocols()
        {
            var protocols = new ProtocolDto().GetProtocol();
            return Ok(protocols);
        }

        [HttpGet]
        [Route("Api/GetProtocolById/{id}")]
        public IHttpActionResult GetProtocol(int id)
        {
            var protocol = new ProtocolDto().GetProtocol(id);
            return protocol != null ? Ok(protocol) : (IHttpActionResult)NotFound();
        }

        [HttpPost]
        [Route("Api/AddProtocol")]
        public IHttpActionResult CreateProtocol(ProtocolViewModel protocolViewModel)
        {
            if (protocolViewModel?.Protocol == null)
                return BadRequest("Invalid protocol data");

            var newProtocol = new ProtocolDto
            {
                Name = protocolViewModel.Protocol.Name,
                Description = protocolViewModel.Protocol.Description,
                Create_Date = DateTime.Now  // Typically set server-side
            };

            var isCreated = new ProtocolDto().CreateProtocol(newProtocol);

            if (isCreated)
            {
                return Created(" ", protocolViewModel);
            }
            else
            {
                return BadRequest("Failed to create new Protocol");
            }
        }

        [HttpPut]
        [Route("Api/UpdateProtocol")]
        public IHttpActionResult UpdateProtocol(ProtocolViewModel protocolViewModel)
        {
            if (protocolViewModel?.Protocol == null)
                return BadRequest("Invalid protocol data");

            var updatedProtocol = new ProtocolDto
            {
                ID = protocolViewModel.Protocol.ID,
                Name = protocolViewModel.Protocol.Name,
                Description = protocolViewModel.Protocol.Description,
                Update_Date = DateTime.Now  // Typically set server-side on update
            };

            var isUpdated = new ProtocolDto().UpdateProtocol(updatedProtocol);

            return isUpdated
                ? Ok(updatedProtocol)
                : (IHttpActionResult)NotFound();
        }

        [HttpDelete]
        [Route("Api/DeleteProtocol/{id}")]
        public IHttpActionResult DeleteProtocol(int id)
        {
            var isDeleted = new ProtocolDto().DeleteProtocol(id);
            return isDeleted ? Ok() : (IHttpActionResult)NotFound();
        }
    }
}