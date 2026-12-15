using System.Net.Http.Json;
using DoñaTere.Core.DTOs;

namespace DonaTereApp.Services
{
    public class ClientesService
    {
        public async Task<List<ClienteDTO>> GetAll()
        {
            var respuesta = await Api.Http.GetAsync("Clientes");
            await Api.AsegurarExitoAsync(respuesta);
            return await respuesta.Content.ReadFromJsonAsync<List<ClienteDTO>>() ?? new();
        }

        public async Task Create(ClienteCreateDTO dto)
        {
            var respuesta = await Api.Http.PostAsJsonAsync("Clientes", dto);
            await Api.AsegurarExitoAsync(respuesta);
        }

        public async Task Delete(int id)
        {
            var respuesta = await Api.Http.DeleteAsync($"Clientes/{id}");
            await Api.AsegurarExitoAsync(respuesta);
        }

        public async Task SetActivo(int id, bool activo)
        {
            var respuesta = await Api.Http.PutAsJsonAsync($"Clientes/{id}/activo", activo);
            await Api.AsegurarExitoAsync(respuesta);
        }

        public async Task Update(int id, ClienteCreateDTO dto)
        {
            var respuesta = await Api.Http.PutAsJsonAsync($"Clientes/{id}", dto);
            await Api.AsegurarExitoAsync(respuesta);
        }
    }
}
