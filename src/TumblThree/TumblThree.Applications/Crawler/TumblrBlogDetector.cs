using System;
using System.ComponentModel.Composition;
using System.IO;
using System.Net;
using System.Threading.Tasks;

using TumblThree.Applications.Extensions;
using TumblThree.Applications.Services;

namespace TumblThree.Applications.Crawler
{
    [Export(typeof(ITumblrBlogDetector))]
    public class TumblrBlogDetector : ITumblrBlogDetector
    {
        private readonly IWebRequestFactory webRequestFactory;
        private readonly IShellService shellService;
        protected readonly ISharedCookieService cookieService;

        [ImportingConstructor]
        public TumblrBlogDetector(IShellService shellService, ISharedCookieService cookieService,
            IWebRequestFactory webRequestFactory)
        {
            this.webRequestFactory = webRequestFactory;
            this.cookieService = cookieService;
            this.shellService = shellService;
        }

        public async Task<bool> IsTumblrBlogAsync(string url)
        {
            string location = await GetUrlRedirection(url, false);
            return !location.Contains("login_required");
        }

        public async Task<bool> IsHiddenTumblrBlogAsync(string url)
        {
            bool was403 = false;
            try
            {
                url = url + "api/read/json?num=1";
                string location = await GetUrlRedirection(url, false);
                return location.Contains("login_required") || location.Contains("login_register_required") || location.Contains("dashboard/blog/") ||
                    location.Contains("/blog/view/") || location.Contains("/safe-mode?url");
            }
            catch (WebException ex) when ((ex.Response as HttpWebResponse)?.StatusCode == HttpStatusCode.Forbidden)
            {
                was403 = true;
            }
            catch (WebException webException)
            {
                if (webException.Response is null) return false;
                using (var stream = webException.Response.GetResponseStream())
                using (var reader = new StreamReader(stream))
                {
                    string content = await reader.ReadToEndAsync();
                    return content.Contains("X-Hashcash-Solution") || content.Contains("HASHCASH_CONFIG");
                }
            }
            catch (Exception)
            {
            }

            try
            {
                var blogName = url.Replace("https://", "").Split('.')[0];
                url = $"https://api.tumblr.com/v2/blog/{blogName}/avatar";
                string location = await GetUrlRedirection(url, false);
                return was403;
            }
            catch (WebException ex) when ((ex.Response as HttpWebResponse)?.StatusCode == HttpStatusCode.NotFound)
            {
            }
            catch (WebException ex) when ((ex.Response as HttpWebResponse)?.StatusCode == HttpStatusCode.Forbidden)
            {
                return true;
            }

            return false;
        }

        public async Task<bool> IsPasswordProtectedTumblrBlogAsync(string url)
        {
            string location = await GetUrlRedirection(url, true);
            return location.Contains("blog_auth");
        }

        public async Task<bool> IsTumblrBlogWithCustomDomainAsync(string url)
        {
            string page = await GetPage(url);
            return page.Contains("tumblr://x-callback-url/blog?blogName=");
        }

        private async Task<string> GetUrlRedirection(string url, bool useCookies)
        {
            HttpWebRequest request = webRequestFactory.CreateGetRequest(url);
            if (useCookies)
            {
                cookieService.GetUriCookie(request.CookieContainer, new Uri("https://www.tumblr.com/"));
            }
            string location;
            using (var response = await request.GetResponseAsync().TimeoutAfter(shellService.Settings.TimeOut) as HttpWebResponse)
            {
                location = response.ResponseUri.ToString();
            }

            return location;
        }

        private async Task<string> GetPage(string url)
        {
            HttpWebRequest request = webRequestFactory.CreateGetRequest(url);
            string page;
            using (var response = await request.GetResponseAsync().TimeoutAfter(shellService.Settings.TimeOut) as HttpWebResponse)
            {
                page = await webRequestFactory.ReadRequestToEndAsync(request);
            }

            return page;
        }
    }
}
