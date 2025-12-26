using Chattrix.Domain.Utilities;
using Microsoft.Extensions.DependencyInjection;
using FluentValidation;
using TLAB.Domain.Models.DTO;
using TLAB.Domain.Models.Validators;
namespace Chattrix.Domain.Extensions
{
    public static class DomainServiceRegistration
    {
        public static IServiceCollection AddDomainServices(this IServiceCollection services)
        {
            // Register domain services or interfaces here

            services.AddScoped<EmailHelper, EmailHelper>();
            services.AddScoped<IValidator<UserDTOModel>, StaffValidator>();

            return services;
        }
    }
}
