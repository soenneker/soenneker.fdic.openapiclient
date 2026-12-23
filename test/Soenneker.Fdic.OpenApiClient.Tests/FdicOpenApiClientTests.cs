using System.Threading.Tasks;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;

namespace Soenneker.Fdic.OpenApiClient.Tests;

public sealed class FdicOpenApiClientTests
{
    [Test]
    public async Task SetsDefaultServerAndPreservesOverrides()
    {
        using var adapter = new HttpClientRequestAdapter(new AnonymousAuthenticationProvider());
        _ = new FdicOpenApiClient(adapter);
        await Assert.That(adapter.BaseUrl.TrimEnd('/')).IsEqualTo("https://api.fdic.gov/banks");
        adapter.BaseUrl = "https://example.org";
        _ = new FdicOpenApiClient(adapter);
        await Assert.That(adapter.BaseUrl).IsEqualTo("https://example.org");
    }
}
