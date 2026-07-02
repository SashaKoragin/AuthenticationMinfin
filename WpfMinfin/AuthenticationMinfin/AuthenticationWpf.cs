using System.Collections.Specialized;
using System.Diagnostics;
using System.Net;
using System.Net.Http;
using System.Security.Authentication;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using static System.Formats.Asn1.AsnWriter;

namespace WpfMinfin.AuthenticationMinfin
{
    public class AuthenticationWpf
    {
        private CookieContainer _cookieContainer { get; set; } = new CookieContainer();
        /// <summary>
        /// Куки сайта
        /// </summary>
        private List<Cookie> CookieWeb { get; set; } = new List<Cookie>();

        /// <summary>
        /// Индекс Cookie
        /// </summary>
        private int IndexHeaderCookie { get; set; } = -1;
        private CookieContainer _cookieContainer2 { get; set; } = new CookieContainer();
        private TextBox _log { get; set; }
        private HttpClient Client1 { get; set; }
        private HttpClientHandler Handler1 { get; set; }

        private HttpClient Client2 { get; set; }
        private HttpClientHandler Handler2 { get; set; }

        private string WebSite = "https://gp.minfin.ru/";

        private IDisposable _subscription;

        public AuthenticationWpf(X509Certificate2 certificate, TextBox log)
        {
            _log = log;
            var observer = new HttpRedirectObserver(_log);
            _subscription = DiagnosticListener.AllListeners.Subscribe(observer);
            _log.AppendText("=== Начато отслеживание редиректов ===\n");

            Handler1 = new HttpClientHandler()
            {
                CookieContainer = new CookieContainer(),
                UseCookies = true,
                AllowAutoRedirect = true,
                ClientCertificates = { certificate },
                ClientCertificateOptions = ClientCertificateOption.Manual,
                SslProtocols = SslProtocols.Tls12,
                //UseProxy = true,
                ServerCertificateCustomValidationCallback = (msg, cert, chain, errors) => true
            };
            //Handler.https://poib.minfin.ru
            Client1 = new HttpClient(Handler1);
            Handler2 = new HttpClientHandler()
            {
                CookieContainer = _cookieContainer,
                UseCookies = true,
                //AutomaticDecompression = DecompressionMethods.All,
                AllowAutoRedirect = false,
                ClientCertificates = { certificate },
                Credentials = CredentialCache.DefaultNetworkCredentials,
                ClientCertificateOptions = ClientCertificateOption.Manual,
                SslProtocols = SslProtocols.Tls12 | SslProtocols.Tls13,

                ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
            };
            Client2 = new HttpClient(Handler2);
            Client2.DefaultRequestHeaders.UserAgent.ParseAdd("Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/136.0.0.0 YaBrowser/25.6.0.0 Safari/537.36");
            Client2.DefaultRequestHeaders.Accept.ParseAdd("text/html,application/xhtml+xml,application/xml;q=0.9,image/avif,image/webp,image/apng,*/*;q=0.8,application/signed-exchange;v=b3;q=0.7");

            //var t = "http://gp.minfin.ru/identity/signin-oidc?code=B1A1B6F6D975AC1563B1965D86089A7540A39C6BC3A3BE189F11375EFBBC67F9&scope=openid profile roles role_ids usr_snils&state=CfDJ8NgYzFrQ2i5FrAZ0kuU_Z09GQ23AeWz95jDB0184R4BqoYuSSZ0tveER5XxK2qyDdrvPxgY_2Biy9JxdwcVfg1OGn8yyW9xoqzvq-6RVm3SxHKmyPpjV33lLJa_or9wUDVQu_xDcFnS0nGVk2XLAVURcpAsiCeh-n1HO0V_Ecr-6OhGORwPzQGfom9wFvc_ETUoBzhxp3gslJEUW1p01NBBmwf8XW2FhHk8-vmrhyoxdVNwi-YzZLFrOCQfcBpGH_8jKgVb7Y4czCy2q9kFaEtklMPXIGF96R9HREd6ruYsy&session_state=6PrBkEvWXKNivOKxZNvwsHHblCOIpC6qihG7t3iaZO4.4377A7937F07CEDAD10601A80FD3E8A1".Split("?");
            //var uri = $"{t[0]}?{Uri.EscapeDataString(t[1])}";
        }




