using System.Net.Http.Json;
using System.Text.Json;

var baseUrl = args.FirstOrDefault() ?? "http://localhost:5053";
using var client = new HttpClient { BaseAddress = new Uri(baseUrl.TrimEnd('/') + "/") };

// Пп. 22–24: вместо проверки только статуса сверяем также x, y и сообщение fallback.
int checks = 0;
int failures = 0;

await Check<int?>(HttpMethod.Get, "A/3", 3);
await Check<int?>(HttpMethod.Get, "A/-3", -3);
await Check<int?>(HttpMethod.Get, "A/118");
await Check<int?>(HttpMethod.Post, "A/5", 5);
await Check<int?>(HttpMethod.Post, "A/0", 0);
await Check<int?>(HttpMethod.Post, "A/-5");
await Check<int?>(HttpMethod.Post, "A/118");
await Check<int?>(HttpMethod.Put, "A/2/3", 2, 3);
await Check<int?>(HttpMethod.Put, "A/0/3");
await Check<int?>(HttpMethod.Put, "A/25/-3");
await Check<int?>(HttpMethod.Put, "A/0/-3");
await Check<int?>(HttpMethod.Delete, "A/1-99", 1, 99);
await Check<int?>(HttpMethod.Delete, "A/99-1", 99, 1);
await Check<int?>(HttpMethod.Delete, "A/1-100", 1, 100);
await Check<int?>(HttpMethod.Delete, "A/-1-25");
await Check<int?>(HttpMethod.Delete, "A/-1--25");
await Check<int?>(HttpMethod.Delete, "A/25-101");

await Check<float?>(HttpMethod.Get, "B/2.5", 2.5f);
await Check<float?>(HttpMethod.Get, "B/2", 2f);
await Check<float?>(HttpMethod.Get, "B/2X");
await Check<float?>(HttpMethod.Post, "B/2.5/3.2", 2.5f, 3.2f);
await Check<float?>(HttpMethod.Delete, "B/2.5-3.2", 2.5f, 3.2f);
await Check<float?>(HttpMethod.Delete, "B/-2.5--3.2", -2.5f, -3.2f);
await Check<float?>(HttpMethod.Delete, "B/1e-2-2e-2", 0.01f, 0.02f);

await Check<bool?>(HttpMethod.Get, "C/2.5", emptyNotFound: true);
await Check<bool?>(HttpMethod.Get, "C/true", true);
await Check<bool?>(HttpMethod.Post, "C/true,false", true, false);
await Check<bool?>(HttpMethod.Delete, "C/true,false");

await Check<DateTime?>(HttpMethod.Get, "D/2025-02-25", new DateTime(2025, 2, 25));
await Check<DateTime?>(HttpMethod.Get, "D/2025-02-29");
await Check<DateTime?>(HttpMethod.Get, "D/2024-02-29", new DateTime(2024, 2, 29));
await Check<DateTime?>(HttpMethod.Get, "D/2025-02-25T19:25", new DateTime(2025, 2, 25, 19, 25, 0));
await Check<DateTime?>(HttpMethod.Post, "D/2025-02-25|2025-03-25", new DateTime(2025, 2, 25), new DateTime(2025, 3, 25));
await Check<DateTime?>(HttpMethod.Put, "D/2025-02-25T19:25");

await Check<string?>(HttpMethod.Get, "E/12-bis", "bis");
await Check<string?>(HttpMethod.Get, "E/11-bis");
await Check<string?>(HttpMethod.Get, "E/12-777", "777");
await Check<string?>(HttpMethod.Get, "E/12-");
await Check<string?>(HttpMethod.Put, "E/abcd", "abcd");
await Check<string?>(HttpMethod.Put, "E/abcd123");
await Check<string?>(HttpMethod.Put, "E/a");
await Check<string?>(HttpMethod.Put, "E/123456");
await Check<string?>(HttpMethod.Put, "E/aabbccddeeffgghh");

await Check<string?>(HttpMethod.Put, "F/smu@belstu.by", "smu@belstu.by");
await Check<string?>(HttpMethod.Put, "F/xxx@yyyy.by", "xxx@yyyy.by");
await Check<string?>(HttpMethod.Put, "F/xxx@yyyy.ru", emptyNotFound: true);
await Check<string?>(HttpMethod.Put, "F/xxxyyyy.by", emptyNotFound: true);
await Check<string?>(HttpMethod.Put, "F/xxx@yyyy");
await Check<string?>(HttpMethod.Get, "F/smu@belstu.by", emptyNotFound: true); // Метод в таблице п. 18 — PUT.

Console.WriteLine($"{checks - failures}/{checks} checks passed");
return failures == 0 ? 0 : 1;

async Task Check<T>(HttpMethod method, string path, T? expectedX = default, T? expectedY = default, bool emptyNotFound = false)
{
    checks++;
    using var request = new HttpRequestMessage(method, path);
    using var response = await client.SendAsync(request);
    int status = (int)response.StatusCode;
    // MapFallback по умолчанию не обрабатывает пути, похожие на имена файлов.
    if (emptyNotFound)
    {
        bool empty = status == 404 && (await response.Content.ReadAsStringAsync()).Length == 0;
        if (!empty) failures++;
        Console.WriteLine($"{(empty ? "OK" : "FAIL")} {method} /{path}, status = {status}; expected empty 404");
        return;
    }

    int expectedStatus = expectedX is null ? 404 : 200;
    var comparer = EqualityComparer<T?>.Default;
    Answer<T> answer;
    try
    {
        answer = await response.Content.ReadFromJsonAsync<Answer<T>>()
            ?? throw new JsonException("В ответе нет объекта JSON.");
    }
    catch (JsonException ex)
    {
        failures++;
        Console.WriteLine($"FAIL {method} /{path}, status = {status}: {ex.Message}");
        return;
    }

    bool passed = status == expectedStatus
        && comparer.Equals(answer.X, expectedX)
        && comparer.Equals(answer.Y, expectedY)
        && (expectedStatus == 200 ? answer.Path == $"/{path}" : answer.Message == $"path /{path} not supported");

    if (!passed) failures++;
    Console.WriteLine($"{(passed ? "OK" : "FAIL")} {method} /{path}, status = {status}, x = {answer.X}, y = {answer.Y}, m = {answer.Message}");
}

sealed record Answer<T>(string? Path, T? X, T? Y, string? Message);
