using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Soenneker.Cosmos.Container.Registrars;
using Soenneker.Cosmos.Repositories.Audits.Abstract;
using Soenneker.Utils.BackgroundQueue.Registrars;
using Soenneker.Utils.UserContext.Registrars;

namespace Soenneker.Cosmos.Repositories.Audits.Registrars;

/// <summary>
/// A data persistence abstraction layer for Cosmos DB Audit type documents
/// </summary>
public static class AuditsRepositoryRegistrar
{
    /// <summary>
    /// Adds <see cref="IAuditsRepository"/> as a scoped service for compatibility with callers using the former singleton-named registration.
    /// </summary>
    /// <param name="services">Service collection that receives the registration.</param>
    /// <returns>The same service collection, so additional registrations can be chained.</returns>
    [System.Obsolete("AuditsRepository depends on scoped user context. Use AddAuditsRepositoryAsScoped instead.")]
    [System.Diagnostics.CodeAnalysis.RequiresUnreferencedCode("Registers services that use reflection-based serialization.")]
    public static IServiceCollection AddAuditsRepositoryAsSingleton(this IServiceCollection services)
    {
        services.AddBackgroundQueueAsSingleton()
                .AddUserContextAsScoped()
                .AddCosmosContainerUtilAsSingleton()
                .TryAddScoped<IAuditsRepository, AuditsRepository>();

        return services;
    }

    /// <summary>
    /// Adds <see cref="IAuditsRepository"/> as a scoped service. <para/>
    /// </summary>
    /// <param name="services">Service collection that receives the registration.</param>
    /// <returns>The same service collection, so additional registrations can be chained.</returns>
    [System.Diagnostics.CodeAnalysis.RequiresUnreferencedCode("Registers services that use reflection-based serialization.")]
    public static IServiceCollection AddAuditsRepositoryAsScoped(this IServiceCollection services)
    {
        services.AddBackgroundQueueAsSingleton()
                .AddUserContextAsScoped()
                .AddCosmosContainerUtilAsSingleton()
                .TryAddScoped<IAuditsRepository, AuditsRepository>();

        return services;
    }
}