        /// <summary>
        /// Тест забираем ссылку в кнопке Войти по сертификату
        /// </summary>
        /// <returns></returns>
        public async Task<string> Authorization()
        {


            var response = await Client1.GetAsync(WebSite);
            if (response.StatusCode == HttpStatusCode.OK ||
                response.StatusCode == HttpStatusCode.Redirect ||
                response.StatusCode == HttpStatusCode.Moved)
            {
                var locationHost = response.RequestMessage?.RequestUri;
                response = await Client1.GetAsync(locationHost);
                var content = await response.Content.ReadAsStringAsync();
                HtmlAgilityPack.HtmlDocument document = new HtmlAgilityPack.HtmlDocument();
                document.LoadHtml(content);
                var webPathLogin = document.DocumentNode
                    .SelectSingleNode(".//a[@class=\"btn btn--wide btn-primary provider--tlscertificate\"]")
                    .GetAttributeValue("href", "default").Replace("amp;", "");
                var webResource = WebUtility.UrlDecode("https://poib.minfin.ru" + webPathLogin);
                return webResource;
            }

            return null;
        }

        /// <summary>
        /// Коне
        /// </summary>
        /// <param name="locationUrl"></param>
        /// <param name="values"></param>
        public async Task<string> ConnectUrlButtonAutoRedirect(string locationUrl, NameValueCollection values)
        {
            //_cookieContainer = Handler1.CookieContainer;
            foreach (var key in values.AllKeys)
            {
                Application.Current.Dispatcher.Invoke(() => { _log.AppendText($"Ключ: -> {key}  Значение: -> {values[key]}\r\n"); });
            }

            var currentUrl = locationUrl;
            var maxRedirects = 10;
            var redirectCount = 0;

            HttpResponseMessage? response = null;
            HttpResponseMessage? finishAuthorization = null;
            while (redirectCount < maxRedirects)
            {
                //foreach (var cookie in _cookieContainer2.GetAllCookies())
                //{
                //    var c = cookie.ToString();
                //}

                if (currentUrl.Contains("identity/signin-oidc"))
                {
                    response = await Client1.GetAsync(currentUrl);
                    var content = await response.Content.ReadAsStringAsync();
                    Application.Current.Dispatcher.Invoke(() => { _log.AppendText(content); });
                    return content;
                }
                else
                {
                    response = await Client2.GetAsync(currentUrl);
                }
                //if (response.Headers.TryGetValues("Set-Cookie", out var setCookieHeaders))
                //{
                //    foreach (var header in setCookieHeaders)
                //    {
                //        ProcessSetCookieHeader(header, new Uri(currentUrl));
                //    }
                //}
                //response.C
                // Если это не редирект - возвращаем ответ
                if (!IsRedirect(response.StatusCode))
                {
                    finishAuthorization = response;
                }


                // Получаем URL редиректа
                var redirectUrl = response.Headers.Location;


                if (redirectUrl == null)
                {
                    Application.Current.Dispatcher.Invoke(() => { _log.AppendText($"Отсутствие ссылки"); });
                    return "";
                }
                //if (redirectUrl.ToString().Contains("signin-oidc"))
                //{
                //    foreach (var cookie in CookieWeb) {
                //        //Handler2.CookieContainer.Add(cookie);
                //        Application.Current.Dispatcher.Invoke(() => { _log.AppendText($"Cookie возвращенные: -> {cookie.ToString()}\r\n"); });
                //        var c = cookie.ToString();
                //    }

                //    Client2.DefaultRequestHeaders.Host = "gp.minfin.ru";
                //    Client2.DefaultRequestHeaders.Add("Sec-Ch-Ua", "\"Chromium\";v=\"128\", \"Not; A = Brand\";v=\"24\", \"YaBrowser\";v=\"24.10\", \"Yowser\";v=\"2.5\"");
                //    Client2.DefaultRequestHeaders.Add("Sec-Ch-Ua-Mobile", "?0");
                //    Client2.DefaultRequestHeaders.Add("Sec-Ch-Ua-Platform", "\"Windows\"");
                //    Client2.DefaultRequestHeaders.Add("Sec-Fetch-Dest", "document");
                //    Client2.DefaultRequestHeaders.Add("Sec-Fetch-Mode", "navigate");
                //    Client2.DefaultRequestHeaders.Add("Sec-Fetch-Site", "cross-site");
                //    Client2.DefaultRequestHeaders.Add("Sec-Fetch-User", "?1");
                //    Client2.DefaultRequestHeaders.Add("Upgrade-Insecure-Requests", "1");
                //    //  var urlReplaceRule = Regex.Replace(redirectUrl.ToString(), "scope=(.+)&state", $"scope={Uri.EscapeDataString(values["scope"])}&state");
                //    //  Application.Current.Dispatcher.Invoke(() => { _log.AppendText($"Поменяли Scope (Роли сервера): -> {urlReplaceRule}\r\n"); });
                //    // redirectUrl = new Uri(urlReplaceRule);
                //}
                // Если Location относительный, преобразуем в абсолютный
                if (!redirectUrl.IsAbsoluteUri)
                {
                    // redirectUrl = new Uri(new Uri(currentUrl), redirectUrl);
                    var fixedUrl = $"https://poib.minfin.ru{redirectUrl}&redirect_uri={Uri.EscapeDataString(values["redirect_uri"])}&response_type={values["response_type"]}&scope={Uri.EscapeDataString(values["scope"])}&nonce={values["nonce"]}&state={values["state"]}&x-client-SKU={values["x-client-SKU"]}&x-client-ver={values["x-client-ver"]}".ToString();
                    Application.Current.Dispatcher.Invoke(() => { _log.AppendText($"Собрали проблемный абсолютный путь: -> {fixedUrl}\r\n"); });
                    redirectUrl = new Uri(fixedUrl);
                }
                if (redirectUrl.ToString().Contains("auth/authorize"))

                    // Здесь проверяем проблемный редирект
                    if (redirectUrl.ToString().Contains("certificate?ReturnUrl"))
                    {
                        // Заменяем проблемную часть URL

                    }
                currentUrl = redirectUrl.ToString();

                //values = HttpUtility.ParseQueryString(redirectUrl.Query);
                //foreach (var key in values.AllKeys)
                //{
                //    Application.Current.Dispatcher.Invoke(() => { _log.AppendText($"Ключ: -> {key}  Значение: -> {values[key]}\r\n"); });
                //}
                redirectCount++;
            }
            Application.Current.Dispatcher.Invoke(() => { _log.AppendText($"Превышено максимальное количество редиректов"); });
            throw new Exception("Превышено максимальное количество редиректов");
            return "";
        }

