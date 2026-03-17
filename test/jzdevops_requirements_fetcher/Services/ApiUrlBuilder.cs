namespace JzDevOpsRequirements.Services;

internal static class ApiUrlBuilder
{
    public static string Combine(string baseUrl, string endpoint)
    {
        var normalizedBaseUrl = (baseUrl ?? string.Empty).Trim().TrimEnd('/');
        var normalizedEndpoint = NormalizeEndpoint(endpoint);

        if (string.IsNullOrWhiteSpace(normalizedBaseUrl))
        {
            return normalizedEndpoint;
        }

        var baseUri = new Uri(AppendSlash(normalizedBaseUrl), UriKind.Absolute);
        var basePathSegments = baseUri.AbsolutePath
            .Split('/', StringSplitOptions.RemoveEmptyEntries);
        var endpointSegments = normalizedEndpoint
            .Split('/', StringSplitOptions.RemoveEmptyEntries);

        if (basePathSegments.Length > 0 && endpointSegments.Length > 0 &&
            string.Equals(basePathSegments[^1], endpointSegments[0], StringComparison.OrdinalIgnoreCase))
        {
            endpointSegments = endpointSegments.Skip(1).ToArray();
        }

        var combinedPath = string.Join('/', basePathSegments.Concat(endpointSegments));
        var builder = new UriBuilder(baseUri)
        {
            Path = combinedPath
        };

        return builder.Uri.ToString().TrimEnd('/');
    }

    private static string NormalizeEndpoint(string endpoint)
    {
        if (string.IsNullOrWhiteSpace(endpoint))
        {
            return string.Empty;
        }

        return endpoint.Trim();
    }

    private static string AppendSlash(string value)
    {
        return value.EndsWith('/') ? value : value + "/";
    }
}
