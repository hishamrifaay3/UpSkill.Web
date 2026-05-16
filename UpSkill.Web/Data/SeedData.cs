using Microsoft.AspNetCore.Identity;
using UpSkill.Web.Models;

namespace UpSkill.Web.Data
{
    public static class SeedData
    {
        public static async Task Initialize(IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();

            // 1. تعريف كل الأدوار (Roles) بناءً على تقسيمتك الاحترافية
            string[] roleNames = {
                "Manager",
                "Admin",
                "AdminAssistant",
                "Instructor",
                "InstructorAssistant",
                "Student"
            };

            foreach (var roleName in roleNames)
            {
                if (!await roleManager.RoleExistsAsync(roleName))
                {
                    await roleManager.CreateAsync(new IdentityRole(roleName));
                }
            }

            // 2. إنشاء الـ Manager (المدير العام - صاحب الصلاحية المطلقة)
            if (await userManager.FindByEmailAsync("manager@upskill.com") == null)
            {
                var manager = new ApplicationUser
                {
                    UserName = "manager@upskill.com",
                    Email = "manager@upskill.com",
                    FullName = "Super Manager",
                    PhoneNumber = "01025420441",
                    EmailConfirmed = true,
                    CreatedAt = DateTime.Now
                };
                var result = await userManager.CreateAsync(manager, "ManagHisham@123//;$$$3330:");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(manager, "Manager");
                }
            }

            // 3. إنشاء الـ Admin (مدير النظام)
            if (await userManager.FindByEmailAsync("admin@upskill.com") == null)
            {
                var admin = new ApplicationUser
                {
                    UserName = "admin@upskill.com",
                    Email = "admin@upskill.com",
                    FullName = "System Admin",
                    PhoneNumber = "01001805148",
                    EmailConfirmed = true,
                    CreatedAt = DateTime.Now
                };
                var result = await userManager.CreateAsync(admin, "AdmAhmed@123;;$//$$290");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(admin, "Admin");
                }
            }
        }
    }
}

// Instructor 1
// ayman@gmail.com     // word
// Aym@132;;#

// Instructor 2
// mena@gmail.com
// Men@132;;#

// Instructor 3
// yousef@gmail.com
// You@132;;#

// Student 1
// ahmed@gmail.com
// Ahm@123;;#

// Student 2
// osama@gmail.com
// Osa@123;;#


// Student 3
// mohsen@gmail.com
// Mos@123;;#

// Student 4
// aya@gmail.com
// Aya@123;;#

// Student 5
// asmaa@gmail.com
// Asm@123;;#

// Student 6
// eslam@gmail.com
// Esl@123;;#

// User 1
// anas@gmail.com
// Anas@123;;#

// Uesr 2
// malak@gmail.com
// Mal@123;;#

// Uesr 3
// mai@gmail.com
// Mai@123;;#

// Assistant 1
// maha@gmail.com      // Aymen
// Mah@123;;#

// Assistant 2
// salem@gmail.com      // Menna
// Sal@123;;#

// Assistant 3
// manal@gmail.com      // Yousef
// Mana@123;;#