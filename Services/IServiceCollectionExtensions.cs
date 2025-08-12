using Hyatt.Models;
using Hyatt.Models.EmailNotifications;
using Hyatt.Repository;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Hyatt.Services
{
    public static class IServiceCollectionExtensions
    {
        /// <summary>
        /// Injects Hyatt services into the IoC container.
        /// </summary>
        public static void AddHyattServices(this IServiceCollection services)
        {
            AddViewComponentServices(services);
            AddRepositories(services);


        }


        private static void AddRepositories(IServiceCollection services)
        {

            services.AddSingleton<OurResortsRepository>();
            services.AddSingleton<FooterSettingRepository>();
            services.AddSingleton<NavigationRepository>();
            services.AddTransient<CountryService>();
            services.AddLocalization(options => options.ResourcesPath = "Resources");
            services.ConfigureOptions<RobotsOptionsSetup>();
            services.ConfigureOptions<EmailNotificationOptionsSetup>();
            services.AddSingleton<IEmailNotificationService, EmailNotificationService>();

            // Registers StateSetup once as singleton for both interfaces
            services.AddSingleton<IConfigureOptions<StateViewModel>, StateSetup>();
            services.AddSingleton<IStateService, StateSetup>();

            services.AddSingleton<IConfigureOptions<CountryViewModel>, CountrySetup>();
            services.AddSingleton<ICountryService, CountrySetup>();

            services.AddSingleton<IConfigureOptions<SecurityQuestionViewModel>, SecurityQuestionSetup>();
            services.AddSingleton<ISecurityQuestionServices, SecurityQuestionSetup>();
        }


        private static void AddViewComponentServices(IServiceCollection services)
        {
            //services.AddSingleton<NavigationService>();
        }
    }
}
