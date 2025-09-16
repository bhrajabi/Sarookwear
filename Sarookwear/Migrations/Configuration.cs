namespace Sarookwear.Migrations
{
    using Microsoft.AspNet.Identity;
    using Microsoft.AspNet.Identity.EntityFramework;
    using Models.DBModels;
    using System;
    using System.Data.Entity;
    using System.Data.Entity.Migrations;
    using System.IO;
    using System.Linq;
    using System.Security.Claims;

    internal sealed class Configuration : DbMigrationsConfiguration<Sarookwear.Models.DBModels.ApplicationDbContext>
    {
        public Configuration()
        {
            AutomaticMigrationsEnabled = true;
            AutomaticMigrationDataLossAllowed = true;
        }

        protected override void Seed(Sarookwear.Models.DBModels.ApplicationDbContext context)
        {



            //foreach (var item in context.tblUsers)
            //{
            //    context.Users.Add(new Models.DBModels.AppUser {

            //    });
            //}
            #region Default Language
            //if (context.Languages.Count() <= 0)
            //{
            //    var fa = new TLanguage
            //    {
            //        Id = 1,
            //        Name = "فارسی",
            //        LanguageCulture = "fa-IR",
            //        UniqueSeoCode = "fa",
            //        FlagImge = "/Content/Images/public/lang/ir.png",
            //        IsDefault = true,
            //        Rtl = true,
            //        DisplayOrder = 1,
            //        Published = true,
            //        IsShop = true
            //    };
            //    context.Languages.Add(fa);
            //    context.LocaleStringResources.Add(new TLocaleStringResource { LanguageId = 1, ResourceName = "lan", ResourceValue = "fa" });
            //    context.LocaleStringResources.Add(new TLocaleStringResource { LanguageId = 1, ResourceName = "dir", ResourceValue = "rtl" });
            //    context.LocaleStringResources.Add(new TLocaleStringResource { LanguageId = 1, ResourceName = "align", ResourceValue = "right" });
            //    context.LocaleStringResources.Add(new TLocaleStringResource { LanguageId = 1, ResourceName = "taling", ResourceValue = "left" });
            //}
            #endregion

            #region Local
            if (context.StateProvinces.Count() <= 0)
            {
                var baseDir = AppDomain.CurrentDomain.BaseDirectory.Replace("\\bin", string.Empty) + "\\Migrations";
                context.Database.ExecuteSqlCommand(File.ReadAllText(baseDir + "\\StateProvince.sql"));
            }
            if (context.Cities.Count() <= 0)
            {
                var baseDir = AppDomain.CurrentDomain.BaseDirectory.Replace("\\bin", string.Empty) + "\\Migrations";
                context.Database.ExecuteSqlCommand(File.ReadAllText(baseDir + "\\City.sql"));
            }
            #endregion

            if (!context.Users.Where(c => c.Email.Equals("admin@sarookwear.com")).Any())
            {
                var roleStore = new RoleStore<IdentityRole>(context);
                var roleManager = new RoleManager<IdentityRole>(roleStore);
                var userStore = new UserStore<ApplicationUser>(context);
                var userManager = new UserManager<ApplicationUser>(userStore);

                string[] roles = { "SupperAdmin", "Admin", "Manager", "User", "Editor" };
                foreach (var item in roles)
                {
                    var role = roleManager.FindByName(item);
                    if (role == null)
                    {
                        role = new IdentityRole(item);
                        roleManager.Create(role);
                    }
                }

                var newuser = new ApplicationUser
                {
                    FirstName = "Supper",
                    LastName = "Admin",
                    EmailConfirmed = true,
                    UserName = "admin",
                    Email = "admin@sarookwear.com",
                    PhoneNumberConfirmed = true,
                    TwoFactorEnabled = false,
                    AccessFailedCount = 0,
                    Crd = DateTime.Now.Date,
                    SecurityStamp = Guid.NewGuid().ToString("D")
                };
                userManager.Create(newuser, "S@r00kwe@r");
                userManager.SetLockoutEnabled(newuser.Id, false);
                userManager.AddToRole(newuser.Id, "SupperAdmin");

                //Set Default Permissions For Admin User

                userManager.AddClaim(newuser.Id, new Claim("Permission", "Admin.Index"));
                userManager.AddClaim(newuser.Id, new Claim("Permission", "Admin.Dashboard"));
                userManager.AddClaim(newuser.Id, new Claim("Permission", "Accounts.Index"));
                userManager.AddClaim(newuser.Id, new Claim("Permission", "Accounts.Create"));
                userManager.AddClaim(newuser.Id, new Claim("Permission", "Role.Permissions"));
                userManager.AddClaim(newuser.Id, new Claim("Permission", "Role.UpdatePermissions"));
                userManager.AddClaim(newuser.Id, new Claim("Permission", "Accounts.UserRoles"));
            }
        }
    }
}
