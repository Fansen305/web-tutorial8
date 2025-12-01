using System.Data.Entity.Migrations;
using System.Linq;
using WebApplication1.Models;

namespace WebApplication1.Migrations
{
    internal sealed class Configuration
        : DbMigrationsConfiguration<WebApplication1.Models.UniversityContext>
    {
        public Configuration()
        {
            // Turn off automatic migrations; use Add-Migration explicitly
            AutomaticMigrationsEnabled = false;
        }

        protected override void Seed(WebApplication1.Models.UniversityContext context)
        {
            // -------------------------
            // 1. Seed campuses (5 rows)
            // -------------------------
            context.UniversityCampuses.AddOrUpdate(
                c => c.Name,   // Use Name as a natural key to avoid duplicates
                new UniversityCampus { Name = "North Campus" },
                new UniversityCampus { Name = "South Campus" },
                new UniversityCampus { Name = "East Campus" },
                new UniversityCampus { Name = "West Campus" },
                new UniversityCampus { Name = "Central Campus" }
            );

            // Save changes so campuses get their generated IDs
            context.SaveChanges();

            // Build a lookup from campus name to campus ID
            var campusIds = context.UniversityCampuses
                .ToDictionary(c => c.Name, c => c.ID);

            // -------------------------
            // 2. Seed students (20 rows)
            // -------------------------
            context.Students.AddOrUpdate(
                s => s.Name,   // Use Name as a natural key to avoid duplicate students

                // North Campus students
                new Student { Name = "Alice Johnson", Address = "101 Maple Street", CampusId = campusIds["North Campus"] },
                new Student { Name = "Bob Smith", Address = "102 Maple Street", CampusId = campusIds["North Campus"] },
                new Student { Name = "Charlie Brown", Address = "103 Maple Street", CampusId = campusIds["North Campus"] },
                new Student { Name = "Diana Miller", Address = "104 Maple Street", CampusId = campusIds["North Campus"] },

                // South Campus students
                new Student { Name = "Ethan Davis", Address = "201 Oak Avenue", CampusId = campusIds["South Campus"] },
                new Student { Name = "Fiona Wilson", Address = "202 Oak Avenue", CampusId = campusIds["South Campus"] },
                new Student { Name = "George Clark", Address = "203 Oak Avenue", CampusId = campusIds["South Campus"] },
                new Student { Name = "Hannah Lewis", Address = "204 Oak Avenue", CampusId = campusIds["South Campus"] },

                // East Campus students
                new Student { Name = "Ian Walker", Address = "301 Pine Road", CampusId = campusIds["East Campus"] },
                new Student { Name = "Julia Young", Address = "302 Pine Road", CampusId = campusIds["East Campus"] },
                new Student { Name = "Kevin Hall", Address = "303 Pine Road", CampusId = campusIds["East Campus"] },
                new Student { Name = "Laura Allen", Address = "304 Pine Road", CampusId = campusIds["East Campus"] },

                // West Campus students
                new Student { Name = "Michael King", Address = "401 Cedar Lane", CampusId = campusIds["West Campus"] },
                new Student { Name = "Nina Scott", Address = "402 Cedar Lane", CampusId = campusIds["West Campus"] },
                new Student { Name = "Oliver Baker", Address = "403 Cedar Lane", CampusId = campusIds["West Campus"] },
                new Student { Name = "Paula Adams", Address = "404 Cedar Lane", CampusId = campusIds["West Campus"] },

                // Central Campus students
                new Student { Name = "Quentin Price", Address = "501 Birch Boulevard", CampusId = campusIds["Central Campus"] },
                new Student { Name = "Rachel Turner", Address = "502 Birch Boulevard", CampusId = campusIds["Central Campus"] },
                new Student { Name = "Samuel Cooper", Address = "503 Birch Boulevard", CampusId = campusIds["Central Campus"] },
                new Student { Name = "Tina Ramirez", Address = "504 Birch Boulevard", CampusId = campusIds["Central Campus"] }
            );

            // No explicit SaveChanges() is required here;
            // EF will save changes after Seed() finishes when running migrations.
        }
    }
}
