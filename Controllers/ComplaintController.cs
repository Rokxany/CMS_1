using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using CMS_1.Models;

namespace CMS_1.Controllers
{
    public class ComplaintController : Controller
    {
        private ComplaintManagementSystemEntities db = new ComplaintManagementSystemEntities();

        // GET: /Complaint/
        public ActionResult Index()
        {
            var complaints = db.Complaints.Include(c => c.User).Include(c => c.User1);
            return View(complaints.ToList());
        }

        // GET: /Complaint/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Complaint complaint = db.Complaints.Find(id);
            if (complaint == null)
            {
                return HttpNotFound();
            }
            return View(complaint);
        }

        // GET: /Complaint/Create
        public ActionResult Create()
        {
            if (Session["UserID"] == null) return RedirectToAction("Login", "Account");
            ViewBag.AssignedTo = new SelectList(db.Users, "UserID", "FullName");
            ViewBag.CreatedBy = new SelectList(db.Users, "UserID", "FullName");
            return View();
        }

        // POST: /Complaint/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        public ActionResult Create(Complaint complaint)
        {
            if (Session["UserID"] == null) return RedirectToAction("Login", "Account");

            complaint.CreatedBy = (int)Session["UserID"];
            complaint.Status = "Pending";
            complaint.CreatedDate = DateTime.Now;

            db.Complaints.Add(complaint);
            db.SaveChanges();

            return RedirectToAction("MyComplaints");
        }
        public ActionResult MyComplaints()
        {
            if (Session["UserID"] == null) return RedirectToAction("Login", "Account");

            int userId = (int)Session["UserID"];

            var data = db.Complaints
                        .Where(x => x.CreatedBy == userId)
                        .OrderByDescending(x => x.CreatedDate)
                        .ToList();

            return View(data);
        }
        public ActionResult All()
        {
            if (Session["UserID"] == null) return RedirectToAction("Login", "Account");
            if (Session["Role"].ToString() != "Manager") return RedirectToAction("Login", "Account");

            var data = db.Complaints
                          .OrderByDescending(x => x.CreatedDate)
                          .ToList();

            return View(data);
        }
        public ActionResult Assign(int id)
        {
            if (Session["UserID"] == null) return RedirectToAction("Login", "Account");
            if (Session["Role"].ToString() != "Manager") return RedirectToAction("Login", "Account");

            var complaint = db.Complaints.FirstOrDefault(x => x.ComplaintID == id);

            var techUsers = db.Users
                              .Where(u => u.Role == "Technical" && u.IsActive)
                              .ToList();

            ViewBag.TechList = new SelectList(techUsers, "UserID", "FullName");

            return View(complaint);
        }
        [HttpPost]
        public ActionResult Assign(int ComplaintID, int AssignedTo)
        {
            if (Session["UserID"] == null) return RedirectToAction("Login", "Account");
            if (Session["Role"].ToString() != "Manager") return RedirectToAction("Login", "Account");

            var complaint = db.Complaints.FirstOrDefault(x => x.ComplaintID == ComplaintID);

            if (complaint != null)
            {
                complaint.AssignedTo = AssignedTo;
                complaint.Status = "Assigned";
                complaint.UpdatedDate = System.DateTime.Now;

                db.SaveChanges();
            }

            return RedirectToAction("All");
        }
        public ActionResult Assigned()
        {
            if (Session["UserID"] == null) return RedirectToAction("Login", "Account");
            if (Session["Role"].ToString() != "Technical") return RedirectToAction("Login", "Account");

            int techId = (int)Session["UserID"];

            var data = db.Complaints
                          .Where(x => x.AssignedTo == techId)
                          .OrderByDescending(x => x.CreatedDate)
                          .ToList();

            return View(data);
        }
        public ActionResult UpdateStatus(int id, string status)
        {
            if (Session["UserID"] == null) return RedirectToAction("Login", "Account");
            if (Session["Role"].ToString() != "Technical") return RedirectToAction("Login", "Account");

            var complaint = db.Complaints.FirstOrDefault(x => x.ComplaintID == id);

            if (complaint != null)
            {
                complaint.Status = status;
                complaint.UpdatedDate = System.DateTime.Now;

                db.SaveChanges();
            }

            return RedirectToAction("Assigned");
        }
        // GET: /Complaint/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Complaint complaint = db.Complaints.Find(id);
            if (complaint == null)
            {
                return HttpNotFound();
            }
            ViewBag.AssignedTo = new SelectList(db.Users, "UserID", "FullName", complaint.AssignedTo);
            ViewBag.CreatedBy = new SelectList(db.Users, "UserID", "FullName", complaint.CreatedBy);
            return View(complaint);
        }

        // POST: /Complaint/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include="ComplaintID,Title,Description,CreatedBy,AssignedTo,Status,CreatedDate,UpdatedDate")] Complaint complaint)
        {
            if (ModelState.IsValid)
            {
                db.Entry(complaint).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.AssignedTo = new SelectList(db.Users, "UserID", "FullName", complaint.AssignedTo);
            ViewBag.CreatedBy = new SelectList(db.Users, "UserID", "FullName", complaint.CreatedBy);
            return View(complaint);
        }

        // GET: /Complaint/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Complaint complaint = db.Complaints.Find(id);
            if (complaint == null)
            {
                return HttpNotFound();
            }
            return View(complaint);
        }

        // POST: /Complaint/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Complaint complaint = db.Complaints.Find(id);
            db.Complaints.Remove(complaint);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
