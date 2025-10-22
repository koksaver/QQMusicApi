using System.Text;
using System.Xml.Linq;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace QQMusicApi.Services;

public class RequestService
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly GlobalCookieService _globalCookieService;
    private readonly ILogger<RequestService> _logger;

    public RequestService(
        IHttpClientFactory httpClientFactory,
        GlobalCookieService globalCookieService,
        ILogger<RequestService> logger)
    {
        _httpClientFactory = httpClientFactory;
        _globalCookieService = globalCookieService;
        _logger = logger;
    }

    public async Task<T?> SendRequestAsync<T>(
        HttpContext httpContext,
        string url,
        HttpMethod? method = null,
        object? data = null,
        Dictionary<string, string>? headers = null,
        RequestOptions? options = null)
    {
        try
        {
            method ??= HttpMethod.Get;
            options ??= new RequestOptions();

            var client = _httpClientFactory.CreateClient();
            client.Timeout = TimeSpan.FromSeconds(30);

            var request = new HttpRequestMessage(method, url);

            // Handle query parameters for GET requests
            if (method == HttpMethod.Get && data != null)
            {
                var queryString = BuildQueryString(data);
                request.RequestUri = new Uri($"{url}?{queryString}");
            }
            // Handle body for POST requests
            else if (method == HttpMethod.Post && data != null)
            {
                var jsonContent = JsonConvert.SerializeObject(data);
                request.Content = new StringContent(jsonContent, Encoding.UTF8, "application/json");
            }

            // Add custom headers
            if (headers != null)
            {
                foreach (var header in headers)
                {
                    request.Headers.TryAddWithoutValidation(header.Key, header.Value);
                }
            }

            // Add cookies
            var cookieHeader = GetCookieHeader(httpContext, options);
            if (!string.IsNullOrEmpty(cookieHeader))
            {
                request.Headers.TryAddWithoutValidation("Cookie", cookieHeader);
            }

            var response = await client.SendAsync(request);

            if (options.GetResponse)
            {
                return (T)(object)response;
            }

            var responseContent = await response.Content.ReadAsStringAsync();

            if (options.DataType == "xml")
            {
                return HandleXml<T>(responseContent);
            }

            if (options.DataType == "raw")
            {
                return (T)(object)responseContent;
            }

            // Handle JSONP callback
            if (responseContent.Contains("callback(") || 
                responseContent.Contains("MusicJsonCallback(") || 
                responseContent.Contains("jsonCallback("))
            {
                responseContent = System.Text.RegularExpressions.Regex.Replace(
                    responseContent, 
                    @"callback\(|MusicJsonCallback\(|jsonCallback\(|\)$", 
                    "");
            }

            return JsonConvert.DeserializeObject<T>(responseContent);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Request failed: {Message}", ex.Message);
            throw;
        }
    }

    private string GetCookieHeader(HttpContext httpContext, RequestOptions options)
    {
        Dictionary<string, string> cookieDict;

        var ownCookie = httpContext.Request.Query["ownCookie"].FirstOrDefault() == "1" ||
                       httpContext.Request.HasFormContentType && 
                       httpContext.Request.Form["ownCookie"].FirstOrDefault() == "1";

        if (ownCookie)
        {
            cookieDict = httpContext.Request.Cookies.ToDictionary(c => c.Key, c => c.Value);
        }
        else
        {
            cookieDict = _globalCookieService.GetUserCookie();
        }

        if (options.CustomCookie && httpContext.Request.Headers.ContainsKey("Cookie"))
        {
            return httpContext.Request.Headers["Cookie"].ToString();
        }

        return string.Join("; ", cookieDict.Select(c => $"{c.Key}={Uri.EscapeDataString(c.Value)}"));
    }

    private string BuildQueryString(object data)
    {
        var json = JsonConvert.SerializeObject(data);
        var dict = JsonConvert.DeserializeObject<Dictionary<string, object>>(json);
        if (dict == null) return string.Empty;

        return string.Join("&", dict.Select(kvp => 
            $"{Uri.EscapeDataString(kvp.Key)}={Uri.EscapeDataString(kvp.Value?.ToString() ?? "")}"));
    }

    private T? HandleXml<T>(string xmlContent)
    {
        xmlContent = System.Text.RegularExpressions.Regex.Replace(xmlContent, @"(<!--)|(-->)", "");
        var doc = XDocument.Parse(xmlContent);
        var json = JsonConvert.SerializeXNode(doc);
        return JsonConvert.DeserializeObject<T>(json);
    }
}

public class RequestOptions
{
    public string? DataType { get; set; }
    public bool GetResponse { get; set; }
    public bool CustomCookie { get; set; }
}
