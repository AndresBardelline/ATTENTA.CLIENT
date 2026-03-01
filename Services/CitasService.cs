using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace ATTENTA.CLIENT
{
    public class CitasService
    {
        // URL base configurable
        public static string ApiBaseUrl = "http://localhost:5000/api/Citas"; // <-- cambiar si es otro puerto

        private readonly string baseUrl;

        public CitasService()
        {
            baseUrl = ApiBaseUrl;
        }

        public async Task<bool> CrearCita(Cita cita)
        {
            using (HttpClient client = new HttpClient())
            {
                var json = JsonConvert.SerializeObject(cita);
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
        }

        public async Task<bool> EliminarCita(int id)
        {
            using (HttpClient client = new HttpClient())
            {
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

        public async Task<List<Cita>> ObtenerCitas()
        {
            using (HttpClient client = new HttpClient())
            {
                try
                {
                    var response = await client.GetAsync(baseUrl);

                    if (!response.IsSuccessStatusCode)
                        return new List<Cita>();

                    var json = await response.Content.ReadAsStringAsync();
                    return JsonConvert.DeserializeObject<List<Cita>>(json)
                           ?? new List<Cita>();
                }
                catch (HttpRequestException ex)
                {
                    Console.WriteLine($"Error al conectar con la API: {ex.Message}");
                    return new List<Cita>();
                }
            }
        }

        public async Task<bool> ActualizarCita(Cita cita)
        {
            using (HttpClient client = new HttpClient())
            {
                var json = JsonConvert.SerializeObject(cita);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                try
                {
                    var response = await client.PutAsync($"{baseUrl}/{cita.Id}", content);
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
}