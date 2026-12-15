using System.Net.Http.Json;
using DoñaTere.Core.DTOs;

namespace DonaTereApp.Services
{
    public class PedidosService
    {
        public async Task<List<PedidoDTO>> GetAll()
        {
            var respuesta = await Api.Http.GetAsync("Pedidos");
            await Api.AsegurarExitoAsync(respuesta);
            return await respuesta.Content.ReadFromJsonAsync<List<PedidoDTO>>() ?? new();
        }

        public async Task Create(PedidoCreateDTO dto)
        {
            var respuesta = await Api.Http.PostAsJsonAsync("Pedidos", dto);
            await Api.AsegurarExitoAsync(respuesta);
        }

        public async Task Update(int id, PedidoCreateDTO dto)
        {
            var respuesta = await Api.Http.PutAsJsonAsync($"Pedidos/{id}", dto);
            await Api.AsegurarExitoAsync(respuesta);
        }

        public async Task UpdateEstado(int id, string estado)
        {
            var respuesta = await Api.Http.PutAsJsonAsync($"Pedidos/{id}/estado",
                new PedidoEstadoDTO { Estado = estado });
            await Api.AsegurarExitoAsync(respuesta);
        }

        public async Task UpdatePago(int id, bool pagado)
        {
            var respuesta = await Api.Http.PutAsJsonAsync($"Pedidos/{id}/pago",
                new PedidoPagoDTO { Pagado = pagado });
            await Api.AsegurarExitoAsync(respuesta);
        }

        public async Task<List<ReportePedidoPendienteDTO>> GetPendientes(DateTime fecha)
        {
            var respuesta = await Api.Http.GetAsync($"Reportes/pedidos-pendientes?fecha={fecha:yyyy-MM-dd}");
            await Api.AsegurarExitoAsync(respuesta);
            return await respuesta.Content.ReadFromJsonAsync<List<ReportePedidoPendienteDTO>>() ?? new();
        }

        public async Task<List<ReporteProductoMasPedidoDTO>> GetProductosMasPedidos()
        {
            var respuesta = await Api.Http.GetAsync("Reportes/productos-mas-pedidos");
            await Api.AsegurarExitoAsync(respuesta);
            return await respuesta.Content.ReadFromJsonAsync<List<ReporteProductoMasPedidoDTO>>() ?? new();
        }

        public async Task<ReporteVentasMesDTO?> GetVentasMes(int anio, int mes)
        {
            var respuesta = await Api.Http.GetAsync($"Reportes/ventas-mes?anio={anio}&mes={mes}");
            await Api.AsegurarExitoAsync(respuesta);
            return await respuesta.Content.ReadFromJsonAsync<ReporteVentasMesDTO>();
        }
    }
}
