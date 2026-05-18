using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace Hms.MVC.Services;

/// <summary>
/// Handles all API communication for MVC.
/// Automatically attaches JWT token from session.
/// </summary>
public class ApiService : IApiService
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IHttpContextAccessor _httpContextAccessor;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = true
    };

    public ApiService(
        IHttpClientFactory httpClientFactory,
        IHttpContextAccessor httpContextAccessor)
    {
        _httpClientFactory = httpClientFactory;
        _httpContextAccessor = httpContextAccessor;
    }

    // =========================================================
    // Create HttpClient with JWT token
    // =========================================================
    private HttpClient CreateClient()
    {
        var client = _httpClientFactory.CreateClient("HmsApi");

        var token =
            _httpContextAccessor.HttpContext?
            .Session
            .GetString("JwtToken");

        if (!string.IsNullOrWhiteSpace(token))
        {
            client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);
        }

        return client;
    }

    // =========================================================
    // GET
    // =========================================================
    public async Task<T?> GetAsync<T>(string endpoint)
    {
        try
        {
            var client = CreateClient();

            var response =
                await client.GetAsync(
                    Uri.EscapeUriString(endpoint));

            if (!response.IsSuccessStatusCode)
            {
                var error =
                    await response.Content.ReadAsStringAsync();

                Console.WriteLine("=================================");
                Console.WriteLine("GET API ERROR");
                Console.WriteLine($"Endpoint : {endpoint}");
                Console.WriteLine($"Status   : {response.StatusCode}");
                Console.WriteLine($"Error    : {error}");
                Console.WriteLine("=================================");

                return default;
            }

            var json =
                await response.Content.ReadAsStringAsync();

            return JsonSerializer.Deserialize<T>(
                json,
                JsonOptions);
        }
        catch (Exception ex)
        {
            Console.WriteLine("=================================");
            Console.WriteLine("GET EXCEPTION");
            Console.WriteLine(ex.Message);
            Console.WriteLine("=================================");

            return default;
        }
    }

    // =========================================================
    // POST
    // =========================================================
    public async Task<T?> PostAsync<T>(
        string endpoint,
        object data)
    {
        try
        {
            var client = CreateClient();

            var content = new StringContent(
                JsonSerializer.Serialize(data, JsonOptions),
                Encoding.UTF8,
                "application/json");

            var response =
                await client.PostAsync(
                    Uri.EscapeUriString(endpoint),
                    content);

            if (!response.IsSuccessStatusCode)
            {
                var error =
                    await response.Content.ReadAsStringAsync();

                Console.WriteLine("=================================");
                Console.WriteLine("POST API ERROR");
                Console.WriteLine($"Endpoint : {endpoint}");
                Console.WriteLine($"Status   : {response.StatusCode}");
                Console.WriteLine($"Error    : {error}");
                Console.WriteLine("=================================");

                return default;
            }

            var json =
                await response.Content.ReadAsStringAsync();

            return JsonSerializer.Deserialize<T>(
                json,
                JsonOptions);
        }
        catch (Exception ex)
        {
            Console.WriteLine("=================================");
            Console.WriteLine("POST EXCEPTION");
            Console.WriteLine(ex.Message);
            Console.WriteLine("=================================");

            return default;
        }
    }

    // =========================================================
    // POST RAW RESPONSE
    // =========================================================
    public async Task<HttpResponseMessage> PostRawAsync(
        string endpoint,
        object data)
    {
        var client = CreateClient();

        var content = new StringContent(
            JsonSerializer.Serialize(data, JsonOptions),
            Encoding.UTF8,
            "application/json");

        return await client.PostAsync(
            Uri.EscapeUriString(endpoint),
            content);
    }

    // =========================================================
    // PUT
    // =========================================================
    public async Task<T?> PutAsync<T>(
        string endpoint,
        object data)
    {
        try
        {
            var client = CreateClient();

            var content = new StringContent(
                JsonSerializer.Serialize(data, JsonOptions),
                Encoding.UTF8,
                "application/json");

            var response =
                await client.PutAsync(
                    Uri.EscapeUriString(endpoint),
                    content);

            if (!response.IsSuccessStatusCode)
            {
                var error =
                    await response.Content.ReadAsStringAsync();

                Console.WriteLine("=================================");
                Console.WriteLine("PUT API ERROR");
                Console.WriteLine($"Endpoint : {endpoint}");
                Console.WriteLine($"Status   : {response.StatusCode}");
                Console.WriteLine($"Error    : {error}");
                Console.WriteLine("=================================");

                return default;
            }

            var json =
                await response.Content.ReadAsStringAsync();

            return JsonSerializer.Deserialize<T>(
                json,
                JsonOptions);
        }
        catch (Exception ex)
        {
            Console.WriteLine("=================================");
            Console.WriteLine("PUT EXCEPTION");
            Console.WriteLine(ex.Message);
            Console.WriteLine("=================================");

            return default;
        }
    }

    // =========================================================
    // PATCH
    // =========================================================
    public async Task<T?> PatchAsync<T>(
        string endpoint,
        object data)
    {
        try
        {
            var client = CreateClient();

            var content = new StringContent(
                JsonSerializer.Serialize(data, JsonOptions),
                Encoding.UTF8,
                "application/json");

            var request =
                new HttpRequestMessage(
                    HttpMethod.Patch,
                    Uri.EscapeUriString(endpoint))
                {
                    Content = content
                };

            var response =
                await client.SendAsync(request);

            if (!response.IsSuccessStatusCode)
            {
                var error =
                    await response.Content.ReadAsStringAsync();

                Console.WriteLine("=================================");
                Console.WriteLine("PATCH API ERROR");
                Console.WriteLine($"Endpoint : {endpoint}");
                Console.WriteLine($"Status   : {response.StatusCode}");
                Console.WriteLine($"Error    : {error}");
                Console.WriteLine("=================================");

                return default;
            }

            var json =
                await response.Content.ReadAsStringAsync();

            return JsonSerializer.Deserialize<T>(
                json,
                JsonOptions);
        }
        catch (Exception ex)
        {
            Console.WriteLine("=================================");
            Console.WriteLine("PATCH EXCEPTION");
            Console.WriteLine(ex.Message);
            Console.WriteLine("=================================");

            return default;
        }
    }

    // =========================================================
    // DELETE
    // =========================================================
    public async Task<bool> DeleteAsync(string endpoint)
    {
        try
        {
            var client = CreateClient();

            var response =
                await client.DeleteAsync(
                    Uri.EscapeUriString(endpoint));

            if (!response.IsSuccessStatusCode)
            {
                var error =
                    await response.Content.ReadAsStringAsync();

                Console.WriteLine("=================================");
                Console.WriteLine("DELETE API ERROR");
                Console.WriteLine($"Endpoint : {endpoint}");
                Console.WriteLine($"Status   : {response.StatusCode}");
                Console.WriteLine($"Error    : {error}");
                Console.WriteLine("=================================");
            }

            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            Console.WriteLine("=================================");
            Console.WriteLine("DELETE EXCEPTION");
            Console.WriteLine(ex.Message);
            Console.WriteLine("=================================");

            return false;
        }
    }
}