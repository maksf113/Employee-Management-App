using EmployeeManager.src.Data;
using EmployeeManager.src.Models;
using EmployeeManager.src.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.InMemory;

namespace EmployeeManager.src
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            builder.Services.AddDbContext<AppDbContext>(options => options.UseInMemoryDatabase("EmplyeeDb"));
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("MyCors", options =>
                {
                    options.WithOrigins("http://localhost:4200")
                    .AllowAnyHeader()
                    .AllowAnyMethod();
                });
            });
            // add repository through dependency injection
            builder.Services.AddScoped<IRepository<Employee>,  EmployeeRepository>();

            builder.Services.AddControllers();

            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();

            using (var scope = app.Services.CreateScope())
            {
                var services = scope.ServiceProvider;
                try
                {
                    var context = services.GetRequiredService<AppDbContext>();
                    DataSeeder.Seed(context);
                }
                catch (Exception ex)
                {
                    // Optional: Log errors if seeding fails
                    Console.WriteLine($"An error occurred seeding the DB: {ex.Message}");
                }
            }

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI(conf =>
                {
                    conf.SwaggerEndpoint("/swagger/v1/swagger.json", "API V1");
                    conf.RoutePrefix = string.Empty;
                });
            }

            app.UseCors("MyCors");

            app.MapControllers();

            app.Run();
        }
    }
}
