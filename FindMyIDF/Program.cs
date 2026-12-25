
using Microsoft.EntityFrameworkCore;
namespace FindMyIDF
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
           
            builder.Services.AddControllersWithViews();
            builder.Services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();

            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            using (var scope = app.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

                if (!db.Corps.Any())
                {
                    var airForce = new Corps { Name = "חיל האוויר" };
                    var tech = new Corps { Name = "חיל התקשוב" };

                    var kwChallenge = new Keyword { Word = "אתגר" };
                    var kwComputers = new Keyword { Word = "מחשבים" };
                    var kwField = new Keyword { Word = "שטח" };

                    var roles = new List<MilitaryRole>
        {
            new MilitaryRole
            {
                RoleName = "תכניתנית",
                Description = "פיתוח תוכנה ומערכות מידע מבצעיות",
                MinDapar = 70,
                MinYomHameaScore = 4,
                Corps = tech,
                Keywords = new List<Keyword> { kwComputers, kwChallenge }
            },
            new MilitaryRole
            {
                RoleName = "בקרית טיסה",
                Description = "פיקוח וניהול של מרחב אווירי",
                MinDapar = 60,
                MinYomHameaScore = 4,
                Corps = airForce,
                Keywords = new List<Keyword> { kwChallenge, kwField }
            }
        };

                    db.MilitaryRoles.AddRange(roles);
                    db.SaveChanges();
                }
            }
            app.Run();
        }
    }
}
