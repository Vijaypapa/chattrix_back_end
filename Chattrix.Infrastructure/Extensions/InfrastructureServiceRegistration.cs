using System.Reflection;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Chattrix.Domain.Extensions;
using Microsoft.EntityFrameworkCore;
using Chattrix.Domain;
using Chattrix.Domain.Abstractions;
using FluentValidation;
using Chattrix.Infrastructure.DbContext;
using TLAB.Infrastructure.Common;

namespace Chattrix.Infrastructure.Extensions
{
    public static class InfrastructureServiceRegistration
    {
        public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
        {
            #region Register infrastructure services or interfaces here
            services.AddDomainServices();

            #region Database Setup

            services.AddDbContext<ChattrixDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

            #endregion

            #region scoped
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            #endregion

            #region Registers all repository classes in the current assembly with their corresponding interfaces.
            services.AddRepositories();
            #endregion

            return services;

            #endregion
        }

        /// <summary>
        /// Registers all repository classes in the current assembly with their corresponding interfaces.
        /// This method scans the current assembly for all classes that follow the repository naming convention 
        /// (ending with "Repository") and registers them as scoped services.
        /// </summary>
        /// <param name="services">The IServiceCollection to add the services to.</param>
        /// <returns>The IServiceCollection for chaining.</returns>
        private static IServiceCollection AddRepositories(this IServiceCollection services)
        {
            #region dynamically regisert Repositories and interfaces 

            var assembly = Assembly.GetExecutingAssembly();
            Type[] types = assembly.GetTypes();
            IEnumerable<Type> repoTypes = types.Where(t => t.IsClass && !t.IsAbstract &&
                        (t.Name.EndsWith("Repository") ||
                        (t.IsGenericType && t.GetGenericTypeDefinition().Name.EndsWith("Repository`1")))).ToList();

            foreach (Type repoType in repoTypes)
            {
                Type? interfaceType;

                if (repoType.IsGenericType)
                {
                    // Handle generic repository types
                    var genericArguments = repoType.GetGenericArguments();
                    var interfaceName = $"I{repoType.Name.Substring(0, repoType.Name.IndexOf('`'))}`{genericArguments.Length}";
                    interfaceType = repoType.GetInterfaces().FirstOrDefault(i =>
                        i.IsGenericType && i.GetGenericTypeDefinition().Name == interfaceName);
                }
                else
                {
                    // Handle non-generic repository types
                    interfaceType = repoType.GetInterface($"I{repoType.Name}");
                }

                if (interfaceType is not null)
                {
                    if (repoType.IsGenericType)
                    {
                        services.AddScoped(interfaceType.GetGenericTypeDefinition(), repoType.GetGenericTypeDefinition());
                    }
                    else
                    {
                        services.AddScoped(interfaceType, repoType);
                    }
                }
                else
                {
                    // Ensure auto-registration for any service without an implemented interface
                    services.AddScoped(repoType, repoType);
                }
            }

            return services;

            #endregion
        }
    }
}
