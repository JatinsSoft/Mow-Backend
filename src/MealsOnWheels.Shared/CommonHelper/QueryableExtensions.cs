using System.Linq.Dynamic.Core;

namespace MealsOnWheels.Shared.CommonHelper
{
    public static class QueryableExtensions
    {
        public static IOrderedQueryable<T> OrderByDynamic<T>(this IQueryable<T> query, string columnName)
        {
            return query.OrderBy($"{columnName} ascending");
        }

        public static IOrderedQueryable<T> OrderByDescendingDynamic<T>(this IQueryable<T> query, string columnName)
        {
            return query.OrderBy($"{columnName} descending");
        }

        public static IOrderedQueryable<T> ThenByDynamic<T>(this IOrderedQueryable<T> query, string columnName)
        {
            return query.ThenBy($"{columnName} ascending");
        }

        public static IOrderedQueryable<T> ThenByDescendingDynamic<T>(this IOrderedQueryable<T> query, string columnName)
        {
            return query.ThenBy($"{columnName} descending");
        }
    }

}
