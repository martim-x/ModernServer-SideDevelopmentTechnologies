using System.Text.Json;

public static class WikiInfoCelebrity
{
    private static readonly HttpClient Client = CreateClient();

    private static HttpClient CreateClient()
    {
        var client = new HttpClient { Timeout = TimeSpan.FromSeconds(4) };
        client.DefaultRequestHeaders.UserAgent.ParseAdd("ASPA008_1-CelebrityDictionary/1.0");
        return client;
    }

    public static async Task<Dictionary<string, string>> GetReferences(string fullName)
    {
        var result = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        if (string.IsNullOrWhiteSpace(fullName))
            return result;

        var url =
            "https://en.wikipedia.org/w/api.php?action=opensearch&format=json&limit=8&search="
            + Uri.EscapeDataString(fullName);
        try
        {
            using var response = await Client.GetAsync(url);
            if (!response.IsSuccessStatusCode)
                return result;
            await using var stream = await response.Content.ReadAsStreamAsync();
            using var document = await JsonDocument.ParseAsync(stream);
            var root = document.RootElement;
            if (root.ValueKind != JsonValueKind.Array || root.GetArrayLength() < 4)
                return result;
            var titles = root[1].EnumerateArray().Select(item => item.GetString()).ToArray();
            var urls = root[3].EnumerateArray().Select(item => item.GetString()).ToArray();
            for (var index = 0; index < Math.Min(titles.Length, urls.Length); index++)
            {
                if (
                    !string.IsNullOrWhiteSpace(titles[index])
                    && Uri.TryCreate(urls[index], UriKind.Absolute, out var uri)
                )
                    result[titles[index]!] = uri.ToString();
            }
        }
        catch (Exception exception)
            when (exception is HttpRequestException or TaskCanceledException or JsonException)
        {
            // Внешний источник справочный: его недоступность не должна ломать просмотр локальных данных.
        }
        return result;
    }
}
