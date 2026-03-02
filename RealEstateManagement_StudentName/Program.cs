using BusinessLogic.Contracts.Services;
using BusinessLogic.Services;
using DataAccess;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using RealEstateManagement_StudentName.Hubs;

namespace RealEstateManagement_StudentName
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddRazorPages();
            // Đăng kí DI cho DBContext
            var connectionString = builder.Configuration.GetConnectionString("DBDefault");
            builder.Services.AddDbContext<Fa25realEstateDbContext>(options =>
                options.UseSqlServer(connectionString));
            // Cấu hình Authen bằng Cookie
            builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
                .AddCookie(options =>
                {
                    options.LoginPath = "/Account/Login";
                    options.LogoutPath = "/Account/Logout";
                    options.ExpireTimeSpan = TimeSpan.FromDays(1);
                    options.SlidingExpiration = true;
                });

            builder.Services.AddScoped<IContractService, ContractService>();
            builder.Services.AddScoped<IAuthService, AuthService>();

            builder.Services.AddSignalR();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();


            // Pipeline
            
            app.UseAuthentication();
            app.UseAuthorization();

            app.MapRazorPages();
            app.MapHub<ContractHub>("/hubs/contract");
            app.MapGet("/", () => Results.Redirect("/Account/Login"));

            app.Run();
        }
    }
}
