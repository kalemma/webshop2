//using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;

namespace webshop2.Services.Session
{
    public class SessionService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private const string CookieName = "CartSessionId";

        public SessionService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public string GetOrCreateSessionId()
        {
            var context = _httpContextAccessor.HttpContext;
            // get session id from cookie, if not exist create new one and set cookie
            if (context.Request.Cookies.TryGetValue(CookieName, out var sessionId))
            {
                return sessionId;
            }
            var newId = Guid.NewGuid().ToString();
            context.Response.Cookies.Append(CookieName, newId, new CookieOptions
            {
                Expires = DateTimeOffset.UtcNow.AddDays(30),
                IsEssential = true
            });
            return newId;
        }

        /* public async string GetOrCreateProtectedSessionStorage()
        {
            await ProtectedBrowserStorage.
            // ?? https://learn.microsoft.com/en-us/answers/questions/1112300/sessions-in-blazor-asp-net-app
        }*/
    }
}
