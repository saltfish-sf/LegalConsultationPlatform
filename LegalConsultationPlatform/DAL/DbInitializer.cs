using System;
using System.Data.Entity;
using LegalConsultationPlatform.Models;

namespace LegalConsultationPlatform.DAL
{
    public class DbInitializer : DropCreateDatabaseIfModelChanges<LegalDbContext>
    {
        protected override void Seed(LegalDbContext context)
        {
            var admin = new Users
            {
                Username = "admin",
                Password = "admin123",
                Role = "Admin",
                Phone = "13800000000",
                Email = "admin@legal.com",
                AuthStatus = "Approved",
                CreateTime = DateTime.Now
            };
            context.Users.Add(admin);

            var lawyer = new Users
            {
                Username = "lawyer1",
                Password = "123456",
                Role = "Lawyer",
                Phone = "13800000001",
                Email = "lawyer@legal.com",
                LawyerLicense = "LAW2024001",
                AuthStatus = "Approved",
                CreateTime = DateTime.Now
            };
            context.Users.Add(lawyer);

            var user = new Users
            {
                Username = "user1",
                Password = "123456",
                Role = "User",
                Phone = "13900000000",
                Email = "user@test.com",
                AuthStatus = "Approved",
                CreateTime = DateTime.Now
            };
            context.Users.Add(user);

            context.SaveChanges();
            base.Seed(context);
        }
    }
}