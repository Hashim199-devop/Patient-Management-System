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
using MediaBrowser.Model.Dto;
using System.Web.UI.WebControls;
using Prototype.Services;

namespace PRMS.Controllers.Api
{
    public class UserController : ApiController
    {

        [HttpGet]
        [Route("Api/UserList")]

        public IHttpActionResult GetUser()
        {
            var list = new BLL.UserDto().GetUser();
            return Ok(list);
        }

        [HttpGet]
        [Route("Api/UserById/{id}")]
        public IHttpActionResult GetUser(int id)
        {
            var User = new BLL.UserDto().GetUser(id);
            if (User != null)
            {
                return Ok(User);
            }
            else
            {
                return NotFound();
            }
        }


        [HttpPost]
        [Route("Api/AddUser")]
        public IHttpActionResult CreateUser(ViewModels.UserViewModel userViewModel)
        {
            if (userViewModel == null || userViewModel.user == null)
            {
                return BadRequest("Invalid Data");
            }

            var isCreated = new BLL.UserDto().CreateUser(
                    new BLL.UserDto
                    {
                        Name = userViewModel.user.Name,
                        Password = userViewModel.user.Password,
                        Role = userViewModel.user.Role,
                    }
                );
            if (isCreated)
            {
                return Created(" ", userViewModel);
            }
            else
            {
                return BadRequest("Failed to create User");
            }
        }


        [HttpPut]
        [Route("Api/EditUser")]
        public IHttpActionResult UpdateUser(ViewModels.UserViewModel userViewModel)
        {
            var updateUser = new BLL.UserDto().UpdateUser(
                    new BLL.UserDto
                    {
                        ID = userViewModel.user.ID,
                        Name = userViewModel.user.Name,
                        Password = userViewModel.user.Password,
                        Role = userViewModel.user.Role,
                    }
                );
            if (updateUser) return Ok();
            else return NotFound();
        }


        [HttpDelete]
        [Route("Api/DeleteUser/{id}")]
        public IHttpActionResult DeleteUser(int id)
        {
            var deleteUser = new BLL.UserDto().DeleteUser(id);
            if (deleteUser) return Ok();
            else return BadRequest();
        }
    }
}
