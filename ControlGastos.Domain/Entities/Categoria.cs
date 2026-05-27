using ControlGastos.Domain.Enums;

namespace ControlGastos.Domain.Entities;

public class Categoria
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public TipoCategoria Tipo { get; set; }
    public string UsuarioId { get; set; } = string.Empty;

    // Navegación
    public ICollection<Transaccion> Transacciones { get; set; } = new List<Transaccion>();
}
