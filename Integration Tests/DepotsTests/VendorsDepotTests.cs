using CSharp_Database_Extension.Depots.Models;
using CSharp_Database_Extension.Depots.Models.Structs;

using CSM_Security_Database_Core.Depots;
using CSM_Security_Database_Core.Entities;

using CSM_Security_Database_Testing.Abstractions.Bases;
using CSM_Security_Database_Testing.Utils;

using Microsoft.EntityFrameworkCore;

namespace Integration_Tests.DepotsTests;

/// <summary>
///     Integration tests class for <see cref="VendorsDepot"/>.
/// </summary>
public class VendorsDepotTests
    : SecurityDepotIntegrationTestsBase<Vendor, VendorsDepot> {

    protected override async Task<Vendor> EntityFactory(string Entropy) {
        Vendor vendor = DraftUtils.Vendor();
        return await Task.FromResult(vendor);
    }

    public override async Task Update_Single_Success() {
        //Expectation
        Vendor vendor = await _storeManager.StoreVendor(
                new Vendor {
                    Users = [
                            DraftUtils.User()
                        ]
                }
            );

        User exUser = await _storeManager.StoreUser();

        // Acting 
        UpdateOutput<Vendor> actOutput = await _depot.Update(
                new QueryInput<Vendor, UpdateInput<Vendor>> {
                    Parameters = new UpdateInput<Vendor> {
                        Entity = vendor,
                        Relations = new Dictionary<string, IDictionary<string, RelationUpdate[]>> {
                            {
                                nameof(Vendor.Users),
                                new Dictionary<string, RelationUpdate[]> {
                                    {
                                        string.Empty,
                                        [
                                            new RelationUpdate{
                                                Action = RelationUpdateAction.ADD,
                                                Entity = exUser
                                            }
                                        ]
                                    }
                                }
                            }
                        },
                    },
                    PostProcessor = (query) => {
                        return query.Include(
                                obj => obj.Users
                            );
                    }
                }
            );

        // Asserting
        Vendor? ogVendor = actOutput.Original;
        Vendor newVendor = actOutput.Updated;

        Assert.NotNull(ogVendor);
        Assert.Single(ogVendor.Users);
        Assert.Equal(2, newVendor.Users.Count);

        Assert.Contains(newVendor.Users, newVendorUser => newVendorUser.Id == exUser.Id);

    }
}