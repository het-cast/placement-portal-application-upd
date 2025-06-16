using System.Linq.Expressions;
using PlacementPortal.DAL.ViewModels;

namespace PlacementPortal.BLL;

public interface IGenericRepository<T> where T : class
{
    GenericReturnDTO Add(T entity);

    GenericReturnDTO Update(T entity);

    GenericReturnDTO Remove(T entity);

    T? GetFirstOrDefault(Expression<Func<T, bool>> expression);

    bool Exists(Expression<Func<T, bool>> expression);

    // Retrieving List without pagination
    List<T> GetList(Expression<Func<T, bool>> expression);

    IQueryable<T> GetQueryable(Expression<Func<T, bool>> expression);

    GenericReturnDTO AddRange(List<T> entity);

    GenericReturnDTO UpdateRange(List<T> entities);

    int Count(Expression<Func<T, bool>> expression);

    // Complex generics
    (int, List<TResult>) GetListPaginated<TResult>(
                                            Expression<Func<T, bool>> expression,
                                            Expression<Func<T, TResult>> selector,
                                            Expression<Func<T, object>> orderBy,
                                            Expression<Func<T, object>> orderThenBy,
                                            bool sortOrder,
                                            int currentPage,
                                            int pageSize
                                        );

    T GetFirstOrDefaultInclude(
        Expression<Func<T, bool>> filter,
        params Expression<Func<T, object>>[] includes
    );

    List<TResult> GetListDesired<TResult>(Expression<Func<T, bool>> expression, Expression<Func<T, TResult>> selectExpression);
}
