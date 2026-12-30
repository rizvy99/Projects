using System.Net.Http.Headers;

namespace ShopSphereMVC.Services;

public class SessionTokenHandler : DelegatingHandler
{
    private readonly IHttpContextAccessor _contextAccessor;

    public SessionTokenHandler(IHttpContextAccessor contextAccessor)
    {
        _contextAccessor = contextAccessor;
    }

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var token = _contextAccessor.HttpContext?.Session.GetString("ApiAccessToken");
        if (!string.IsNullOrWhiteSpace(token)) request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return base.SendAsync(request, cancellationToken);
    }
}



