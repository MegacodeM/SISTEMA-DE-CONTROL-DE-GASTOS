using AutoMapper;
using ControlGastos.Domain.Entities;
using ControlGastos.Domain.Interfaces;
using ControlGastos.Web.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using X.PagedList.Extensions;

namespace ControlGastos.Web.Controllers;

[Authorize]
public class CategoriasController : Controller
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public CategoriasController(IUnitOfWork uow, IMapper mapper)
    {
        _uow = uow;
        _mapper = mapper;
    }

    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    public async Task<IActionResult> Index(string? buscar, int pagina = 1)
    {
        var categorias = await _uow.Categorias.FindAsync(c => c.UsuarioId == UserId);

        if (!string.IsNullOrWhiteSpace(buscar))
            categorias = categorias.Where(c => c.Nombre.Contains(buscar, StringComparison.OrdinalIgnoreCase));

        var dtos = _mapper.Map<IEnumerable<CategoriaDto>>(categorias.OrderBy(c => c.Nombre));
        var paginado = dtos.ToPagedList(pagina, 8);

        ViewBag.Buscar = buscar;
        return View(paginado);
    }

    public IActionResult Create() => View(new CategoriaDto());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CategoriaDto dto)
    {
        if (!ModelState.IsValid) return View(dto);

        var entidad = _mapper.Map<Categoria>(dto);
        entidad.UsuarioId = UserId;
        await _uow.Categorias.AddAsync(entidad);
        await _uow.CommitAsync();

        TempData["Exito"] = $"Categoría <strong>{dto.Nombre}</strong> creada correctamente.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var cat = await _uow.Categorias.GetByIdAsync(id);
        if (cat == null || cat.UsuarioId != UserId) return NotFound();
        return View(_mapper.Map<CategoriaDto>(cat));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(CategoriaDto dto)
    {
        if (!ModelState.IsValid) return View(dto);

        var cat = await _uow.Categorias.GetByIdAsync(dto.Id);
        if (cat == null || cat.UsuarioId != UserId) return NotFound();

        _mapper.Map(dto, cat);
        _uow.Categorias.Update(cat);
        await _uow.CommitAsync();

        TempData["Exito"] = $"Categoría <strong>{dto.Nombre}</strong> actualizada correctamente.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var cat = await _uow.Categorias.GetByIdAsync(id);
        if (cat == null || cat.UsuarioId != UserId) return NotFound();

        _uow.Categorias.Remove(cat);
        await _uow.CommitAsync();

        TempData["Exito"] = "Categoría eliminada correctamente.";
        return RedirectToAction(nameof(Index));
    }
}
