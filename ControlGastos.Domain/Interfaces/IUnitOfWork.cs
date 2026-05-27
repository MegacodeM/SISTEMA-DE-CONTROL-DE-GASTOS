using ControlGastos.Domain.Entities;

namespace ControlGastos.Domain.Interfaces;

public interface IUnitOfWork : IDisposable
{
    IGenericRepository<Categoria> Categorias { get; }
    IGenericRepository<Transaccion> Transacciones { get; }
    Task<int> CommitAsync();
}
