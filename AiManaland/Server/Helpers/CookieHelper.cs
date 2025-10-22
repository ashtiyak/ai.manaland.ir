namespace Server.Helpers
{
    public static class CookieHelper
    {
        public static CookieOptions CreateCookieOptions(
            int? minutes = null,
            int? days = null,
            bool isRefresh = false,
            IConfiguration? cfg = null)
        {
            var options = new CookieOptions
            {
                HttpOnly = true,
                Secure = true, 
                SameSite = SameSiteMode.Strict, 
                Path = "/",
                Expires = days.HasValue
                    ? DateTimeOffset.UtcNow.AddDays(days.Value)
                    : (minutes.HasValue
                        ? DateTimeOffset.UtcNow.AddMinutes(minutes.Value)
                        : null)
            };

            return options;
        }
    }
}
