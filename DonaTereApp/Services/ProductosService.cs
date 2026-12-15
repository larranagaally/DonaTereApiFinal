using System.Net.Http.Json;
using DoñaTere.Core.DTOs;

namespace DonaTereApp.Services
{
    public class ProductosService
    {
        public async Task<List<ProductoDTO>> GetAll()
        {
            var respuesta = await Api.Http.GetAsync("Productos");
            await Api.AsegurarExitoAsync(respuesta);
            return await respuesta.Content.ReadFromJsonAsync<List<ProductoDTO>>() ?? new();
        }

        public async Task Create(ProductoCreateDTO dto)
        {
            var respuesta = await Api.Http.PostAsJsonAsync("Productos", dto);
            await Api.AsegurarExitoAsync(respuesta);
        }

        public async Task Update(int id, ProductoCreateDTO dto)
        {
            var respuesta = await Api.Http.PutAsJsonAsync($"Productos/{id}", dto);
            await Api.AsegurarExitoAsync(respuesta);
        }

        public async Task Delete(int id)
        {
            var respuesta = await Api.Http.DeleteAsync($"Productos/{id}");
            await Api.AsegurarExitoAsync(respuesta);
        }

        public async Task SetActivo(int id, bool activo)
        {
            var respuesta = await Api.Http.PutAsJsonAsync($"Productos/{id}/activo", activo);
            await Api.AsegurarExitoAsync(respuesta);
        }

        public async Task CambiarDisponibilidad(int id, bool disponible)
        {
            var respuesta = await Api.Http.PutAsJsonAsync($"Productos/{id}/disponibilidad",
                new ProductoDisponibilidadDTO { Disponible = disponible });
            await Api.AsegurarExitoAsync(respuesta);
        }
    }
}
