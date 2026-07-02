using System.Collections.Specialized;
using System.Net;
using System.Security.Authentication;
using System.Security.Cryptography.X509Certificates;
using System.Web;
using ModelDataContext.ModelXlsx;
using Newtonsoft.Json;

namespace WebMinfinV2.AuthenticationMinfin
{
    public class WebMinFinAuthorization : IDisposable
    {
        /// <summary>
        /// Признак открытия или закрытия сессии
        /// </summary>
        public bool IsSessionOpen { get; set; }
        private CookieContainer CookieContainer { get; set; } = new();
        private HttpClient Client { get; set; }
        private HttpClientHandler Handler { get; set; }
        private NameValueCollection Values { get; set; } = new();

        private HttpResponseMessage Response { get; set; } = new();
        /// <summary>
        /// Ответ по Ок
        /// </summary>
        private string DatesSite { get; set; }
        /// <summary>
        /// Сайт сервера
        /// </summary>
        private const string WebSite = "https://gp.minfin.ru/";
        /// <summary>
        /// Получения данных из графа БД
        /// </summary>
        private string MinFinGraphQl = "https://gp.minfin.ru/graphql/";
        /// <summary>
        /// Api для отправки на согласование
        /// </summary>
        private string SendDpCheckpointExecution = "https://gp.minfin.ru/api-proxied/BpInteraction/SendDpCheckpointExecution";
        /// <summary>
        /// Ссылка для вкладки файла на сервер 
        /// </summary>
        private string AddFileToServer = "https://gp.minfin.ru/api-proxied/File";
        public WebMinFinAuthorization(X509Certificate2 certificate)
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


        public async Task<bool> Authorization()
        {
            var currentUrl = WebSite;
            var webResource = "";
            while (!IsSessionOpen)
            {
                Response = Client.GetAsync(currentUrl).Result;
                if (Response.StatusCode == HttpStatusCode.OK)
                {
                    var content = await Response.Content.ReadAsStringAsync();
                    if (content.Contains("Главная"))
                    {
                        IsSessionOpen = true;
                        return IsSessionOpen; //Авторизация пройдена
                    }
                    HtmlAgilityPack.HtmlDocument document = new HtmlAgilityPack.HtmlDocument();
                    document.LoadHtml(content);
                    var webPathLogin = document.DocumentNode
                        .SelectSingleNode(".//a[@class=\"btn btn--wide btn-primary provider--tlscertificate\"]")
                        .GetAttributeValue("href", "default").Replace("amp;", "");
                    webResource = WebUtility.UrlDecode("https://poib.minfin.ru" + webPathLogin);
                    Values = HttpUtility.ParseQueryString(new Uri(webResource).Query);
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
                if (!string.IsNullOrWhiteSpace(webResource))
                {
                    currentUrl = webResource;
                    webResource = null;
                }
                else
                {
                    if (redirectUrl != null) currentUrl = redirectUrl.ToString();
                }
            }
            return IsSessionOpen; //Авторизация не пройдена
        }

        /// <summary>
        /// Запрос на данные по фильтру
        /// </summary>
        /// <param name="bodyModel">Фильтр GraphQl</param>
        /// <param name="isAdd">Признак запроса на добавление месяца и шода</param>
        /// <param name="month">Генерация в заголовке месяца</param>
        /// <param name="year">Генерация в заголовке года</param>
        /// <returns></returns>
        public async Task<T> ReturnModelPostMinfin<T>(string bodyModel, bool isAdd = false, int month = 1, int year = 2022)
        {
            var content = new StringContent(bodyModel, System.Text.Encoding.UTF8, "application/json");
            if (isAdd)
            {
                content.Headers.Add("monitoringParams", "{\"month\":" + month + ",\"year\":" + year + "}");
                content.Headers.Add("departmentId", "69");
            }
            Response = Client.PostAsync(MinFinGraphQl, content).Result;
            if (Response.StatusCode == HttpStatusCode.OK)
            {
                DatesSite = await Response.Content.ReadAsStringAsync();
            }
            return typeof(T).FullName == "System.String"
                ? (T)Convert.ChangeType(DatesSite, typeof(T))
                : JsonConvert.DeserializeObject<T>(DatesSite, new JsonSerializerSettings()
                {
                    NullValueHandling = NullValueHandling.Ignore,
                    DateFormatString = "dd.MM.yyyy"
                });
        }

        /// <summary>
        /// Запрос на отправку данных на согласование
        /// </summary>
        /// <param name="bodyModel">Модель для отправки на согласование</param>
        /// <returns></returns>  //Метод надо тестировать на живых данных
        public async Task<T> ReturnModelPostMinfinSendDpCheckpointExecution<T>(string bodyModel)
        {
            var content = new StringContent(bodyModel, System.Text.Encoding.UTF8, "application/json");
            Response = Client.PostAsync(SendDpCheckpointExecution, content).Result;
            if (Response.StatusCode == HttpStatusCode.OK)
            {
                DatesSite = await Response.Content.ReadAsStringAsync();
            }
            return typeof(T).FullName == "System.String"
                ? (T)Convert.ChangeType(DatesSite, typeof(T))
                : JsonConvert.DeserializeObject<T>(DatesSite, new JsonSerializerSettings()
                {
                    NullValueHandling = NullValueHandling.Ignore,
                    DateFormatString = "dd.MM.yyyy"
                });
        }

        /// <summary>
        /// Вложить файл на сервер
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="file"></param>
        /// <returns></returns> //Метод надо тестировать на живых данных
        public async Task<T> AddFileWebMultipart<T>(ModelFile file)
        {
            using (var multipartFormDataContent = new MultipartFormDataContent())
            { 
                multipartFormDataContent.Add(new ByteArrayContent(file.File), "File", file.NameFile) ;
                Response = Client.PostAsync(AddFileToServer, multipartFormDataContent).Result; 
                if (Response.StatusCode == HttpStatusCode.OK) 
                { 
                    DatesSite = await Response.Content.ReadAsStringAsync();
                }
            }
            return typeof(T).FullName == "System.String"
                ? (T)Convert.ChangeType(DatesSite, typeof(T))
                : JsonConvert.DeserializeObject<T>(DatesSite, new JsonSerializerSettings()
                {
                    NullValueHandling = NullValueHandling.Ignore,
                    DateFormatString = "dd.MM.yyyy"
                });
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
