using System.Text.Json;

namespace DonaTereApp.Services
{
    public static class Api
    {
        public const string BaseUrl = "https://s59zkp8h-7120.usw3.devtunnels.ms/api/";

        public static readonly HttpClient Http = CrearCliente();

        private static HttpClient CrearCliente()
        {
            var cliente = new HttpClient { BaseAddress = new Uri(BaseUrl) };
            return cliente;
        }

        public static async Task AsegurarExitoAsync(HttpResponseMessage respuesta)
        {
            if (respuesta.IsSuccessStatusCode)
            {
                return;
            }

            var cuerpo = await respuesta.Content.ReadAsStringAsync();

            List<string>? errores = null;
            try
            {
                errores = JsonSerializer.Deserialize<List<string>>(cuerpo);
            }
            catch (JsonException)
            {
            }

            if (errores is { Count: > 0 })
            {
                throw new Exception(string.Join("\n", errores));
            }

            throw new Exception(string.IsNullOrWhiteSpace(cuerpo)
                ? $"Error {(int)respuesta.StatusCode}"
                : cuerpo);
        }
    }
}
