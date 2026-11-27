using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using var client = new HttpClient { Timeout = TimeSpan.FromMinutes(2) };
var payload = new
{
    model = "qwen3.5:4b",
    stream = false,
    messages = new[] { new { role = "user", content = "Explain C# records in two sentences." } }
};
try
{
    using var response = await client.PostAsJsonAsync("http://localhost:11434/api/chat", payload);
    response.EnsureSuccessStatusCode();
    using var result = await response.Content.ReadFromJsonAsync<JsonDocument>();
    Console.WriteLine(result?.RootElement.GetProperty("message").GetProperty("content").GetString());
}
catch (Exception error)
{
    Console.WriteLine("Check Ollama and the model: " + error.Message);
}

