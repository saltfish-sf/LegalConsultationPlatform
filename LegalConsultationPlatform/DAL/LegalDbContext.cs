using System.Data.Entity;
using LegalConsultationPlatform.Models;

namespace LegalConsultationPlatform.DAL
{
    public class LegalDbContext : DbContext
    {
        public LegalDbContext() : base("name=LegalDbConnection")
        {
        }

        public DbSet<Users> Users { get; set; }
        public DbSet<Consultations> Consultations { get; set; }
        public DbSet<Messages> Messages { get; set; }
        public DbSet<Payments> Payments { get; set; }
        public DbSet<Reviews> Reviews { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            // 配置 Consultations 和 User 的关系
            modelBuilder.Entity<Consultations>()
                .HasRequired(c => c.User)
                .WithMany()
                .HasForeignKey(c => c.UserID)
                .WillCascadeOnDelete(false);

            // 配置 Consultations 和 Lawyer 的关系
            modelBuilder.Entity<Consultations>()
                .HasOptional(c => c.Lawyer)
                .WithMany()
                .HasForeignKey(c => c.LawyerID)
                .WillCascadeOnDelete(false);

            // 配置 Messages 和 Consultations 的关系
            modelBuilder.Entity<Messages>()
                .HasRequired(m => m.Consultation)
                .WithMany(c => c.Messages)
                .HasForeignKey(m => m.ConsultationID)
                .WillCascadeOnDelete(false);

            // 配置 Messages 和 Users 的关系
            modelBuilder.Entity<Messages>()
                .HasRequired(m => m.Sender)
                .WithMany()
                .HasForeignKey(m => m.SenderID)
                .WillCascadeOnDelete(false);

            base.OnModelCreating(modelBuilder);
        }
    }
}