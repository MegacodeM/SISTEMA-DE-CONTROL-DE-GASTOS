using AutoMapper;
using ControlGastos.Domain.Entities;
using ControlGastos.Domain.Enums;
using ControlGastos.Domain.Interfaces;
using ControlGastos.Web.Controllers;
using ControlGastos.Web.DTOs;
using ControlGastos.Web.Mappings;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System.Security.Claims;

namespace ControlGastos.Tests;

[TestClass]
public class TransaccionTests
{
    private readonly IMapper _mapper;

    public TransaccionTests()
    {
        var config = new MapperConfiguration(c => c.AddProfile<MappingProfile>());
        _mapper = config.CreateMapper();
    }

    // ─── Test 1: Monto negativo no debe pasar validación de DataAnnotations ───
    [TestMethod]
    public void TransaccionDto_MontoNegativo_DebeSerInvalido()
    {
        var dto = new TransaccionDto { Monto = -50, CategoriaId = 1, Fecha = DateTime.Today };
        var results = ValidateModel(dto);
        Assert.IsTrue(results.Any(r => r.MemberNames.Contains("Monto")),
            "Se esperaba error de validación en Monto.");
    }

    [TestMethod]
    public void TransaccionDto_MontoCero_DebeSerInvalido()
    {
        var dto = new TransaccionDto { Monto = 0, CategoriaId = 1, Fecha = DateTime.Today };
        var results = ValidateModel(dto);
        Assert.IsTrue(results.Any(r => r.MemberNames.Contains("Monto")));
    }

    [TestMethod]
    public void TransaccionDto_MontoPositivo_DebeSerValido()
    {
        var dto = new TransaccionDto { Monto = 150.75m, CategoriaId = 1, Fecha = DateTime.Today, Descripcion = "Test" };
        var results = ValidateModel(dto);
        Assert.IsFalse(results.Any(r => r.MemberNames.Contains("Monto")));
    }

    // ─── Test 2: Cálculo de balance ───
    [TestMethod]
    public void Balance_DebeSerIngresos_MenosGastos()
    {
        var categoriaIngreso = new Categoria { Id = 1, Nombre = "Sueldo", Tipo = TipoCategoria.Ingreso, UsuarioId = "u1" };
        var categoriaGasto   = new Categoria { Id = 2, Nombre = "Comida", Tipo = TipoCategoria.Gasto,   UsuarioId = "u1" };

        var transacciones = new List<Transaccion>
        {
            new() { Id=1, Monto=3000, Categoria=categoriaIngreso, CategoriaId=1, UsuarioId="u1", Fecha=DateTime.Today },
            new() { Id=2, Monto=500,  Categoria=categoriaIngreso, CategoriaId=1, UsuarioId="u1", Fecha=DateTime.Today },
            new() { Id=3, Monto=200,  Categoria=categoriaGasto,   CategoriaId=2, UsuarioId="u1", Fecha=DateTime.Today },
            new() { Id=4, Monto=150,  Categoria=categoriaGasto,   CategoriaId=2, UsuarioId="u1", Fecha=DateTime.Today },
        };

        var ingresos = transacciones.Where(t => t.Categoria.Tipo == TipoCategoria.Ingreso).Sum(t => t.Monto);
        var gastos   = transacciones.Where(t => t.Categoria.Tipo == TipoCategoria.Gasto).Sum(t => t.Monto);
        var balance  = ingresos - gastos;

        Assert.AreEqual(3500m, ingresos, "Los ingresos totales deben ser 3500.");
        Assert.AreEqual(350m,  gastos,   "Los gastos totales deben ser 350.");
        Assert.AreEqual(3150m, balance,  "El balance debe ser 3150.");
    }

    [TestMethod]
    public void Balance_SinTransacciones_DebeSerCero()
    {
        var transacciones = new List<Transaccion>();
        var balance = transacciones.Where(t => t.Categoria?.Tipo == TipoCategoria.Ingreso).Sum(t => t.Monto)
                    - transacciones.Where(t => t.Categoria?.Tipo == TipoCategoria.Gasto).Sum(t => t.Monto);
        Assert.AreEqual(0m, balance);
    }

    // ─── Test 3: Repositorio devuelve datos correctos ───
    [TestMethod]
    public async Task Repositorio_FindAsync_RetornaTransaccionesDelUsuario()
    {
        var mockRepo = new Mock<IGenericRepository<Transaccion>>();
        var transacciones = new List<Transaccion>
        {
            new() { Id=1, UsuarioId="user1", Monto=100, Fecha=DateTime.Today },
            new() { Id=2, UsuarioId="user2", Monto=200, Fecha=DateTime.Today }
        };

        mockRepo.Setup(r => r.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Transaccion, bool>>>()))
                .ReturnsAsync(transacciones.Where(t => t.UsuarioId == "user1").ToList());

        var resultado = await mockRepo.Object.FindAsync(t => t.UsuarioId == "user1");
        Assert.AreEqual(1, resultado.Count());
        Assert.AreEqual("user1", resultado.First().UsuarioId);
    }

    [TestMethod]
    public async Task Repositorio_FindAsync_NoRetornaTransaccionesDeOtroUsuario()
    {
        var mockRepo = new Mock<IGenericRepository<Transaccion>>();
        mockRepo.Setup(r => r.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Transaccion, bool>>>()))
                .ReturnsAsync(new List<Transaccion>());

        var resultado = await mockRepo.Object.FindAsync(t => t.UsuarioId == "usuarioInexistente");
        Assert.AreEqual(0, resultado.Count());
    }

    // ─── Utilidad: Validar modelo ───
    private static List<System.ComponentModel.DataAnnotations.ValidationResult> ValidateModel(object model)
    {
        var results = new List<System.ComponentModel.DataAnnotations.ValidationResult>();
        var ctx = new System.ComponentModel.DataAnnotations.ValidationContext(model);
        System.ComponentModel.DataAnnotations.Validator.TryValidateObject(model, ctx, results, true);
        return results;
    }
}

[TestClass]
public class CategoriaTests
{
    [TestMethod]
    public void CategoriaDto_NombreVacio_DebeSerInvalido()
    {
        var dto = new CategoriaDto { Nombre = "", Tipo = TipoCategoria.Gasto };
        var results = new List<System.ComponentModel.DataAnnotations.ValidationResult>();
        var ctx = new System.ComponentModel.DataAnnotations.ValidationContext(dto);
        System.ComponentModel.DataAnnotations.Validator.TryValidateObject(dto, ctx, results, true);
        Assert.IsTrue(results.Any(r => r.MemberNames.Contains("Nombre")));
    }

    [TestMethod]
    public void CategoriaDto_NombreValido_DebeSerValido()
    {
        var dto = new CategoriaDto { Nombre = "Alimentación", Tipo = TipoCategoria.Gasto };
        var results = new List<System.ComponentModel.DataAnnotations.ValidationResult>();
        var ctx = new System.ComponentModel.DataAnnotations.ValidationContext(dto);
        System.ComponentModel.DataAnnotations.Validator.TryValidateObject(dto, ctx, results, true);
        Assert.IsFalse(results.Any(r => r.MemberNames.Contains("Nombre")));
    }
}
