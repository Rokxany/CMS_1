using CMS_1.Models;
using System;
using System.Linq;
using System.Web.Mvc;
using System.Web.Security;

namespace CMS_1.Controllers
{
    public class AccountController : Controller
    {
        private ComplaintManagementSystemEntities db = new ComplaintManagementSystemEntities();

        // =========================
        // SIGNUP - GET
        // =========================
        public ActionResult Signup()
        {
            return View();
        }

        // =========================
        // SIGNUP - POST
        // =========================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Signup(User user)
        {
            if (ModelState.IsValid)
            {
                var existingUser = db.Users.FirstOrDefault(x => x.Email == user.Email);
                if (existingUser != null)
                {
                    ViewBag.Error = "Email already exists!";
                    return View(user);
                }

                user.CreatedDate = DateTime.Now;
                user.IsActive = true;

                db.Users.Add(user);
                db.SaveChanges();

                return RedirectToAction("Login");
            }

            return View(user);
        }

        // =========================
        // LOGIN - GET
        // =========================
        public ActionResult Login()
        {
            return View();
        }

        // =========================
        // LOGIN - POST
        // =========================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(string email, string password)
        {
            var user = db.Users.FirstOrDefault(u =>
                u.Email == email &&
                u.Password == password &&
                u.IsActive == true);

            if (user != null)
            {
                // SESSION MANAGEMENT
                Session["UserID"] = user.UserID;
                Session["Name"] = user.FullName;
                Session["Role"] = user.Role;

                // ROLE BASED REDIRECT
                switch (user.Role)
                {
                    case "User":
                        return RedirectToAction("UserDashboard", "Dashboard");

                    case "Technical":
                        return RedirectToAction("TechnicalDashboard", "Dashboard");

                    case "Manager":
                        return RedirectToAction("ManagerDashboard", "Dashboard");

                    default:
                        Session.Clear();
                        ViewBag.Error = "Invalid role assigned!";
                        return View();
                }
            }

            ViewBag.Error = "Invalid email or password!";
            return View();
        }

        // =========================
        // LOGOUT
        // =========================
        public ActionResult Logout()
        {
            Session.Clear();
            Session.Abandon();
            FormsAuthentication.SignOut();

            return RedirectToAction("Login");
        }

        // =========================
        // OPTIONAL: ACCESS DENIED
        // =========================
        public ActionResult AccessDenied()
        {
            return View();
        }
    }
}