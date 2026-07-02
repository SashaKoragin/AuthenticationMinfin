using System.Collections.Specialized;
using System.Net.Http;
using System.Net;
using System.Security.Authentication;
using System.Security.Cryptography.X509Certificates;
using System.Web;

namespace WpfMinfin.AuthenticationMinfin
{
    public class AuthenticationV2Wpf : IDisposable
    {
        /// <summary>
        /// Признак открытия или закрытия сессии
        /// </summary>
        public bool IsSessionOpen { get; set; }
        private CookieContainer CookieContainer { get; set; } = new ();
        private HttpClient Client { get; set; }
        private HttpClientHandler Handler { get; set; }
        private NameValueCollection Values { get; set; } = new();

        private HttpResponseMessage? Response { get; set; }

        private const string WebSite = "https://gp.minfin.ru/";

        private string? WebResource { get; set; }


        public AuthenticationV2Wpf(X509Certificate2 certificate)
        {
            Handler = new HttpClientHandler()
            {
                CookieContainer = CookieContainer,
                UseCookies = true,
                AllowAutoRedirect = false,
                ClientCertificates = { certificate },
                Credentials = CredentialCache.DefaultNetworkCredentials,
                ClientCertificateOptions = ClientCertificateOption.Manual,
                SslProtocols = SslProtocols.Tls12 | SslProtocols.Tls13,
                ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
            };
            Client = new HttpClient(Handler);
        }


        public async void Authorization()
        {
            var currentUrl = WebSite;
            while (!IsSessionOpen)
            {
                if (currentUrl.Contains("identity/signin-oidc"))
                {
                    Response = await Client.GetAsync(currentUrl);
                }
                else
                {
                    Response = await Client.GetAsync(currentUrl);
                    if (Response.StatusCode == HttpStatusCode.OK)
                    {
                        Response = await Client.GetAsync(currentUrl); //Наверно лишнее не заметил
                        var content = await Response.Content.ReadAsStringAsync();
                        if (content.Contains("Главная"))
                        {
                            IsSessionOpen = true;
                            return; //Авторизация пройдена
                        }
                        HtmlAgilityPack.HtmlDocument document = new HtmlAgilityPack.HtmlDocument();
                        document.LoadHtml(content);
                        var webPathLogin = document.DocumentNode
                            .SelectSingleNode(".//a[@class=\"btn btn--wide btn-primary provider--tlscertificate\"]")
                            .GetAttributeValue("href", "default").Replace("amp;", "");
                        WebResource = WebUtility.UrlDecode("https://poib.minfin.ru" + webPathLogin);
                        Values = HttpUtility.ParseQueryString(new Uri(WebResource).Query);
                    }
                }
                var redirectUrl = Response.Headers.Location;
                if (redirectUrl != null)
                {
                    if (!redirectUrl.IsAbsoluteUri)
                    {
                        if (redirectUrl.ToString() == "/")
                        {
                            redirectUrl = new Uri(WebSite);
                        }
                        else
                        {
                            var fixedUrl = $"https://poib.minfin.ru{redirectUrl}&redirect_uri={Uri.EscapeDataString(Values["redirect_uri"]!)}&response_type={Values["response_type"]!}&scope={Uri.EscapeDataString(Values["scope"]!)}&nonce={Values["nonce"]!}&state={Values["state"]!}&x-client-SKU={Values["x-client-SKU"]!}&x-client-ver={Values["x-client-ver"]!}".ToString();
                            redirectUrl = new Uri(fixedUrl);
                        }
                    }
                }

                if (WebResource != null)
                {
                    currentUrl = WebResource;
                    WebResource = null;
                }
                else
                {
                    if (redirectUrl != null) currentUrl = redirectUrl.ToString();
                }
            }
        }

        public void Dispose()
        {
            Handler.Dispose();
            Client.Dispose();
            Response?.Dispose();
            IsSessionOpen = false;
        }
    }
}