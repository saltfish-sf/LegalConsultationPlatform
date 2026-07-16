using System;
using System.Collections.Generic;

namespace LegalConsultationPlatform.ViewModels
{
    public class ConsultationCreateViewModel
    {
        public string ProblemType { get; set; }
        public string Content { get; set; }
    }

    public class MessageViewModel
    {
        public int ConsultationID { get; set; }
        public string Content { get; set; }
    }

    public class ReviewViewModel
    {
        public int ConsultationID { get; set; }
        public int Rating { get; set; }
        public string Comment { get; set; }
    }

    public class ConsultationDetailViewModel
    {
        public int ConsultationID { get; set; }
        public string UserName { get; set; }
        public string ProblemType { get; set; }
        public string Content { get; set; }
        public string Status { get; set; }
        public DateTime CreateTime { get; set; }
        public List<MessageItem> Messages { get; set; }
    }

    public class MessageItem
    {
        public string SenderName { get; set; }
        public string Content { get; set; }
        public DateTime SendTime { get; set; }
        public bool IsCurrentUser { get; set; }
    }
}