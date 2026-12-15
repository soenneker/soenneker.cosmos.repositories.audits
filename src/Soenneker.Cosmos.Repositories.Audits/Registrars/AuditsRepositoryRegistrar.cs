using System;
using System.Text.Json.Serialization;
using System.Diagnostics.CodeAnalysis;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Soenneker.Utils.MemoryStream.Abstract;
using Soenneker.Cosmos.Container.Abstract;
using Soenneker.Utils.UserContext.Abstract;
using Soenneker.Utils.BackgroundQueue.Abstract;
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
    [RequiresUnreferencedCode("Reflection serialization requires preserved document members. Supply a generated JsonSerializerContext instead.")]
    [RequiresDynamicCode("Reflection serialization can require runtime code generation. Supply a generated JsonSerializerContext instead.")]
    public static IServiceCollection AddAuditsRepositoryAsSingleton(this IServiceCollection services)
    {
        return services.AddAuditsRepositoryAsScoped();
    }

    /// <summary>
    /// Adds <see cref="IAuditsRepository"/> as a scoped service. <para/>
    /// </summary>
    /// <param name="services">Service collection that receives the registration.</param>
    /// <returns>The same service collection, so additional registrations can be chained.</returns>
    [RequiresUnreferencedCode("Reflection serialization requires preserved document members. Supply a generated JsonSerializerContext instead.")]
    [RequiresDynamicCode("Reflection serialization can require runtime code generation. Supply a generated JsonSerializerContext instead.")]
    public static IServiceCollection AddAuditsRepositoryAsScoped(this IServiceCollection services)
    {
        return Register(services, static sp => new AuditsRepository(
            sp.GetRequiredService<ICosmosContainerUtil>(), sp.GetRequiredService<IConfiguration>(),
            sp.GetRequiredService<ILogger<AuditsRepository>>(), sp.GetRequiredService<IUserContext>(),
            sp.GetRequiredService<IBackgroundQueue>(), sp.GetRequiredService<IMemoryStreamUtil>()));
    }

    /// <summary>Registers the audit repository with source-generated serialization metadata.</summary>
    /// <param name="services">The service collection.</param>
    /// <param name="jsonContext">Metadata for all audit documents and their entity payloads.</param>
    /// <returns>The same service collection.</returns>
    public static IServiceCollection AddAuditsRepositoryAsScoped(this IServiceCollection services, JsonSerializerContext jsonContext)
    {
        ArgumentNullException.ThrowIfNull(jsonContext);
        return Register(services, sp => new AuditsRepository(
            sp.GetRequiredService<ICosmosContainerUtil>(), sp.GetRequiredService<IConfiguration>(),
            sp.GetRequiredService<ILogger<AuditsRepository>>(), sp.GetRequiredService<IUserContext>(),
            sp.GetRequiredService<IBackgroundQueue>(), sp.GetRequiredService<IMemoryStreamUtil>(), jsonContext));
    }

    private static IServiceCollection Register(IServiceCollection services, Func<IServiceProvider, IAuditsRepository> factory)
    {
        services.AddBackgroundQueueAsSingleton()
                .AddUserContextAsScoped()
                .AddCosmosContainerUtilAsSingleton()
                .TryAddScoped(factory);

        return services;
    }
}
