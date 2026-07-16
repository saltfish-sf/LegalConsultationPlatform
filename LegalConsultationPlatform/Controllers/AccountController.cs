using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using LegalConsultationPlatform.DAL;
using LegalConsultationPlatform.Models;
using LegalConsultationPlatform.ViewModels;

namespace LegalConsultationPlatform.Controllers
{
    public class AccountController : Controller
    {
        private LegalDbContext db = new LegalDbContext();

        // GET: Account/Login
        public ActionResult Login()
        {
            return View();
        }

        // POST: Account/Login
        [HttpPost]
        public ActionResult Login(LoginViewModel model)
        {
            if (Session["VerificationCode"] == null ||
                model.VerificationCode.ToLower() != Session["VerificationCode"].ToString().ToLower())
            {
                ModelState.AddModelError("", "验证码错误");
                return View(model);
            }

            var user = db.Users.FirstOrDefault(u => u.Username == model.Username && u.Password == model.Password);

            if (user == null)
            {
                ModelState.AddModelError("", "用户名或密码错误");
                return View(model);
            }

            Session["UserID"] = user.UserID;
            Session["Username"] = user.Username;
            Session["Role"] = user.Role;

            if (user.Role == "Admin")
            {
                return RedirectToAction("Index", "Admin");
            }

            return RedirectToAction("Index", "Home");
        }

        // GET: Account/Register
        public ActionResult Register()
        {
            return View();
        }

        // POST: Account/Register
        [HttpPost]
        public ActionResult Register(RegisterViewModel model)
        {
            if (Session["VerificationCode"] == null ||
                model.VerificationCode.ToLower() != Session["VerificationCode"].ToString().ToLower())
            {
                ModelState.AddModelError("", "验证码错误");
                return View(model);
            }

            if (db.Users.Any(u => u.Username == model.Username))
            {
                ModelState.AddModelError("", "用户名已存在");
                return View(model);
            }

            var user = new Users
            {
                Username = model.Username,
                Password = model.Password,
                Role = model.Role,
                Phone = model.Phone,
                Email = model.Email,
                AuthStatus = "Approved",
                CreateTime = DateTime.Now
            };

            db.Users.Add(user);
            db.SaveChanges();

            return RedirectToAction("Login");
        }

        // GET: Account/RegisterLawyer
        public ActionResult RegisterLawyer()
        {
            return View();
        }

        // POST: Account/RegisterLawyer
        [HttpPost]
        public ActionResult RegisterLawyer(LawyerRegisterViewModel model)
        {
            if (Session["VerificationCode"] == null ||
                model.VerificationCode.ToLower() != Session["VerificationCode"].ToString().ToLower())
            {
                ModelState.AddModelError("", "验证码错误");
                return View(model);
            }

            if (db.Users.Any(u => u.Username == model.Username))
            {
                ModelState.AddModelError("", "用户名已存在");
                return View(model);
            }

            var user = new Users
            {
                Username = model.Username,
                Password = model.Password,
                Role = "Lawyer",
                Phone = model.Phone,
                Email = model.Email,
                LawyerLicense = model.LawyerLicense,
                AuthStatus = "Pending", // 律师需要审核
                CreateTime = DateTime.Now
            };

            db.Users.Add(user);
            db.SaveChanges();

            TempData["Message"] = "注册成功，请等待管理员审核";
            return RedirectToAction("Login");
        }

        // 生成验证码
        public ActionResult GetVerificationCode()
        {
            string code = GenerateRandomCode(4);
            Session["VerificationCode"] = code;

            Bitmap image = new Bitmap(80, 30);
            Graphics g = Graphics.FromImage(image);
            g.Clear(Color.White);

            Random random = new Random();
            for (int i = 0; i < 50; i++)
            {
                int x = random.Next(image.Width);
                int y = random.Next(image.Height);
                image.SetPixel(x, y, Color.FromArgb(random.Next()));
            }

            Font font = new Font("Arial", 14, FontStyle.Bold);
            g.DrawString(code, font, Brushes.Red, 5, 3);

            MemoryStream ms = new MemoryStream();
            image.Save(ms, ImageFormat.Jpeg);

            return File(ms.ToArray(), "image/jpeg");
        }

        private string GenerateRandomCode(int length)
        {
            string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            Random random = new Random();
            return new string(Enumerable.Repeat(chars, length)
                .Select(s => s[random.Next(s.Length)]).ToArray());
        }

        // 退出登录
        public ActionResult Logout()
        {
            Session.Clear();
            return RedirectToAction("Login");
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