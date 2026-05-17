using LINQBasics.Implementations;
using LINQBasics.Interface;
using LINQBasics.Models;
using Microsoft.Extensions.DependencyInjection;

namespace LINQBasics
{
    public class Program
    {
        static void Main(string[] args)
        {
            // Create Service Collection
            var services = new ServiceCollection();

            // Register dependencies
            services.AddTransient<IEmployeeService, EmployeeService>();
            services.AddTransient<IStartup, Startup>();

            // Build service provider
            var serviceProvider = services.BuildServiceProvider();

            // Resolve dependency
            var startup = serviceProvider
                            .GetRequiredService<IStartup>();

            startup.Start();

            

        
        }
    }
}