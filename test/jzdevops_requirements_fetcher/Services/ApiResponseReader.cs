using Newtonsoft.Json;

namespace JzDevOpsRequirements.Services;

internal static class ApiResponseReader
{
    public static T? Deserialize<T>(HttpResponseMessage response, string responseText, string requestUrl)
    {
        if (string.IsNullOrWhiteSpace(responseText))
        {
            return default;
        }

        if (!LooksLikeJson(responseText))
        {
            throw new InvalidOperationException(BuildNonJsonErrorMessage(response, responseText, requestUrl));
        }

        try
        {
            return JsonConvert.DeserializeObject<T>(responseText);
        }
        catch (JsonException ex)
        {
            throw new InvalidOperationException(BuildInvalidJsonErrorMessage(response, responseText, requestUrl), ex);
        }
    }

    private static bool LooksLikeJson(string value)
    {
        var trimmed = value.TrimStart();
        return trimmed.StartsWith('{') || trimmed.StartsWith('[');
    }

    private static string BuildNonJsonErrorMessage(HttpResponseMessage response, string responseText, string requestUrl)
    {
        var trimmed = responseText.TrimStart();
        var preview = ToSingleLinePreview(responseText);
        var contentType = response.Content.Headers.ContentType?.MediaType ?? "(unknown)";

        if (trimmed.StartsWith('<'))
        {
            return $"接口返回了 HTML 而不是 JSON。URL={requestUrl}，HTTP={(int)response.StatusCode} {response.ReasonPhrase}，Content-Type={contentType}，正文片段={preview}。通常表示 BaseUrl 配置错误、HTTP/HTTPS 不匹配、被网关重定向到了登录页，或接口地址不正确。";
        }

        return $"接口返回了非 JSON 内容。URL={requestUrl}，HTTP={(int)response.StatusCode} {response.ReasonPhrase}，Content-Type={contentType}，正文片段={preview}";
    }

    private static string BuildInvalidJsonErrorMessage(HttpResponseMessage response, string responseText, string requestUrl)
    {
        var preview = ToSingleLinePreview(responseText);
        var contentType = response.Content.Headers.ContentType?.MediaType ?? "(unknown)";
        return $"接口返回内容无法解析为预期 JSON。URL={requestUrl}，HTTP={(int)response.StatusCode} {response.ReasonPhrase}，Content-Type={contentType}，正文片段={preview}";
    }

    private static string ToSingleLinePreview(string value)
    {
        const int maxLength = 200;
        var compact = value
            .Replace("\r", " ")
            .Replace("\n", " ")
            .Trim();

        if (compact.Length <= maxLength)
        {
            return compact;
        }

        return compact[..maxLength] + "...";
    }
}
