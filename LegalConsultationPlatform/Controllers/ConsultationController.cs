using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using LegalConsultationPlatform.DAL;
using LegalConsultationPlatform.Models;
using LegalConsultationPlatform.ViewModels;

namespace LegalConsultationPlatform.Controllers
{
    public class ConsultationController : Controller
    {
        private LegalDbContext db = new LegalDbContext();

        // 用户创建咨询
        [HttpGet]
        public ActionResult Create()
        {
            if (Session["UserID"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            return View();
        }

        [HttpPost]
        public ActionResult Create(ConsultationCreateViewModel model)
        {
            if (Session["UserID"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var consultation = new Consultations
            {
                UserID = Convert.ToInt32(Session["UserID"]),
                ProblemType = model.ProblemType,
                Content = model.Content,
                Status = "待接单",
                CreateTime = DateTime.Now
            };

            db.Consultations.Add(consultation);
            db.SaveChanges();

            return RedirectToAction("MyConsultations");
        }

        // 用户查看自己的咨询
        public ActionResult MyConsultations()
        {
            if (Session["UserID"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            int userId = Convert.ToInt32(Session["UserID"]);
            var consultations = db.Consultations
                .Where(c => c.UserID == userId)
                .OrderByDescending(c => c.CreateTime)
                .ToList();

            return View(consultations);
        }

        // 律师查看可接单列表
        public ActionResult AvailableList()
        {
            if (Session["UserID"] == null || Session["Role"].ToString() != "Lawyer")
            {
                return RedirectToAction("Login", "Account");
            }

            int lawyerId = Convert.ToInt32(Session["UserID"]);

            // 检查律师是否已认证
            var lawyer = db.Users.Find(lawyerId);
            if (lawyer.AuthStatus != "Approved")
            {
                TempData["Message"] = "您的账号尚未通过认证，无法接单";
                return View(new List<Consultations>());
            }

            var consultations = db.Consultations
                .Where(c => c.Status == "待接单")
                .OrderByDescending(c => c.CreateTime)
                .ToList();

            return View(consultations);
        }

        // 律师接受咨询
        public ActionResult Accept(int id)
        {
            if (Session["UserID"] == null || Session["Role"].ToString() != "Lawyer")
            {
                return RedirectToAction("Login", "Account");
            }

            int lawyerId = Convert.ToInt32(Session["UserID"]);
            var consultation = db.Consultations.Find(id);

            if (consultation != null && consultation.Status == "待接单")
            {
                consultation.LawyerID = lawyerId;
                consultation.Status = "进行中";
                db.SaveChanges();
            }

            return RedirectToAction("MyAcceptedList");
        }

        // 律师查看已接受的咨询
        public ActionResult MyAcceptedList()
        {
            if (Session["UserID"] == null || Session["Role"].ToString() != "Lawyer")
            {
                return RedirectToAction("Login", "Account");
            }

            int lawyerId = Convert.ToInt32(Session["UserID"]);
            var consultations = db.Consultations
                .Where(c => c.LawyerID == lawyerId)
                .OrderByDescending(c => c.CreateTime)
                .ToList();

            return View(consultations);
        }

        // 聊天详情页面
        public ActionResult Detail(int? id)
        {
            if (Session["UserID"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            if (id == null)
            {
                return RedirectToAction("Index", "Home");
            }

            var consultation = db.Consultations.Find(id);
            if (consultation == null)
            {
                return HttpNotFound();
            }

            // 后面的代码保持不变...
            var messages = db.Messages
                .Where(m => m.ConsultationID == id)
                .OrderBy(m => m.SendTime)
                .ToList();

            int currentUserId = Convert.ToInt32(Session["UserID"]);
            var viewModel = new ConsultationDetailViewModel
            {
                ConsultationID = consultation.ConsultationID,
                ProblemType = consultation.ProblemType,
                Content = consultation.Content,
                Status = consultation.Status,
                CreateTime = consultation.CreateTime,
                Messages = new List<MessageItem>()
            };

            var user = db.Users.Find(consultation.UserID);
            viewModel.UserName = user?.Username ?? "未知用户";

            foreach (var msg in messages)
            {
                var sender = db.Users.Find(msg.SenderID);
                viewModel.Messages.Add(new MessageItem
                {
                    SenderName = sender?.Username ?? "未知",
                    Content = msg.Content,
                    SendTime = msg.SendTime,
                    IsCurrentUser = msg.SenderID == currentUserId
                });
            }

            ViewBag.CurrentUserId = currentUserId;
            return View(viewModel);
        }

        // 发送消息
        [HttpPost]
        public ActionResult SendMessage(MessageViewModel model)
        {
            if (Session["UserID"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var message = new Messages
            {
                ConsultationID = model.ConsultationID,
                SenderID = Convert.ToInt32(Session["UserID"]),
                Content = model.Content,
                SendTime = DateTime.Now
            };

            db.Messages.Add(message);
            db.SaveChanges();

            return RedirectToAction("Detail", new { id = model.ConsultationID });
        }

        // 结束咨询
        public ActionResult EndConsultation(int id)
        {
            if (Session["UserID"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var consultation = db.Consultations.Find(id);
            if (consultation != null && consultation.Status == "进行中")
            {
                consultation.Status = "已完成";
                consultation.EndTime = DateTime.Now;
                db.SaveChanges();
            }

            return RedirectToAction("Detail", new { id = id });
        }

        // 评价页面
        [HttpGet]
        public ActionResult Review(int id)
        {
            if (Session["UserID"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            ViewBag.ConsultationID = id;
            return View();
        }

        // 提交评价
        [HttpPost]
        public ActionResult Review(ReviewViewModel model)
        {
            if (Session["UserID"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var review = new Reviews
            {
                ConsultationID = model.ConsultationID,
                Rating = model.Rating,
                Comment = model.Comment,
                ReviewTime = DateTime.Now
            };

            db.Reviews.Add(review);
            db.SaveChanges();

            return RedirectToAction("MyConsultations");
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