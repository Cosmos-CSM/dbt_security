using CSharp_Database_Extension;
using CSharp_Database_Extension.Depots.Abstractions.Bases;

using CSharp_Extension.Common.Abstractions.Interfaces;

using CSM_Security_Database_Core.Depots.Abstractions.Interfaces;
using CSM_Security_Database_Core.Entities;

namespace CSM_Security_Database_Core.Depots;

/// <inheritdoc cref="IProfilesDepot"/>
public class ProfilesDepot
    : DepotBase<SecurityDatabase, Profile>, IProfilesDepot {

    /// <summary>
    ///     Creates a new instance.
    /// </summary>
    /// <param name="Database">
    ///     Security database context.
    /// </param>
    /// <param name="Disposer">
    ///     Data disposr context manager.
    /// </param>
    public ProfilesDepot(SecurityDatabase Database, IDisposer<IEntity>? Disposer)
        : base(Database, Disposer) {
    }
}
