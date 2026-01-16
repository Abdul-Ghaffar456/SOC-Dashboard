using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection; // Requires NuGet: Microsoft.Extensions.DependencyInjection
using System;
using System.Windows.Forms;

namespace WinFormsApp1
{
    static class Program
    {
        public static IServiceProvider ServiceProvider { get; private set; }

        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.SetHighDpiMode(HighDpiMode.SystemAware);
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Setup Dependency Injection
            var services = new ServiceCollection();
            ConfigureServices(services);
            ServiceProvider = services.BuildServiceProvider();

            // Run Main Form
            // Resolve DashboardForm from DI to inject DbContext automatically
            var mainForm = ServiceProvider.GetRequiredService<DashboardForm>();
            Application.Run(mainForm);
        }

        private static void ConfigureServices(IServiceCollection services)
        {
            // Register DbContext
            services.AddDbContext<AgContext>(options =>
            {
                options.UseSqlServer("Data Source=localhost;Integrated Security=True;Persist Security Info=False;Pooling=False;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=True;Application Name=\"SQL Server Management Studio\";Command Timeout=0");
            });

            // Register Forms
            services.AddTransient<DashboardForm>();
            services.AddTransient<IncidentForm>();
        }
    }
}