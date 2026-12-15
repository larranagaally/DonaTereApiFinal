using System.Net.Http.Json;
using DoñaTere.Core.DTOs;

namespace DonaTereApp.Services
{
    public class CategoriasService
    {
        public async Task<List<CategoriaDTO>> GetAll()
        {
            var respuesta = await Api.Http.GetAsync("Categorias");
            await Api.AsegurarExitoAsync(respuesta);
            return await respuesta.Content.ReadFromJsonAsync<List<CategoriaDTO>>() ?? new();
        }

        public async Task Create(CategoriaCreateDTO dto)
        {
            var respuesta = await Api.Http.PostAsJsonAsync("Categorias", dto);
            await Api.AsegurarExitoAsync(respuesta);
        }

        public async Task Delete(int id)
        {
            var respuesta = await Api.Http.DeleteAsync($"Categorias/{id}");
            await Api.AsegurarExitoAsync(respuesta);
        }

        public async Task SetActivo(int id, bool activo)
        {
            var respuesta = await Api.Http.PutAsJsonAsync($"Categorias/{id}/activo", activo);
            await Api.AsegurarExitoAsync(respuesta);
        }

        public async Task Update(int id, CategoriaCreateDTO dto)
        {
            var respuesta = await Api.Http.PutAsJsonAsync($"Categorias/{id}", dto);
            await Api.AsegurarExitoAsync(respuesta);
        }
    }
}
