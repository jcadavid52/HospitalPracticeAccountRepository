using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using SharpGrip.FluentValidation.AutoValidation.Mvc.Extensions;

namespace HospitalPracticeAccounts.Aplication
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            var applicationServices = AppDomain.CurrentDomain.GetAssemblies()
             .Where(assembly =>
             {
                 return assembly.FullName is null || assembly.FullName.Contains("Aplication", StringComparison.InvariantCulture);
             })
             .SelectMany(s => s.GetTypes())
             .Where(p => p.CustomAttributes.Any(x => x.AttributeType == typeof(ApplicationServiceAttribute)));


            foreach (var service in applicationServices)
            {
                services.AddTransient(service);
            }

            services.AddFluentValidationAutoValidation();
            services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly);

            return services;
        }
    }
}
