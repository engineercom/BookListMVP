
using BookList.Infrastructure.Context;
using BookList.Infrastructure.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace BookList.Infrastructure.Repositories;

public class GenericRepository<T> : IRepository<T> where T : class
{
    private readonly AppDbContext _context;
    private readonly DbSet<T> _dbSet;
    private readonly IUnitOfWork _unitOfWork;
    public GenericRepository(AppDbContext context, IUnitOfWork unitOfWork)
    {
        _context = context;
        _dbSet = _context.Set<T>();
        _unitOfWork = unitOfWork;
    }
    public async Task AddAsync(T entity)
    {
        await _dbSet.AddAsync(entity);
        await _unitOfWork.SaveChangesAsync();
    }
    public async Task DeleteAsync(T entity)
    {
        _dbSet.Remove(entity);
        await _unitOfWork.SaveChangesAsync();
    }

    public   IQueryable<T> Find(Expression<Func<T, bool>> predicate)
    {
        return _dbSet.Where(predicate);
    }

    public  IQueryable<T> GetAll()
    {
        return _dbSet;
    }

    public async Task<T?> GetByIdAsync(int id)
    {
        return await _dbSet.FindAsync(id);
    }

    public async Task UpdateAsync(T entity)
    {
        _dbSet.Update(entity);
        await _unitOfWork.SaveChangesAsync();
    }
}
