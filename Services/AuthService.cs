using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace ATTENTA.CLIENT.Services
{
    public class AuthService
    {
        private readonly HttpClient _httpClient;

        // URL de la API configurable
        public static string ApiBaseUrl = "http://localhost:5000/"; // <-- puerto configurable según .env

        public AuthService()
        {
            _httpClient = new HttpClient();
            _httpClient.BaseAddress = new Uri(ApiBaseUrl);
        }

        public async Task<bool> Login(string username, string password)
        {
            var loginData = new
            {
                username = username,
                password = password
            };

            var json = JsonSerializer.Serialize(loginData);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            try
            {
                var response = await _httpClient.PostAsync("api/Auth/login", content);
                return response.IsSuccessStatusCode;
            }
            catch (HttpRequestException ex)
            {
                // Manejar error de conexión (API no levantada)
                Console.WriteLine($"Error al conectar con la API: {ex.Message}");
                return false;
            }
        }
    }
}