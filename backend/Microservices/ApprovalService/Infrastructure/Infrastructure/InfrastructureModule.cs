using Domain.Expenses;
using Infrastructure.Expenses;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure
{
    public static class InfrastructureModule
    {
        public static void AddInfrastructure(this IServiceCollection services)
        {
            // add database context
            services.AddCors(options =>
            {
                options.AddPolicy("AllowAll", policy =>
                {
                    policy.AllowAnyOrigin()
                          .AllowAnyMethod()
                          .AllowAnyHeader();
                });
            });
            services.AddDbContext<AppDbContext>(options =>
            {
                options.UseInMemoryDatabase("DemoAppDb");
            });

            services.AddScoped<IExpenseRepository, ExpensesRepository>();
  
        }
    }
}
