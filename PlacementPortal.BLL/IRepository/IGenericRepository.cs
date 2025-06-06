using System.Linq.Expressions;

namespace PlacementPortal.BLL;

public interface IGenericRepository<T> where T : class
{
    void Add(T entity);

    void Update(T entity);

    T? GetFirstOrDefault(Expression<Func<T, bool>> expression);
    
    bool Exists(Expression<Func<T, bool>> expression);
}
