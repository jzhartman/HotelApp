using HotelAppLibrary.Data;
using HotelAppLibrary.Databases;

namespace HotelBookingApp
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddRazorPages();

            string dbChoice = builder.Configuration.GetValue<string>("DatabaseChoice").ToLower();
            
            switch (dbChoice)
            {
                case "sql":
                    builder.Services.AddTransient<IDatabaseData, SqlData>();
                    break;
                case "sqlite":
                    builder.Services.AddTransient<IDatabaseData, SqliteData>();
                    break;
                default:
                    builder.Services.AddTransient<IDatabaseData, SqlData>();
                    break;
            }


            builder.Services.AddTransient<ISqlDataAccess, SqlDataAccess>();
            builder.Services.AddTransient<ISqliteDataAccess, SqliteDataAccess>();


            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Error");
                // The default HSTS value is 30 days. You may want to change this for product ion scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthorization();

            app.MapRazorPages();

            app.Run();
        }
    }
}
