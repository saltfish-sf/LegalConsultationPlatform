using System.Linq;
using System.Web.Mvc;
using LegalConsultationPlatform.DAL;
using LegalConsultationPlatform.Models;
using System.Collections.Generic;

namespace LegalConsultationPlatform.Controllers
{
    public class AdminController : Controller
    {
        private LegalDbContext db = new LegalDbContext();

        public ActionResult Index()
        {
            if (Session["UserID"] == null || Session["Role"].ToString() != "Admin")
            {
                return RedirectToAction("Login", "Account");
            }

            ViewBag.UserCount = db.Users.Count();
            ViewBag.ConsultationCount = db.Consultations.Count();
            ViewBag.LawyerCount = db.Users.ToList().Count(u => u.Role == "Lawyer");

            return View();
        }

        public ActionResult LawyerApproval()
        {
            if (Session["UserID"] == null || Session["Role"].ToString() != "Admin")
            {
                return RedirectToAction("Login", "Account");
            }

            var pendingLawyers = db.Users.ToList()
                .Where(u => u.Role == "Lawyer" && u.AuthStatus == "Pending")
                .ToList();

            return View(pendingLawyers);
        }

        public ActionResult ApproveLawyer(int id)
        {
            if (Session["UserID"] == null || Session["Role"].ToString() != "Admin")
            {
                return RedirectToAction("Login", "Account");
            }

            var lawyer = db.Users.Find(id);
            if (lawyer != null)
            {
                lawyer.AuthStatus = "Approved";
                db.SaveChanges();
            }

            return RedirectToAction("LawyerApproval");
        }

        public ActionResult RejectLawyer(int id)
        {
            if (Session["UserID"] == null || Session["Role"].ToString() != "Admin")
            {
                return RedirectToAction("Login", "Account");
            }

            var lawyer = db.Users.Find(id);
            if (lawyer != null)
            {
                lawyer.AuthStatus = "Rejected";
                db.SaveChanges();
            }

            return RedirectToAction("LawyerApproval");
        }

        public ActionResult AllConsultations()
        {
            if (Session["UserID"] == null || Session["Role"].ToString() != "Admin")
            {
                return RedirectToAction("Login", "Account");
            }

            var consultations = db.Consultations.ToList();

            return View(consultations);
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