using System.IO;
using System.Linq;
using System.Web.Mvc;
using iTextSharp.text;
using iTextSharp.text.pdf;
using LegalConsultationPlatform.DAL;

namespace LegalConsultationPlatform.Controllers
{
    public class PDFController : Controller
    {
        private LegalDbContext db = new LegalDbContext();

        public ActionResult GenerateConsultationPDF(int id)
        {
            if (Session["UserID"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var consultation = db.Consultations.Find(id);
            if (consultation == null)
            {
                return HttpNotFound();
            }

            var user = db.Users.Find(consultation.UserID);
            var messages = db.Messages
                .Where(m => m.ConsultationID == id)
                .OrderBy(m => m.SendTime)
                .ToList();

            Document document = new Document(PageSize.A4);
            MemoryStream ms = new MemoryStream();
            PdfWriter writer = PdfWriter.GetInstance(document, ms);
            document.Open();

            // 方法1：使用系统自带的中文字体（Windows）
            string fontPath = @"C:\Windows\Fonts\msyh.ttf";  // 微软雅黑
            BaseFont baseFont;

            try
            {
                baseFont = BaseFont.CreateFont(fontPath, BaseFont.IDENTITY_H, BaseFont.NOT_EMBEDDED);
            }
            catch
            {
                // 如果找不到微软雅黑，尝试使用宋体
                try
                {
                    fontPath = @"C:\Windows\Fonts\simsun.ttc,0";  // 宋体
                    baseFont = BaseFont.CreateFont(fontPath, BaseFont.IDENTITY_H, BaseFont.NOT_EMBEDDED);
                }
                catch
                {
                    // 如果都找不到，使用默认字体（中文会显示为方块，但不会报错）
                    baseFont = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, BaseFont.NOT_EMBEDDED);
                }
            }

            Font titleFont = new Font(baseFont, 18, Font.BOLD);
            Font contentFont = new Font(baseFont, 12);

            Paragraph title = new Paragraph("法律咨询记录", titleFont);
            title.Alignment = Element.ALIGN_CENTER;
            document.Add(title);
            document.Add(new Paragraph("\n"));

            document.Add(new Paragraph($"咨询编号：{consultation.ConsultationID}", contentFont));
            document.Add(new Paragraph($"咨询用户：{user?.Username}", contentFont));
            document.Add(new Paragraph($"问题类型：{consultation.ProblemType}", contentFont));
            document.Add(new Paragraph($"创建时间：{consultation.CreateTime}", contentFont));
            document.Add(new Paragraph($"状态：{consultation.Status}", contentFont));
            document.Add(new Paragraph("\n"));

            document.Add(new Paragraph("咨询内容：", contentFont));
            document.Add(new Paragraph(consultation.Content, contentFont));
            document.Add(new Paragraph("\n"));

            document.Add(new Paragraph("聊天记录：", contentFont));
            document.Add(new Paragraph("----------------------------------------", contentFont));

            foreach (var msg in messages)
            {
                var sender = db.Users.Find(msg.SenderID);
                string senderName = sender?.Username ?? "未知";
                document.Add(new Paragraph($"{senderName} ({msg.SendTime})：", contentFont));
                document.Add(new Paragraph(msg.Content, contentFont));
                document.Add(new Paragraph("", contentFont));
            }

            document.Close();

            return File(ms.ToArray(), "application/pdf", $"咨询记录_{id}.pdf");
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