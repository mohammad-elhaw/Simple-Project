namespace SemanticKernalIntegration.Gateway;

internal class CustomHeadersHandler : DelegatingHandler
{
    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        
        return await base.SendAsync(request, cancellationToken);
    }
}
