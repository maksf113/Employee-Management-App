using EmployeeManager.src.Data;
using EmployeeManager.src.Models;

namespace EmployeeManager.src.Data
{
    public static class DataSeeder
    {
        public static void Seed(AppDbContext context)
        {
            // Check if data already exists to avoid duplication
            if (!context.Employees.Any())
            {
                var employees = new List<Employee>()
                {
                    new Employee
                    {
                        FirstName = "Jan",
                        LastName = "Kowalski",
                        Email = "jan.kowalski@firma.pl",
                        Phone = "+48 600 123 456",
                        Position = "Backend Developer"
                    },
                    new Employee
                    {
                        FirstName = "Anna",
                        LastName = "Nowak",
                        Email = "anna.nowak@firma.pl",
                        Phone = "+48 700 987 654",
                        Position = "HR Manager"
                    },
                    new Employee
                    {
                        FirstName = "Piotr",
                        LastName = "Wiśniewski",
                        Email = "piotr.wisniewski@firma.pl",
                        Phone = "+48 500 321 789",
                        Position = "Frontend Developer"
                    },
                    new Employee
                    {
                        FirstName = "Katarzyna",
                        LastName = "Wójcik",
                        Email = "katarzyna.wojcik@firma.pl",
                        Phone = "+48 660 555 444",
                        Position = "Project Manager"
                    }
                };

                context.Employees.AddRange(employees);
                context.SaveChanges();
            }
        }
    }
}