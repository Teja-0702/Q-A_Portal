namespace Backend.Data;
public interface IGenericRepo<T>
{
    IQueryable<T> GetAll();

    Task<T?> GetByIdAsync(int id);
    Task AddAsync(T val);
    Task UpdateAsync(T val);
    Task DeleteAsync(int id);
}