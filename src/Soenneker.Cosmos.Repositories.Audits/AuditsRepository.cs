using Soenneker.Cosmos.Repository.Dtos;
using System;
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

    [System.Diagnostics.CodeAnalysis.RequiresDynamicCode("The default Cosmos serializer relies on reflection. Supply generated serialization metadata for trimming or Native AOT.")]
    [System.Diagnostics.CodeAnalysis.RequiresUnreferencedCode("The default Cosmos serializer relies on reflection. Supply generated serialization metadata for trimming or Native AOT.")]
    public AuditsRepository(ICosmosContainerUtil cosmosContainerUtil, IConfiguration config, ILogger<AuditsRepository> logger, IUserContext userContext,
        IBackgroundQueue backgroundQueue, IMemoryStreamUtil memoryStreamUtil) : base(cosmosContainerUtil, config, logger, userContext, backgroundQueue,
        memoryStreamUtil)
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
