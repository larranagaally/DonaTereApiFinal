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
public class CategoriasController : ControllerBase
{
    private readonly Repository<Categorias> repository;
    private readonly NewCategoriaValidator validator;

    public CategoriasController(Repository<Categorias> repository, NewCategoriaValidator validator)
    {
        this.repository = repository;
        this.validator = validator;
    }

    [HttpGet]
    public IActionResult GetAll()
    {
        var categorias = repository.GetAll().Where(c => c.Activo).Select(CategoriaMapper.ToDto).ToList();
        return Ok(categorias);
    }

    [HttpPost]
    public IActionResult Post(CategoriaCreateDTO dto)
    {
        var validationResult = validator.IsValid(dto);
        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Error);
        }

        var categoria = new Categorias { Nombre = dto.Nombre };
        repository.Add(categoria);
        return Ok(CategoriaMapper.ToDto(categoria));
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var categoria = repository.GetById(id);
        if (categoria == null)
        {
            return NotFound();
        }

        if (repository.Context.Pedidodetalles.Any(d => d.IdProductoNavigation.IdCategoria == id))
        {
            return BadRequest(new List<string> { "No se puede eliminar una categoría cuyos productos ya fueron pedidos. Inactívela en su lugar." });
        }

  
        var productos = repository.Context.Producto.Where(p => p.IdCategoria == id).ToList();
        repository.Context.Producto.RemoveRange(productos);
        repository.Delete(categoria);
        return NoContent();
    }

    [HttpPut("{id}/activo")]
    public IActionResult CambiarActivo(int id, [FromBody] bool activo)
    {
        var categoria = repository.GetById(id);
        if (categoria == null)
        {
            return NotFound();
        }

        if (!activo && repository.Context.Producto.Any(p => p.IdCategoria == id && p.Activo))
        {
            return BadRequest(new List<string> { "No se puede inactivar una categoría con productos activos." });
        }

      
        categoria.Activo = activo;
        repository.Update(categoria);
        return NoContent();
    }

    [HttpPut("{id}")]
    public IActionResult Put(int id, CategoriaCreateDTO dto)
    {
        var categoria = repository.GetById(id);
        if (categoria == null)
        {
            return NotFound();
        }

        var validationResult = new CategoriaCreateValidator().IsValid(dto);
        if (repository.GetAll().Any(x => x.Id != id && x.Nombre.ToLower() == dto.Nombre.ToLower()))
        {
            validationResult.Error.Add("Ya existe una categoría con el mismo nombre.");
        }

        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Error);
        }

        categoria.Nombre = dto.Nombre;
        repository.Update(categoria);
        return Ok(CategoriaMapper.ToDto(categoria));
    }
}