        private bool IsRedirect(HttpStatusCode statusCode)
        {
            return statusCode == HttpStatusCode.MovedPermanently ||    // 301
                   statusCode == HttpStatusCode.Found ||               // 302
                   statusCode == HttpStatusCode.SeeOther ||            // 303
                   statusCode == HttpStatusCode.TemporaryRedirect ||   // 307
                   statusCode == HttpStatusCode.PermanentRedirect;     // 308
        }

        private void ProcessSetCookieHeader(string setCookieHeader, Uri uri)
        {
            try
            {
                // Разбиваем заголовок на части
                var parts = setCookieHeader.Split(';');
                if (parts.Length == 0) return;

                // Извлекаем имя и значение cookie
                var nameValue = parts[0].Split('=');
                if (nameValue.Length != 2) return;

                var name = nameValue[0].Trim();
                var value = nameValue[1].Trim();

                // Создаем новую cookie
                var cookie = new Cookie(name, value);

                // Обрабатываем атрибуты cookie
                for (int i = 1; i < parts.Length; i++)
                {
                    var attribute = parts[i].Trim();
                    if (string.IsNullOrEmpty(attribute)) continue;

                    var attrParts = attribute.Split('=');
                    var attrName = attrParts[0].Trim();
                    var attrValue = attrParts.Length > 1 ? attrParts[1].Trim() : null;

                    switch (attrName.ToLower())
                    {
                        case "domain":
                            cookie.Domain = attrValue;
                            break;
                        case "path":
                            cookie.Path = attrValue;
                            break;
                        case "expires":
                            if (DateTime.TryParse(attrValue, out var expires))
                                cookie.Expires = expires;
                            break;
                        case "max-age":
                            if (int.TryParse(attrValue, out var maxAge))
                                cookie.Expires = DateTime.Now.AddSeconds(maxAge);
                            break;
                        case "secure":
                            cookie.Secure = true;
                            break;
                        case "httponly":
                            cookie.HttpOnly = true;
                            break;
                            //  case "samesite":
                            // Обработка SameSite атрибута
                            // if (Enum.TryParse<SameSiteMode>(attrValue, true, out var sameSite))
                            //     cookie.SameSite = sameSite;
                            //   break;
                    }
                }

                // Добавляем cookie в контейнер

                _cookieContainer2.Add(uri, cookie);
                CookieWeb.Add(cookie);
                IndexHeaderCookie++;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to process cookie: {ex.Message}");
            }
        }

    }

    // Класс для перехвата событий HttpClient
    public class HttpRedirectObserver : IObserver<DiagnosticListener>
    {
        private readonly TextBox _logTextBox;

        public HttpRedirectObserver(TextBox logTextBox)
        {
            _logTextBox = logTextBox;
        }

