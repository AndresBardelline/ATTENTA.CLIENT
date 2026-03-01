using System;
using Newtonsoft.Json;

namespace ATTENTA.CLIENT
{
    public class Cita
    {
        public int Id { get; set; }

        [JsonProperty("nombres")]
        public string Nombres { get; set; } = string.Empty;

        [JsonProperty("cedula")]
        public string Cedula { get; set; } = string.Empty;

        [JsonProperty("tratamiento")]
        public string Tratamiento { get; set; } = string.Empty;

        [JsonProperty("fechaHora")]
        public DateTime FechaHora { get; set; }

        public override string ToString()
        {
            return $"{FechaHora:dd/MM/yyyy HH:mm} - {Nombres} - {Tratamiento}";
        }
    }
}