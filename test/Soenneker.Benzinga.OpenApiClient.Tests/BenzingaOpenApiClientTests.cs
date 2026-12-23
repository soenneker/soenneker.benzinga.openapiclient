using Soenneker.Tests.HostedUnit;

namespace Soenneker.Benzinga.OpenApiClient.Tests;

[ClassDataSource<Host>(Shared = SharedType.PerTestSession)]
public sealed class BenzingaOpenApiClientTests : HostedUnitTest
{
    public BenzingaOpenApiClientTests(Host host) : base(host)
    {
    }

    [Test]
    public void Default()
    {

    }
}
