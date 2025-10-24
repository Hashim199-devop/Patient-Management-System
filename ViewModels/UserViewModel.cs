using PRMS.BLL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PRMS.ViewModels
{
    public class UserViewModel
    {
        public UserDto user { get; set; }
        public string Name { get; set; }
        public string Password { get; set; }
    }
}