using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

using CSharp_Database_Extension;

using CSM_Security_Database_Core.Entities;

namespace CSM_Security_Database_Core.Abstractions.Bases;
/// <summary>
///     Represents a [CSM Security Database] entity base, for core entities.
/// </summary>
/// <remarks>
///     Usage must be exclusively for [CSM Security Database] entities.
/// </remarks>
public abstract class SecurityEntityBase<TStatus, TUser>
    : EntityBase<TStatus, TUser>
    where TStatus : class, IEntity<TStatus, TUser>
    where TUser : class, IEntity<TStatus, TUser> {

    /// <inheritdoc/>
    [JsonIgnore]
    public override Type Database { get; init; } = typeof(SecurityDatabase);

    /// <inheritdoc/>
    [JsonIgnore, NotMapped]
    public new TStatus SystemStatus { get; set; } = default!;

    /// <inheritdoc/>
    [JsonIgnore, NotMapped]
    public new TUser EntityOwner { get; set; } = default!;

}

/// <summary>
///     Represents a [CSM Database Security] entity base. 
/// </summary>
/// <remarks>
///     Usage must be exclusively for [CSM Database Security] entities.
/// </remarks>
public abstract class SecurityEntityBase
    : EntityBase<EntityState, User> {

    /// <inheritdoc/>
    [JsonIgnore]
    public override Type Database { get; init; } = typeof(SecurityDatabase);

}

