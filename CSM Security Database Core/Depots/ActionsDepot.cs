using CSharp_Database_Extension;
using CSharp_Database_Extension.Depots.Abstractions.Bases;

using CSharp_Extension.Common.Abstractions.Interfaces;

using CSM_Security_Database_Core.Depots.Abstractions.Interfaces;

namespace CSM_Security_Database_Core.Depots;

/// <inheritdoc cref="IActionsDepot"/>
public class ActionsDepot
    : DepotBase<SecurityDatabase, Entities.Action>,
    IActionsDepot {

    /// <summary>
    ///     Creates a new instance.
    /// </summary>
    /// <param name="database">
    ///     Security database context dependency.
    /// </param>
    /// <param name="disposer">
    ///     Disposer data context dependency.
    /// </param>
    public ActionsDepot(SecurityDatabase database, IDisposer<IEntity>? disposer) : base(database, disposer) {
    }
}
