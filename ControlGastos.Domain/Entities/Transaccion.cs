namespace ControlGastos.Domain.Entities;

public class Transaccion
{
    public int Id { get; set; }
    public int CategoriaId { get; set; }
    public string UsuarioId { get; set; } = string.Empty;
    public decimal Monto { get; set; }
    public DateTime Fecha { get; set; }
    public string Descripcion { get; set; } = string.Empty;

    // Navegación
    public Categoria Categoria { get; set; } = null!;
}
