using CSharp_Database_Extension_Testing.Abstractions.Bases;

using CSM_Security_Database_Core;

namespace Integration_Tests;

/// <summary>
///     Integration tests class for <see cref="SecurityDatabase"/>
/// </summary>
public class SecurityDatabaseTests
    : DatabaseIntegrationTestsBase<SecurityDatabase> {


    /// <summary>
    ///     Creates a new instance.
    /// </summary>
    public SecurityDatabaseTests()
        : base() {
    }
}
