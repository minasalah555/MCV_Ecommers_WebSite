using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PWD.Models;
using PWD.Repositre;

namespace PWD
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();
            builder.Services.AddSession(Options=>
            {
                Options.IdleTimeout = TimeSpan.FromMinutes(30);
            });
            
            builder.Services.AddDbContext<Context>(optionbuilder =>
            {
                optionbuilder.UseSqlServer(builder.Configuration.GetConnectionString("cs"));
            });
           
            builder.Services.AddScoped<IDepartmentRepository,DepartmentRepository>(); //CustomServices and Register
            builder.Services.AddScoped<ICourseRepository, CourseRepository>();
            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
            }
            app.UseRouting();
            app.UseSession();

            app.UseAuthorization();

            app.MapStaticAssets();
            // trinee/1/2   

            app.MapControllerRoute("Route1", "trinee/{id:int}/{crs:int}", new { controller= "Trainee",action= "ShowResult" });

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
