using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using PlacementPortal.DAL.Data;
using PlacementPortal.DAL.ViewModels;

namespace PlacementPortal.BLL;

public class GenericRepository<T> : IGenericRepository<T> where T : class
{
    private readonly PlacementPortalDbContext _context;

    private readonly DbSet<T> _dbSet;

    public GenericRepository(PlacementPortalDbContext placementPortalDbContext)
    {
        _context = placementPortalDbContext;
        _dbSet = _context.Set<T>();

    }

    public GenericReturnDTO Add(T entity)
    {
        try
        {
            _dbSet.Add(entity);
            _context.SaveChanges();

            return new GenericReturnDTO
            {
                Success = true,
                Message = "Entity added successfully.",
                Data = entity
            };
        }
        catch (Exception ex)
        {
            return new GenericReturnDTO
            {
                Success = false,
                Message = ex.Message
            };
        }
    }

    public GenericReturnDTO Update(T entity){
        try{
            _dbSet.Update(entity);
            _context.SaveChanges();

            return new GenericReturnDTO
            {
                Success = true,
                Message = "Entity Updated Successfully",
                Data = entity
            };
        }
        catch(Exception Ex){
            return new GenericReturnDTO
            {
                Success = false,
                Message = Ex.Message
            };
        }
    }


    // public void Update(T entity)
    // {
    //     _dbSet.Update(entity);
    //     _context.SaveChanges();
    // }

    public T? GetFirstOrDefault(Expression<Func<T, bool>> expression)
    {
        return _dbSet.Where(expression).FirstOrDefault();
    }

    public bool Exists(Expression<Func<T, bool>> expression)
    {
        return _dbSet.Any(expression);
    }

    public List<T> GetList(Expression<Func<T, bool>> expression){
        return _dbSet.Where(expression).ToList();
    }
}