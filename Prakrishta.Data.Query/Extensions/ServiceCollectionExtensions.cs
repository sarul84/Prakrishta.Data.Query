namespace Prakrishta.Data.Query.Extensions
{
    using Microsoft.Extensions.DependencyInjection;
    using Prakrishta.Data.Query.Builders;
    using Prakrishta.Data.Query.Interfaces;
    using Prakrishta.Infrastructure.Extensions;
    using System.Reflection;

    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddDataAccessFramework(this IServiceCollection services)
        {
            services.AddScoped<QueryExecutor>();

            var assembly = Assembly.GetCallingAssembly();
            services.AddClassesAsImplementedInterface(assembly, typeof(IQueryHandler<,>));
            services.AddClassesAsImplementedInterface(assembly, typeof(ICommandHandler<>));

            return services;
        }

    }
}