        public void OnNext(DiagnosticListener listener)
        {
            if (listener.Name == "HttpHandlerDiagnosticListener")
            {
                listener.Subscribe(new RedirectTracker(_logTextBox));
            }
        }

        // Другие методы интерфейса...
        public void OnCompleted()
        {
        }

        public void OnError(Exception error)
        {
        }

        private class RedirectTracker : IObserver<KeyValuePair<string, object>>
        {
            private readonly TextBox _logTextBox;
            /// <summary>
            /// Куки сайта
            /// </summary>
            private List<Cookie> CookieWeb { get; set; } = new List<Cookie>();
            public RedirectTracker(TextBox logTextBox)
            {
                _logTextBox = logTextBox;
            }

            public void OnNext(KeyValuePair<string, object> value)
            {
                if (value.Key == "System.Net.Http.HttpRequestOut.Stop")
                {
                    var data = GetResponseFromValue(value.Value);
                    if (data.Headers?.Location != null)
                    {

                        if (data.Headers.TryGetValues("Set-Cookie", out var setCookieHeaders))
                        {
                            foreach (var header in setCookieHeaders)
                            {
                                ProcessSetCookieHeader(header, data.Headers.Location);
                            }
                        }
                        var message = $"Редирект: {(int)data.StatusCode} -> {data.StatusCode} → {data.Headers.Location}\n";

                        Application.Current.Dispatcher.Invoke(() => { _logTextBox.AppendText(message); });
                    }
                    else
                    {
                        var message = $"\r\nКрайний: {(int)data.StatusCode} -> {data.StatusCode} →  \n";
                        Application.Current.Dispatcher.Invoke(() => { _logTextBox.AppendText(message); });
                        foreach (var cookie in CookieWeb)
                        {
                            //Handler2.CookieContainer.Add(cookie);
                            Application.Current.Dispatcher.Invoke(() => { _logTextBox.AppendText($"Cookie возвращенные: -> {cookie.ToString()}\r\n"); });
                            //var c = cookie.ToString();
                        }
                    }
                }
            }

            private static HttpResponseMessage GetResponseFromValue(object value)
            {
                // Способ 1: Через reflection (надежнее)
                var prop = value.GetType().GetProperty("Response");
                return prop?.GetValue(value) as HttpResponseMessage;

                // ИЛИ Способ 2: Через dynamic (проще, но требует проверки)
                // dynamic data = value;
                // return data.Response as HttpResponseMessage;
            }

            public void OnCompleted()
            {
            }

            public void OnError(Exception error)
            {
            }
            private void ProcessSetCookieHeader(string setCookieHeader, Uri uri)
            {
                try
                {
                    // Разбиваем заголовок на части
                    var parts = setCookieHeader.Split(';');
                    if (parts.Length == 0) return;

                    // Извлекаем имя и значение cookie
                    var nameValue = parts[0].Split('=');
                    if (nameValue.Length != 2) return;

                    var name = nameValue[0].Trim();
                    var value = nameValue[1].Trim();

                    // Создаем новую cookie
                    var cookie = new Cookie(name, value);

                    // Обрабатываем атрибуты cookie
                    for (int i = 1; i < parts.Length; i++)
                    {
                        var attribute = parts[i].Trim();
                        if (string.IsNullOrEmpty(attribute)) continue;

                        var attrParts = attribute.Split('=');
                        var attrName = attrParts[0].Trim();
                        var attrValue = attrParts.Length > 1 ? attrParts[1].Trim() : null;

                        switch (attrName.ToLower())
                        {
                            case "domain":
                                cookie.Domain = attrValue;
                                break;
                            case "path":
                                cookie.Path = attrValue;
                                break;
                            case "expires":
                                if (DateTime.TryParse(attrValue, out var expires))
                                    cookie.Expires = expires;
                                break;
                            case "max-age":
                                if (int.TryParse(attrValue, out var maxAge))
                                    cookie.Expires = DateTime.Now.AddSeconds(maxAge);
                                break;
                            case "secure":
                                cookie.Secure = true;
                                break;
                            case "httponly":
                                cookie.HttpOnly = true;
                                break;
                                //  case "samesite":
                                // Обработка SameSite атрибута
                                // if (Enum.TryParse<SameSiteMode>(attrValue, true, out var sameSite))
                                //     cookie.SameSite = sameSite;
                                //   break;
                        }
                    }

                    // Добавляем cookie в контейнер


                    CookieWeb.Add(cookie);

                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Failed to process cookie: {ex.Message}");
                }
            }

        }
    }
}