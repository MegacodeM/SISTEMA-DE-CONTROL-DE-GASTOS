using AutoMapper;
using ControlGastos.Domain.Entities;
using ControlGastos.Domain.Interfaces;
using ControlGastos.Web.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Security.Claims;
using X.PagedList.Extensions;

namespace ControlGastos.Web.Controllers;

[Authorize]
public class TransaccionesController : Controller
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public TransaccionesController(IUnitOfWork uow, IMapper mapper)
    {
        _uow = uow;
        _mapper = mapper;
    }

    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    public async Task<IActionResult> Index(string? buscar, int pagina = 1)
    {
        var transacciones = await _uow.Transacciones.FindAsync(t => t.UsuarioId == UserId);
        var categorias = await _uow.Categorias.FindAsync(c => c.UsuarioId == UserId);
        var catDict = categorias.ToDictionary(c => c.Id);

        foreach (var t in transacciones)
            if (catDict.TryGetValue(t.CategoriaId, out var cat))
                t.Categoria = cat;

        if (!string.IsNullOrWhiteSpace(buscar))
            transacciones = transacciones.Where(t => t.Descripcion.Contains(buscar, StringComparison.OrdinalIgnoreCase) ||
                                                     t.Categoria?.Nombre.Contains(buscar, StringComparison.OrdinalIgnoreCase) == true);

        var dtos = _mapper.Map<IEnumerable<TransaccionDto>>(transacciones.OrderByDescending(t => t.Fecha));
        ViewBag.Buscar = buscar;
        return View(dtos.ToPagedList(pagina, 10));
    }

    public async Task<IActionResult> Create()
    {
        await CargarCategorias();
        return View(new TransaccionDto { Fecha = DateTime.Today });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(TransaccionDto dto)
    {
        if (!ModelState.IsValid)
        {
            await CargarCategorias();
            return View(dto);
        }

        var entidad = _mapper.Map<Transaccion>(dto);
        entidad.UsuarioId = UserId;
        await _uow.Transacciones.AddAsync(entidad);
        await _uow.CommitAsync();

        TempData["Exito"] = "Transacción registrada correctamente.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var t = await _uow.Transacciones.GetByIdAsync(id);
        if (t == null || t.UsuarioId != UserId) return NotFound();
        await CargarCategorias(t.CategoriaId);
        return View(_mapper.Map<TransaccionDto>(t));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(TransaccionDto dto)
    {
        if (!ModelState.IsValid)
        {
            await CargarCategorias(dto.CategoriaId);
            return View(dto);
        }

        var t = await _uow.Transacciones.GetByIdAsync(dto.Id);
        if (t == null || t.UsuarioId != UserId) return NotFound();

        _mapper.Map(dto, t);
        _uow.Transacciones.Update(t);
        await _uow.CommitAsync();

        TempData["Exito"] = "Transacción actualizada correctamente.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var t = await _uow.Transacciones.GetByIdAsync(id);
        if (t == null || t.UsuarioId != UserId) return NotFound();

        _uow.Transacciones.Remove(t);
        await _uow.CommitAsync();

        TempData["Exito"] = "Transacción eliminada correctamente.";
        return RedirectToAction(nameof(Index));
    }

    private async Task CargarCategorias(int? seleccionado = null)
    {
        var cats = await _uow.Categorias.FindAsync(c => c.UsuarioId == UserId);
        ViewBag.Categorias = new SelectList(
            cats.OrderBy(c => c.Tipo).ThenBy(c => c.Nombre)
                .Select(c => new { c.Id, Nombre = $"[{c.Tipo}] {c.Nombre}" }),
            "Id", "Nombre", seleccionado);
    }
}
