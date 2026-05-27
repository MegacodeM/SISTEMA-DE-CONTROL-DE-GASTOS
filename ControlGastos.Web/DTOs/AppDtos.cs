using ControlGastos.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace ControlGastos.Web.DTOs;

public class CategoriaDto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(100, ErrorMessage = "El nombre no puede superar los 100 caracteres.")]
    [Display(Name = "Nombre")]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "Debe seleccionar un tipo.")]
    [Display(Name = "Tipo")]
    public TipoCategoria Tipo { get; set; }
}

public class TransaccionDto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Debe seleccionar una categoría.")]
    [Display(Name = "Categoría")]
    public int CategoriaId { get; set; }

    [Required(ErrorMessage = "El monto es obligatorio y debe ser mayor a cero.")]
    [Range(0.01, double.MaxValue, ErrorMessage = "El monto debe ser mayor a cero.")]
    [Display(Name = "Monto (S/)")]
    public decimal Monto { get; set; }

    [Required(ErrorMessage = "La fecha es obligatoria.")]
    [DataType(DataType.Date)]
    [Display(Name = "Fecha")]
    public DateTime Fecha { get; set; } = DateTime.Today;

    [StringLength(300, ErrorMessage = "La descripción no puede superar los 300 caracteres.")]
    [Display(Name = "Descripción")]
    public string Descripcion { get; set; } = string.Empty;

    // Para vista
    public string? CategoriaNombre { get; set; }
    public string? CategoriaTipo { get; set; }
}
