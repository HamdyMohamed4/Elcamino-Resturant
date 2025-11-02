using Microsoft.EntityFrameworkCore;
using ResturantProject.Bl;
using ResturantProject.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.AspNetCore.Authentication.Cookies;


namespace ResturantProject
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // تسجيل الـ DbContext باستخدام سلسلة الاتصال من appsettings.json
            builder.Services.AddDbContext<ConfigContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

            

           builder.Services.AddIdentity<IdentityUser, IdentityRole>(options =>
           {
               options.Password.RequiredLength = 8;
               options.Password.RequireNonAlphanumeric = true;
               options.Password.RequireUppercase = true;
               options.User.RequireUniqueEmail = true;

           }).AddEntityFrameworkStores<ConfigContext>()
            .AddDefaultTokenProviders();

            builder.Services.ConfigureApplicationCookie(options =>
            {
                options.AccessDeniedPath = "/User/AccessDenied";
                options.Cookie.Name = "Cookie";
                options.Cookie.HttpOnly = true;
                options.ExpireTimeSpan = TimeSpan.FromMinutes(720);
                options.LoginPath = "/User/LoginPage";
                options.ReturnUrlParameter = CookieAuthenticationDefaults.ReturnUrlParameter;
                options.SlidingExpiration = true;
            });

            





            // Add services to the container.
            builder.Services.AddControllersWithViews();
            builder.Services.AddSession();
            builder.Services.AddHttpContextAccessor();
            builder.Services.AddDistributedMemoryCache();

            

            
            builder.Services.AddScoped<IMenus,ClsMenuItems>();
            builder.Services.AddScoped<ICategory, ClsCategory>();
            builder.Services.AddScoped<ICustomer, ClsUser>();




            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthentication();
            app.UseAuthorization();

            app.UseSession();






            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=User}/{action=LandingPage}/{id?}");

            //app.MapControllerRoute(
            //    name: "default",
            //    pattern: "{controller=Feature}/{action=Edit}/{id?}");




            app.Run();
        }
    }
}
