using TASK_MANAGEMENT_SYSTEM.Repositories.Implementations;
using TASK_MANAGEMENT_SYSTEM.Repositories.Interfaces;
using TASK_MANAGEMENT_SYSTEM.Services.Implementations;
using TASK_MANAGEMENT_SYSTEM.Services.Interfaces;

namespace TASK_MANAGEMENT_SYSTEM
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            // In Program.cs, add before builder.Build():
            builder.Services.AddCors(options =>
            {
                options.AddDefaultPolicy(policy =>
                {
                    policy.AllowAnyOrigin()
                          .AllowAnyMethod()
                          .AllowAnyHeader();
                });
            });

            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();

            // Dependency Injection
            builder.Services.AddScoped<IUserRepository, UserRepository>();
            builder.Services.AddScoped<ITaskRepository, TaskRepository>();
            builder.Services.AddScoped<IUserService, UserService>();
            builder.Services.AddScoped<ITaskService, TaskService>();
            var app = builder.Build();



            // Then after var app = builder.Build(), add:

            // Configure the HTTP request pipeline.
            app.UseDefaultFiles(new DefaultFilesOptions
            {
                DefaultFileNames = new List<string> { "dashboard.html" }
            });
            app.UseStaticFiles();

            app.UseCors();
            app.UseHttpsRedirection();
            app.UseAuthorization();
            app.MapControllers();

            app.Run();
        }

    }
}
