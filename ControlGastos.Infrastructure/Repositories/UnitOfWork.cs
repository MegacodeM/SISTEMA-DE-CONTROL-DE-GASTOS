using ControlGastos.Domain.Entities;
using ControlGastos.Domain.Interfaces;
using ControlGastos.Infrastructure.Data;
using ControlGastos.Infrastructure.Repositories;

namespace ControlGastos.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly GastosDbContext _context;
    private IGenericRepository<Categoria>? _categorias;
    private IGenericRepository<Transaccion>? _transacciones;

    public UnitOfWork(GastosDbContext context)
    {
        _context = context;
    }

    public IGenericRepository<Categoria> Categorias =>
        _categorias ??= new GenericRepository<Categoria>(_context);

    public IGenericRepository<Transaccion> Transacciones =>
        _transacciones ??= new GenericRepository<Transaccion>(_context);

    public async Task<int> CommitAsync()
    {
        await using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            var result = await _context.SaveChangesAsync();
            await transaction.CommitAsync();
            return result;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public void Dispose() => _context.Dispose();




}

