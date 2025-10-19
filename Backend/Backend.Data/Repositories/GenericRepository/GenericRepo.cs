using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Backend.Data;
public class GenericRepo<T>(AppDbContext context) : IGenericRepo<T> where T : BaseEntity
{
    public DbSet<T> _dbSet = context.Set<T>();

    public IQueryable<T> GetAll()
    {
        return  _dbSet.AsNoTracking().AsQueryable();
    }
    
    public async Task<T?> GetByIdAsync(int id)
    {
        return await _dbSet.FindAsync(id);
    }
    public async Task AddAsync(T entity)
    {
        await _dbSet.AddAsync(entity);
        await context.SaveChangesAsync();
    }

    public async Task UpdateAsync(T entity)
    {
        _dbSet.Update(entity);
        await context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var entity = await _dbSet.FindAsync(id);
        if (entity != null)
        {
            _dbSet.Remove(entity);
            await context.SaveChangesAsync();
        }
    }
}