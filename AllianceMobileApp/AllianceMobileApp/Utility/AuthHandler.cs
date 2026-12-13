using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;

namespace AllianceMobileApp.Utility
{
    public class AuthHandler : DelegatingHandler
    {
        private readonly IHttpContextAccessor _http;
        public AuthHandler(IHttpContextAccessor http) => _http = http;
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage httpRequestMessage, CancellationToken cancellationToken)
        {
            var context = _http.HttpContext;
            var token = context == null ? null : await context.GetTokenAsync("jwt_token");
            //var token = await SecureStorage.GetAsync("jwt_token");
            if(!string.IsNullOrEmpty(token))
            {
                httpRequestMessage.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
            }
            return await base.SendAsync(httpRequestMessage, cancellationToken);
        }
    }
}
