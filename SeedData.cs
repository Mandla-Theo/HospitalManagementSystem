// SeedData.cs
using HospitalManagementSystem.Areas.Identity.Data;
using HospitalManagementSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagementSystem
{
    public static class SeedData
    {
        public static async Task InitializeAsync(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            await context.Database.MigrateAsync();

            if (!await context.Departments.AnyAsync())
            {
                var departments = new List<Department>
                {
                    new Department { Name = "Cardiology",               HOD = "Dr. Sipho Dlamini",       ICUBedsTotal = 10, ICUBedsAvailable = 5  },
                    new Department { Name = "Neurology",                HOD = "Dr. Naledi Motsepe",      ICUBedsTotal = 8,  ICUBedsAvailable = 3  },
                    new Department { Name = "Orthopedics",              HOD = "Dr. Thabo Nkosi",         ICUBedsTotal = 6,  ICUBedsAvailable = 4  },
                    new Department { Name = "Pediatrics",               HOD = "Dr. Zanele Khumalo",      ICUBedsTotal = 12, ICUBedsAvailable = 7  },
                    new Department { Name = "Dermatology",              HOD = "Dr. Ayanda Mthembu",      ICUBedsTotal = 4,  ICUBedsAvailable = 4  },
                    new Department { Name = "Radiology",                HOD = "Dr. Lungelo Zulu",        ICUBedsTotal = 3,  ICUBedsAvailable = 2  },
                    new Department { Name = "General Surgery",          HOD = "Dr. Pieter van der Berg", ICUBedsTotal = 15, ICUBedsAvailable = 6  },
                    new Department { Name = "Psychiatry",               HOD = "Dr. Fatima Essop",        ICUBedsTotal = 10, ICUBedsAvailable = 8  },
                    new Department { Name = "Gynecology",               HOD = "Dr. Nomvula Shabalala",   ICUBedsTotal = 8,  ICUBedsAvailable = 5  },
                    new Department { Name = "Obstetrics",               HOD = "Dr. Priya Naidoo",        ICUBedsTotal = 10, ICUBedsAvailable = 4  },
                    new Department { Name = "Oncology",                 HOD = "Dr. Johan Pretorius",     ICUBedsTotal = 12, ICUBedsAvailable = 3  },
                    new Department { Name = "Urology",                  HOD = "Dr. Mandla Cele",         ICUBedsTotal = 6,  ICUBedsAvailable = 5  },
                    new Department { Name = "Endocrinology",            HOD = "Dr. Sunita Pillay",       ICUBedsTotal = 5,  ICUBedsAvailable = 3  },
                    new Department { Name = "Gastroenterology",         HOD = "Dr. Bongani Majola",      ICUBedsTotal = 7,  ICUBedsAvailable = 4  },
                    new Department { Name = "Pulmonology",              HOD = "Dr. Liezel du Plessis",   ICUBedsTotal = 9,  ICUBedsAvailable = 5  },
                    new Department { Name = "Nephrology",               HOD = "Dr. Thandeka Mabaso",     ICUBedsTotal = 8,  ICUBedsAvailable = 3  },
                    new Department { Name = "Ophthalmology",            HOD = "Dr. Ashwin Govender",     ICUBedsTotal = 4,  ICUBedsAvailable = 4  },
                    new Department { Name = "ENT (Ear, Nose & Throat)", HOD = "Dr. Relebogile Sithole",  ICUBedsTotal = 5,  ICUBedsAvailable = 3  },
                    new Department { Name = "Hematology",               HOD = "Dr. Yusuf Abrahams",      ICUBedsTotal = 7,  ICUBedsAvailable = 2  },
                    new Department { Name = "Emergency Medicine",       HOD = "Dr. Khosi Ndlovu",        ICUBedsTotal = 20, ICUBedsAvailable = 8  },
                };

                await context.Departments.AddRangeAsync(departments);
                await context.SaveChangesAsync();
            }
        }
    }
}