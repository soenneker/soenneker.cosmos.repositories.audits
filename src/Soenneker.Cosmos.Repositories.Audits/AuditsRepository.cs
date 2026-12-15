using Soenneker.Cosmos.Repository.Dtos;
using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Soenneker.Cosmos.Container.Abstract;
using Soenneker.Cosmos.Repositories.Audits.Abstract;
using Soenneker.Cosmos.Repository;
using Soenneker.Documents.Audit;
using Soenneker.Utils.BackgroundQueue.Abstract;
using Soenneker.Utils.MemoryStream.Abstract;
using Soenneker.Utils.UserContext.Abstract;

namespace Soenneker.Cosmos.Repositories.Audits;

public sealed class AuditsRepository : CosmosRepository<AuditDocument>, IAuditsRepository
{
    /// <summary>
    /// Gets or sets container name.
    /// </summary>
    public override string ContainerName => "audits";

    /// <summary>
    /// Gets or sets a value indicating whether audit enabled.
    /// </summary>
    public override bool AuditEnabled => false;

    [RequiresUnreferencedCode("Reflection serialization requires preserved document members. Supply a generated JsonSerializerContext instead.")]
    [RequiresDynamicCode("Reflection serialization can require runtime code generation. Supply a generated JsonSerializerContext instead.")]
    public AuditsRepository(ICosmosContainerUtil cosmosContainerUtil, IConfiguration config, ILogger<AuditsRepository> logger, IUserContext userContext,
        IBackgroundQueue backgroundQueue, IMemoryStreamUtil memoryStreamUtil) : base(cosmosContainerUtil, config, logger, userContext, backgroundQueue,
        memoryStreamUtil)
    {
    }

    public AuditsRepository(ICosmosContainerUtil cosmosContainerUtil, IConfiguration config, ILogger<AuditsRepository> logger, IUserContext userContext,
        IBackgroundQueue backgroundQueue, IMemoryStreamUtil memoryStreamUtil,
        JsonSerializerContext jsonContext)
        : base(cosmosContainerUtil, config, logger, userContext, backgroundQueue, memoryStreamUtil, jsonContext)
    {
    }

    public ValueTask<List<AuditDocument>> GetByEntity(string entityId, CosmosReadOptions? readOptions = null, CancellationToken cancellationToken = default)
    {
        return GetAllByPartitionKey(entityId, readOptions: readOptions, cancellationToken: cancellationToken);
    }

    [Obsolete("Not supported", true)]
#pragma warning disable CS0809 // Keep the override to reject audit writes through the base repository as well.
    public override ValueTask<string> AddItem(AuditDocument document, bool useQueue = false, bool excludeResponse = false,
        CancellationToken cancellationToken = default)
#pragma warning restore CS0809
    {
        throw new NotSupportedException("Audit records may not be added explicitly");
    }

    [Obsolete("Not supported", true)]
    public new ValueTask UpdateItem(string id, AuditDocument document, bool useQueue = false, bool excludeResponse = false,
        CosmosWriteOptions? writeOptions = null, CancellationToken cancellationToken = default)
    {
        throw new NotSupportedException("Audit records may not be updated");
    }

    [Obsolete("Not supported", true)]
    public new ValueTask DeleteItem(string id, bool useQueue = false, CosmosWriteOptions? writeOptions = null, CancellationToken cancellationToken = default)
    {
        throw new NotSupportedException("Audit records may not be deleted");
    }
}
