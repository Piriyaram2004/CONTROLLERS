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

            builder.Services.AddControllers();


            var app = builder.Build();

            // Configure the HTTP request pipeline.

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }

    }
}
