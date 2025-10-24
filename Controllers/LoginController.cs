using PRMS.Services;
using PRMS.ViewModels;
using PRMS.DAL;
using Prototype.Services;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Helpers;
using System.Web.Mvc;

namespace PRMS.Controllers
{
    public class LoginController : Controller
    {
        private PRMSEntities1 db = new PRMSEntities1();

        [AllowAnonymous]
        // GET: Login
        public ActionResult Login()
        {
            // Remove existing JWT cookie when accessing the login page
            if (Request.Cookies["jwt"] != null)
            {
                var removeCookie = new HttpCookie("jwt")
                {
                    Expires = DateTime.Now.AddYears(-1),
                    Path = "/"
                };
                Response.Cookies.Add(removeCookie);
            }

            return View();
        }

        [AllowAnonymous]
        [HttpPost]
        public ActionResult Login(UserViewModel user)
        {
            if (!ModelState.IsValid)
            {
                ModelState.AddModelError("", "Please enter valid username and password.");
                return View(user);
            }

            var name = user.Name;
            var password = user.Password;

            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(password))
            {
                ModelState.AddModelError("", "Please enter valid username and password");
                return View(user);
            }

            var usr = db.User.FirstOrDefault(u => u.Name == name && u.Password == password);

            if (usr != null)
            {
                // Store user details in session
                Session["CurrentUser"] = new UserViewModel
                {
                    Name = usr.Name,
                };

                // JWT token generation
                var jwtToken = Authentication.GenerateJWTAuthetication(name, usr.Role);
                var cookie = new HttpCookie("jwt", jwtToken)
                {
                    HttpOnly = true,
                    Secure = false, // Disable for testing (enable in production)
                    Expires = DateTime.Now.AddDays(
                        Convert.ToDouble(ConfigurationManager.AppSettings["config:JwtExpireDays"])
                    ),
                    Path = "/"
                };
                Response.Cookies.Add(cookie);

                if (usr.Role == "Admin")
                {
                    return RedirectToAction("Index", "User");
                }
                else
                {
                    return RedirectToAction("Index", "Patient_Inf");
                }
            }

            ModelState.AddModelError("", "Incorrect Username or Password");
            return View();
        }

        public ActionResult Logout()
        {
            // Clear session
            Session.Clear();

            // Remove JWT cookie
            if (Request.Cookies["jwt"] != null)
            {
                var removeCookie = new HttpCookie("jwt")
                {
                    Expires = DateTime.Now.AddYears(-1),
                    Path = "/"
                };
                Response.Cookies.Add(removeCookie);
            }

            return RedirectToAction("Login", "Login");
        }

    }
}