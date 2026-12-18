using System.Text.Json;
using System.Text.Json.Nodes;

var baseUrl = args.FirstOrDefault() ?? "http://localhost:5087";
using var client = new HttpClient { BaseAddress = new Uri(baseUrl.TrimEnd('/') + "/") };

// Пп. 22–24: вместо проверки только статуса сверяем также x, y и сообщение fallback.
int checks = 0;
int failures = 0;

await Check(HttpMethod.Get, "A/3", 3);
await Check(HttpMethod.Get, "A/-3", -3);
await Check(HttpMethod.Get, "A/118");
await Check(HttpMethod.Post, "A/5", 5);
await Check(HttpMethod.Post, "A/0", 0);
await Check(HttpMethod.Post, "A/-5");
await Check(HttpMethod.Post, "A/118");
await Check(HttpMethod.Put, "A/2/3", 2, 3);
await Check(HttpMethod.Put, "A/0/3");
await Check(HttpMethod.Put, "A/25/-3");
await Check(HttpMethod.Put, "A/0/-3");
await Check(HttpMethod.Delete, "A/1-99", 1, 99);
await Check(HttpMethod.Delete, "A/99-1", 99, 1);
await Check(HttpMethod.Delete, "A/1-100", 1, 100);
await Check(HttpMethod.Delete, "A/-1-25");
await Check(HttpMethod.Delete, "A/-1--25");
await Check(HttpMethod.Delete, "A/25-101");

await Check(HttpMethod.Get, "B/2.5", 2.5f);
await Check(HttpMethod.Get, "B/2", 2f);
await Check(HttpMethod.Get, "B/2X");
await Check(HttpMethod.Post, "B/2.5/3.2", 2.5f, 3.2f);
await Check(HttpMethod.Delete, "B/2.5-3.2", 2.5f, 3.2f);
await Check(HttpMethod.Delete, "B/-2.5--3.2", -2.5f, -3.2f);
await Check(HttpMethod.Delete, "B/1e-2-2e-2", 0.01f, 0.02f);
await Check(HttpMethod.Delete, "B/1--bad");

await Check(HttpMethod.Get, "C/2.5", emptyNotFound: true);
await Check(HttpMethod.Get, "C/true", true);
await Check(HttpMethod.Post, "C/true,false", true, false);
await Check(HttpMethod.Delete, "C/true,false");

await Check(HttpMethod.Get, "D/2025-02-25", new DateTime(2025, 2, 25));
await Check(HttpMethod.Get, "D/2025-02-29");
await Check(HttpMethod.Get, "D/2024-02-29", new DateTime(2024, 2, 29));
await Check(HttpMethod.Get, "D/2025-02-25T19:25", new DateTime(2025, 2, 25, 19, 25, 0));
await Check(
    HttpMethod.Post,
    "D/2025-02-25|2025-03-25",
    new DateTime(2025, 2, 25),
    new DateTime(2025, 3, 25)
);
await Check(HttpMethod.Put, "D/2025-02-25T19:25");

await Check(HttpMethod.Get, "E/12-bis", "bis");
await Check(HttpMethod.Get, "E/11-bis");
await Check(HttpMethod.Get, "E/12-777", "777");
await Check(HttpMethod.Get, "E/12-");
await Check(HttpMethod.Put, "E/abcd", "abcd");
await Check(HttpMethod.Put, "E/abcd123");
await Check(HttpMethod.Put, "E/a");
await Check(HttpMethod.Put, "E/123456");
await Check(HttpMethod.Put, "E/aabbccddeeffgghh");

await Check(HttpMethod.Put, "F/smu@belstu.by", "smu@belstu.by");
await Check(HttpMethod.Put, "F/xxx@yyyy.by", "xxx@yyyy.by");
await Check(HttpMethod.Put, "F/xxx@yyyy.ru", emptyNotFound: true);
await Check(HttpMethod.Put, "F/xxxyyyy.by", emptyNotFound: true);
await Check(HttpMethod.Put, "F/xxx@yyyy");
await Check(HttpMethod.Get, "F/smu@belstu.by", emptyNotFound: true); // Метод в таблице п. 18 — PUT.

Console.WriteLine($"{checks - failures}/{checks} checks passed");
return failures == 0 ? 0 : 1;

async Task Check(
    HttpMethod method,
    string path,
    object? expectedX = null,
    object? expectedY = null,
    bool emptyNotFound = false
)
{
    checks++;
    using var request = new HttpRequestMessage(method, path);
    using var response = await client.SendAsync(request);
    int status = (int)response.StatusCode;
    string body = await response.Content.ReadAsStringAsync();

    int expectedStatus = expectedX == null ? 404 : 200;
    bool passed = status == expectedStatus;
    if (emptyNotFound)
    {
        // MapFallback пропускает пути, похожие на имена файлов.
        passed &= body.Length == 0;
    }
    else
    {
        try
        {
            var answer = JsonNode.Parse(body) as JsonObject;
            passed &=
                answer != null
                && JsonNode.DeepEquals(answer["x"], JsonSerializer.SerializeToNode(expectedX))
                && JsonNode.DeepEquals(answer["y"], JsonSerializer.SerializeToNode(expectedY));
            if (expectedStatus == 200)
                passed &= JsonNode.DeepEquals(answer?["path"], JsonValue.Create($"/{path}"));
            else
                passed &= JsonNode.DeepEquals(
                    answer?["message"],
                    JsonValue.Create($"path /{path} not supported")
                );
        }
        catch (JsonException)
        {
            passed = false;
        }
    }

    if (!passed)
        failures++;

    Console.WriteLine($"{(passed ? "OK" : "FAIL")} {method} /{path}, status = {status}");
    if (!passed)
        Console.WriteLine($"Expected status: {expectedStatus}; actual body: {body}");
}
