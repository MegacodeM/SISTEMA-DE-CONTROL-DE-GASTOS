using ControlGastos.Domain.Enums;
using ControlGastos.Domain.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ControlGastos.Web.Controllers;

[Authorize]
public class HomeController : Controller
{
    private readonly IUnitOfWork _uow;

    public HomeController(IUnitOfWork uow) => _uow = uow;

    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    public async Task<IActionResult> Index()
    {
        var transacciones = await _uow.Transacciones.FindAsync(t => t.UsuarioId == UserId);
        var categorias = await _uow.Categorias.FindAsync(c => c.UsuarioId == UserId);
        var catDict = categorias.ToDictionary(c => c.Id);

        foreach (var t in transacciones)
            if (catDict.TryGetValue(t.CategoriaId, out var cat))
                t.Categoria = cat;

        var hoy = DateTime.Today;
        var inicioMes = new DateTime(hoy.Year, hoy.Month, 1);

        var ingresosMes = transacciones
            .Where(t => t.Categoria?.Tipo == TipoCategoria.Ingreso && t.Fecha >= inicioMes)
            .Sum(t => t.Monto);

        var gastosMes = transacciones
            .Where(t => t.Categoria?.Tipo == TipoCategoria.Gasto && t.Fecha >= inicioMes)
            .Sum(t => t.Monto);

        var totalIngresos = transacciones
            .Where(t => t.Categoria?.Tipo == TipoCategoria.Ingreso)
            .Sum(t => t.Monto);

        var totalGastos = transacciones
            .Where(t => t.Categoria?.Tipo == TipoCategoria.Gasto)
            .Sum(t => t.Monto);

        // Datos para Pie Chart - Gastos por categoría (mes actual)
        var gastosPorCategoria = transacciones
            .Where(t => t.Categoria?.Tipo == TipoCategoria.Gasto && t.Fecha >= inicioMes)
            .GroupBy(t => t.Categoria!.Nombre)
            .Select(g => new { Nombre = g.Key, Total = g.Sum(t => t.Monto) })
            .OrderByDescending(x => x.Total)
            .ToList();

        // Ultimas 5 transacciones
        var ultimas = transacciones.OrderByDescending(t => t.Fecha).Take(5).ToList();

        ViewBag.IngresosMes = ingresosMes;
        ViewBag.GastosMes = gastosMes;
        ViewBag.Balance = totalIngresos - totalGastos;
        ViewBag.TotalIngresos = totalIngresos;
        ViewBag.ChartLabels = System.Text.Json.JsonSerializer.Serialize(gastosPorCategoria.Select(x => x.Nombre).ToArray());
        ViewBag.ChartData = System.Text.Json.JsonSerializer.Serialize(gastosPorCategoria.Select(x => x.Total).ToArray());
        ViewBag.UltimasTransacciones = ultimas;

        return View();
    }

    [AllowAnonymous]
    public IActionResult Error() => View();
}
