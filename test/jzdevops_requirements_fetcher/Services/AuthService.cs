using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using JzDevOpsRequirements.Models;

namespace JzDevOpsRequirements.Services;

public class AuthService
{
    private readonly HttpClient _httpClient;
    private readonly string _baseUrl;
    private readonly string _loginEndpoint;
    private readonly string _loggedUserInfoEndpoint;
    private bool _isAuthenticated;
    private string? _token;

    public AuthService(
        HttpClient httpClient,
        string baseUrl,
        string loginEndpoint,
        string loggedUserInfoEndpoint,
        string encryptKeyEndpoint)
    {
        _httpClient = httpClient;
        _baseUrl = baseUrl.TrimEnd('/');
        _loginEndpoint = loginEndpoint;
        _loggedUserInfoEndpoint = loggedUserInfoEndpoint;
    }

    public bool IsAuthenticated => _isAuthenticated || !string.IsNullOrWhiteSpace(_token);

    public string? Token => _token;

    public async Task<bool> LoginAsync(string userName, string password, CancellationToken cancellationToken = default)
    {
        try
        {
            var loggedUserInfo = await PostFormAsync<LoggedUserInfoResponse>(
                _loggedUserInfoEndpoint,
                new Dictionary<string, string>
                {
                    ["loginName"] = userName
                },
                _baseUrl,
                cancellationToken);

            var targetBaseUrl = ResolveNodeBaseUrl(loggedUserInfo?.Data);
            var encryptedPassword = EncryptPasswordForAjaxLogin(password, userName);

            var apiResponse = await PostFormAsync<AjaxLoginResponse>(
                _loginEndpoint,
                new Dictionary<string, string>
                {
                    ["loginName"] = userName,
                    ["loginPassword"] = encryptedPassword,
                    ["randomCode"] = string.Empty
                },
                targetBaseUrl,
                cancellationToken);

            if (apiResponse?.IsSuccess != true || apiResponse.Data?.LoginSuccess != true)
            {
                Console.WriteLine($"登录失败: {apiResponse?.Data?.MessageData ?? apiResponse?.Message ?? "未返回成功状态"}");
                return false;
            }

            _isAuthenticated = true;
            Console.WriteLine($"登录成功: {userName}");
            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"登录异常: {ex.Message}");
            return false;
        }
    }

    public void SetToken(string token)
    {
        _token = token;
        _isAuthenticated = true;
        _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
    }

    public void Logout()
    {
        _token = null;
        _isAuthenticated = false;
        _httpClient.DefaultRequestHeaders.Authorization = null;
    }

    private async Task<ApiResponse<T>?> PostFormAsync<T>(
        string endpoint,
        IDictionary<string, string> requestBody,
        string baseUrl,
        CancellationToken cancellationToken)
    {
        var requestUrl = ApiUrlBuilder.Combine(baseUrl, endpoint);
        using var content = new FormUrlEncodedContent(requestBody);
        using var response = await _httpClient.PostAsync(requestUrl, content, cancellationToken);
        var responseText = await response.Content.ReadAsStringAsync(cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            Console.WriteLine($"接口调用失败: {(int)response.StatusCode} {response.ReasonPhrase}");
        }

        return ApiResponseReader.Deserialize<ApiResponse<T>>(response, responseText, requestUrl);
    }

    private string ResolveNodeBaseUrl(LoggedUserInfoResponse? loggedUserInfo)
    {
        if (!string.IsNullOrWhiteSpace(loggedUserInfo?.NodeMark) &&
            !string.IsNullOrWhiteSpace(loggedUserInfo.SystemAddress))
        {
            return loggedUserInfo.SystemAddress.TrimEnd('/');
        }

        return _baseUrl;
    }

    private static string EncryptPasswordForAjaxLogin(string plainText, string userName)
    {
        try
        {
            var key = userName;
            while (key.Length < 8)
            {
                key += '0';
            }

            if (key.Length > 8)
            {
                key = key[..8];
            }

            using var des = DES.Create();
            des.Mode = CipherMode.ECB;
            des.Padding = PaddingMode.PKCS7;
            des.Key = Encoding.UTF8.GetBytes(key);

            var inputBytes = Encoding.UTF8.GetBytes(plainText);
            using var transform = des.CreateEncryptor();
            var encryptedBytes = transform.TransformFinalBlock(inputBytes, 0, inputBytes.Length);
            return Convert.ToBase64String(encryptedBytes);
        }
        catch
        {
            return plainText;
        }
    }
}
