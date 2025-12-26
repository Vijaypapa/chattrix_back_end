using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using Chattrix.Domain.Enum;
using TLAB.Domain.Models.ResponseModel;

namespace Chattrix.Domain.Common.Helper
{
    public static class MappingExtensions
    {
        public static Task<PaginatedList<TDestination>> PaginatedListAsync<TDestination>(this IQueryable<TDestination> queryable, int pageNumber, int pageSize) where TDestination : class
           => PaginatedList<TDestination>.CreateAsync(queryable.AsNoTracking(), pageNumber, pageSize);

        public static Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>> ApplySorting<TEntity, TKey>(Expression<Func<TEntity, TKey>> keySelector,OrderBy orderBy)
        {
            return orderBy == OrderBy.Descending ? query => query.OrderByDescending(keySelector) : query => query.OrderBy(keySelector);
        }

    }
}
