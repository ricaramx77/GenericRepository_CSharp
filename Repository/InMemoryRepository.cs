
public class InMemoryRepository<T> : IRepository<T> where T : class
{
    private readonly List<T> _items = new List<T>();

    public Task AddAsync(T entity)
    {
        _items.Add(entity);
        return Task.CompletedTask;
    }

    public Task<IEnumerable<T>> GetAllAsync()
    {
        return Task.FromResult<IEnumerable<T>>(_items);
    }

    public Task<T> GetByIdAsync(int id)
    {
        var property = typeof(T).GetProperty("Id");
        if (property == null) return Task.FromResult<T>(null);

        var entity = _items.FirstOrDefault(e => (int)property.GetValue(e) == id);
        return Task.FromResult(entity);
    }

    public Task RemoveAsync(T entity)
    {
        _items.Remove(entity);
        return Task.CompletedTask;
    }
}