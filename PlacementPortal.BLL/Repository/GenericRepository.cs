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

    public GenericReturnDTO Update(T entity)
    {
        try
        {
            _dbSet.Update(entity);
            _context.SaveChanges();

            return new GenericReturnDTO
            {
                Success = true,
                Message = "Entity Updated Successfully",
                Data = entity
            };
        }
        catch (Exception Ex)
        {
            return new GenericReturnDTO
            {
                Success = false,
                Message = Ex.Message
            };
        }
    }

    public GenericReturnDTO Remove(T entity)
    {
        try
        {
            _dbSet.Remove(entity);
            _context.SaveChanges();
            return new GenericReturnDTO
            {
                Success = true,
                Message = "Entity Updated Successfully",
                Data = entity
            };
        }
        catch (Exception Ex)
        {
            return new GenericReturnDTO
            {
                Success = false,
                Message = Ex.Message
            };
        }
    }

    public GenericReturnDTO AddRange(List<T> entities)
    {
        try
        {
            _dbSet.AddRange(entities);
            _context.SaveChanges();
            return new GenericReturnDTO
            {
                Success = true,
                Message = "Entities Added Successfully",
                Data = entities
            };
        }
        catch (Exception Ex)
        {
            return new GenericReturnDTO
            {
                Success = false,
                Message = Ex.Message
            };
        }
    }

    public GenericReturnDTO UpdateRange(List<T> entities)
    {
        try
        {
            _dbSet.UpdateRange(entities);
            _context.SaveChanges();
            return new GenericReturnDTO
            {
                Success = true,
                Message = "Entities Added Successfully",
                Data = entities
            };
        }
        catch (Exception Ex)
        {
            return new GenericReturnDTO
            {
                Success = false,
                Message = Ex.Message
            };
        }
    }

    public T? GetFirstOrDefault(Expression<Func<T, bool>> expression)
    {
        return _dbSet.Where(expression).FirstOrDefault();
    }

    public bool Exists(Expression<Func<T, bool>> expression)
    {
        return _dbSet.Any(expression);
    }

    public List<T> GetList(Expression<Func<T, bool>> expression)
    {
        return _dbSet.Where(expression).ToList();
    }

    public List<TResult> GetListDesired<TResult>(Expression<Func<T, bool>> expression, Expression<Func<T, TResult>> selectExpression)
    {
        return _dbSet.Where(expression).Select(selectExpression).ToList();
    }


    public IQueryable<T> GetQueryable(Expression<Func<T, bool>> expression)
    {
        return _dbSet.Where(expression).AsQueryable();
    }

    public int Count(Expression<Func<T, bool>> expression)
    {
        try
        {
            var list = _dbSet.Where(expression).ToList();
            return list.Count;
        }
        catch(Exception Ex){
            throw;
        }


    }

    public (int, List<TResult>) GetListPaginated<TResult>(
    Expression<Func<T, bool>> expression,
    Expression<Func<T, TResult>> selector,
    Expression<Func<T, object>> orderBy,
    Expression<Func<T, object>> orderThenBy,
    bool sortOrder,
    int currentPage,
    int pageSize
    )
    {
        try
        {
            int skip = (currentPage - 1) * pageSize;
            IQueryable<T> query = _dbSet.Where(expression);

            query = sortOrder
                ? query.OrderBy(orderBy).ThenBy(orderThenBy)
                : query.OrderByDescending(orderBy).ThenBy(orderThenBy);

            var list = query.Select(selector).Skip(skip).Take(pageSize).ToList();

            return (_dbSet.Count(expression), list);
        }
        catch (Exception)
        {
            throw;
        }
    }

    // Get First or Default Method using joins / includes
    public virtual T GetFirstOrDefaultInclude(
    Expression<Func<T, bool>> filter,
    params Expression<Func<T, object>>[] includes
)
    {
        try
        {
            IQueryable<T> query = _dbSet;

            if (filter != null)
            {
                query = query.Where(filter);
            }

            if (includes != null)
            {
                foreach (var include in includes)
                {
                    query = query.Include(include);
                }
            }

            return query.FirstOrDefault();
        }
        catch (Exception ex)
        {
            throw;
        }
    }

    // public IQueryable<T> ApplyDateFilter(IQueryable<T> query, string dateSelect,
    // Expression<Func<T,bool>> dateSelector)
    // {
    //     var today = DateTime.Today;

    //     return dateSelect?.ToLower() switch
    //     {
    //         "last7days" => query.Where(e => EF.Property<DateTime>(e, dateSelector.GetPropertyName()) >= today.AddDays(-7)),
    //     }

    // }

    


}