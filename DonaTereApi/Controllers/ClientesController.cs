using DoñaTere.Api.Validators;
using DoñaTere.Core.DTOs;
using DoñaTere.Core.Validators;
using DoñaTereApi.Entities;
using DoñaTereApi.Mappers;
using DoñaTereApi.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace DoñaTere.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ClientesController : ControllerBase
{
    private readonly Repository<Cliente> repository;
    private readonly NewClienteValidator validator;

    public ClientesController(Repository<Cliente> repository, NewClienteValidator validator)
    {
        this.repository = repository;
        this.validator = validator;
    }

    [HttpGet]
    public IActionResult GetAll()
    {
        var clientes = repository.GetAll().Where(c => c.Activo).Select(ClienteMapper.ToDto).ToList();
        return Ok(clientes);
    }

    [HttpPost]
    public IActionResult Post(ClienteCreateDTO dto)
    {
        var validationResult = validator.IsValid(dto);
        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Error);
        }

        var cliente = new Cliente { Nombre = dto.Nombre, Telefono = dto.Telefono };
        repository.Add(cliente);
        return Ok(ClienteMapper.ToDto(cliente));
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var cliente = repository.GetById(id);
        if (cliente == null)
        {
            return NotFound();
        }

        if (repository.Context.Pedido.Any(p => p.IdCliente == id))
        {
            return BadRequest(new List<string> { "No se puede eliminar un cliente que ya ha hecho pedidos. Inactívelo en su lugar." });
        }

        repository.Delete(cliente);
        return NoContent();
    }

    [HttpPut("{id}/activo")]
    public IActionResult CambiarActivo(int id, [FromBody] bool activo)
    {
        var cliente = repository.GetById(id);
        if (cliente == null)
        {
            return NotFound();
        }

        // Baja lógica: el cliente y su historial se conservan.
        cliente.Activo = activo;
        repository.Update(cliente);
        return NoContent();
    }

    [HttpPut("{id}")]
    public IActionResult Put(int id, ClienteCreateDTO dto)
    {
        var cliente = repository.GetById(id);
        if (cliente == null)
        {
            return NotFound();
        }

        var validationResult = new ClienteCreateValidator().IsValid(dto);
        if (repository.GetAll().Any(x => x.Activo && x.Id != id && x.Telefono == dto.Telefono))
        {
            validationResult.Error.Add("Ya existe un cliente registrado con este número de teléfono.");
        }

        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Error);
        }

        cliente.Nombre = dto.Nombre;
        cliente.Telefono = dto.Telefono;
        repository.Update(cliente);
        return Ok(ClienteMapper.ToDto(cliente));
    }
}
