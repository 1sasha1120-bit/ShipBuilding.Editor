using ShipBuilding.Repositories;
using ShipBuilding.Repositories.Interfaces;
using ShipBuilding.Web.Services;

namespace ShipBuilding.Web
{
    public class Program
    {
        public static void Main(string[] args)
       {
            var builder = WebApplication.CreateBuilder(args);

            RegisterUoW(builder);

            builder.Services.AddControllersWithViews();

            // Профілі (Models/*/…Profile) і резолвери (Infrastructure/Mapping) знаходяться в цій збірці
            builder.Services.AddAutoMapper(cfg => { }, typeof(Program));

            var app = builder.Build();

            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }

        private static void RegisterUoW(WebApplicationBuilder builder)
        {
            builder.Services.AddSingleton<DataInitializer>();
            builder.Services.AddSingleton<IUnitOfWork>(sp => {
                var initializer = sp.GetRequiredService<DataInitializer>();
                return initializer.CreateUnitOfWork();
            });
            builder.Services.AddTransient<IStatisticsRepository, StatisticsRepository>();
        }
    }
}
