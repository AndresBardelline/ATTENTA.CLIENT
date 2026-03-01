using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace ATTENTA.CLIENT
{
    public class FacturasService
    {
        // URL base configurable
        public static string ApiBaseUrl = "http://localhost:5000/api/Facturas"; // <-- cambiar si es otro puerto

        private readonly string baseUrl;

        public FacturasService()
        {
            baseUrl = ApiBaseUrl;
        }

        public async Task<List<Factura>> ObtenerFacturas()
        {
            using HttpClient client = new HttpClient();
            try
            {
                var response = await client.GetAsync(baseUrl);

                if (!response.IsSuccessStatusCode)
                    return new List<Factura>();

                var json = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<List<Factura>>(json) ?? new List<Factura>();
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine($"Error al conectar con la API: {ex.Message}");
                return new List<Factura>();
            }
        }

        public async Task<bool> CrearFactura(Factura factura)
        {
            using HttpClient client = new HttpClient();
            var json = JsonConvert.SerializeObject(factura);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            try
            {
                var response = await client.PostAsync(baseUrl, content);
                return response.IsSuccessStatusCode;
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine($"Error al conectar con la API: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> ActualizarFactura(Factura factura)
        {
            using HttpClient client = new HttpClient();
            var json = JsonConvert.SerializeObject(factura);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            try
            {
                var response = await client.PutAsync($"{baseUrl}/{factura.Id}", content);
                return response.IsSuccessStatusCode;
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine($"Error al conectar con la API: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> EliminarFactura(int id)
        {
            using HttpClient client = new HttpClient();
            try
            {
                var response = await client.DeleteAsync($"{baseUrl}/{id}");
                return response.IsSuccessStatusCode;
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine($"Error al conectar con la API: {ex.Message}");
                return false;
            }
        }
    }
}