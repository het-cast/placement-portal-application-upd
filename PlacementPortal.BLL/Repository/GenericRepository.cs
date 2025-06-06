using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using PlacementPortal.DAL.Data;

namespace PlacementPortal.BLL;

public class GenericRepository<T> : IGenericRepository<T> where T : class
{
    private readonly PlacementPortalDbContext _context ;

    private readonly DbSet<T> _dbSet;

    public GenericRepository(PlacementPortalDbContext placementPortalDbContext)
    {
        _context = placementPortalDbContext;
        _dbSet = _context.Set<T>();
        
    }

    public void Add(T entity){
        _dbSet.Add(entity);
        _context.SaveChanges();
    }

    public void Update(T entity){
        _dbSet.Update(entity);
        _context.SaveChanges();
    }

    public T? GetFirstOrDefault(Expression<Func<T, bool>> expression){
        return _dbSet.Where(expression).FirstOrDefault();
    }

    public bool Exists(Expression<Func<T, bool>> expression){
        return _dbSet.Any(expression);
    }

    


}
