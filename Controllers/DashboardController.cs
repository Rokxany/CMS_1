using System;
using System.Linq;
using System.Web.Mvc;
using CMS_1.Models;

namespace CMS_1.Controllers
{
    public class DashboardController : Controller
    {
        private ComplaintManagementSystemEntities db = new ComplaintManagementSystemEntities();
        private bool IsLoggedIn()
        {
            return Session["UserID"] != null;
        }

        // USER DASHBOARD
        public ActionResult UserDashboard()
        {
            if (Session["UserID"] == null) return RedirectToAction("Login", "Account");
            if (Session["Role"].ToString() != "User") return RedirectToAction("Login", "Account");

            int userId = (int)Session["UserID"];

            ViewBag.Total = db.Complaints.Count(x => x.CreatedBy == userId);
            ViewBag.Pending = db.Complaints.Count(x => x.CreatedBy == userId && x.Status == "Pending");
            ViewBag.Resolved = db.Complaints.Count(x => x.CreatedBy == userId && x.Status == "Resolved");

            return View();
        }

        // TECHNICAL DASHBOARD
        public ActionResult TechnicalDashboard()
        {
            if (Session["UserID"] == null) return RedirectToAction("Login", "Account");
            if (Session["Role"].ToString() != "Technical") return RedirectToAction("Login", "Account");

            int userId = (int)Session["UserID"];

            ViewBag.Assigned = db.Complaints.Count(x => x.AssignedTo == userId);
            ViewBag.InProgress = db.Complaints.Count(x => x.AssignedTo == userId && x.Status == "InProgress");
            ViewBag.Resolved = db.Complaints.Count(x => x.AssignedTo == userId && x.Status == "Resolved");

            return View();
        }

        // MANAGER DASHBOARD
        public ActionResult ManagerDashboard()
        {
            if (Session["UserID"] == null) return RedirectToAction("Login", "Account");
            if (Session["Role"].ToString() != "Manager") return RedirectToAction("Login", "Account");

            ViewBag.TotalComplaints = db.Complaints.Count();
            ViewBag.Pending = db.Complaints.Count(x => x.Status == "Pending");
            ViewBag.InProgress = db.Complaints.Count(x => x.Status == "InProgress");
            ViewBag.Resolved = db.Complaints.Count(x => x.Status == "Resolved");
            ViewBag.Closed = db.Complaints.Count(x => x.Status == "Closed");

            ViewBag.TotalUsers = db.Users.Count();

            return View();
        }
    }
}