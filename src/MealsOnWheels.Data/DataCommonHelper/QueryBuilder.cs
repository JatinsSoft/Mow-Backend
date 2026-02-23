using MealsOnWheels.Data.Models.Pagination;
using System.Linq.Expressions;

namespace MealsOnWheels.Data.DataCommonHelper
{
    public static class QueryBuilder
    {
        public static IQueryable<T> ApplySearch<T>(this IQueryable<T> query, List<SearchParameter> searchParameters)
        {
            if (searchParameters == null || !searchParameters.Any())
                return query;

            var parameter = Expression.Parameter(typeof(T), "x");
            Expression predicate = Expression.Constant(true);

            foreach (var searchParameter in searchParameters)
            {
                var property = Expression.Property(parameter, searchParameter.PropertyName);
                var propertyType = Nullable.GetUnderlyingType(property.Type) ?? property.Type;
                if (searchParameter.PropertyName == "IsActive" && searchParameter.Value != null)
                {
                    predicate = ApplyEqualitySearch(predicate, property, typeof(bool), searchParameter.Value);
                }

                else if (searchParameter.Value is string && !string.IsNullOrEmpty(searchParameter.Value.ToString()))
                {
                    predicate = ApplyStringSearch(predicate, property, searchParameter.Value);
                }
                else if (searchParameter.FromDate != null && searchParameter.ToDate != null)
                {
                    predicate = ApplyDateSearch(predicate, property, searchParameter.FromDate, searchParameter.ToDate);
                }
                else if (searchParameter.Value != null)
                {
                    predicate = ApplyEqualitySearch(predicate, property, propertyType, searchParameter.Value);
                }
            }
            var lambda = Expression.Lambda<Func<T, bool>>(predicate, parameter);
            return query.Where(lambda);
        }

        private static Expression ApplyStringSearch(Expression predicate, MemberExpression property, object value)
        {
            var constant = Expression.Constant(value);
            var containsMethod = typeof(string).GetMethod("Contains", new[] { typeof(string) });
            if (containsMethod != null)
            {
                var comparison = Expression.Call(property, containsMethod, constant);
                return Expression.AndAlso(predicate, comparison);
            }
            return predicate;
        }
        private static Expression ApplyDateSearch(Expression predicate, MemberExpression property, DateTime? fromDate, DateTime? toDate)
        {
            if (fromDate.HasValue)
            {                
                var fromDateOnly = fromDate.Value.Date;
                var fromDateConstant = Expression.Constant(fromDateOnly, typeof(DateTime));

                if (property.Type == typeof(DateTime?))
                {
                    var hasValueProperty = Expression.Property(property, "HasValue");
                    var valueProperty = Expression.Property(property, "Value");

                    // Remove the time part of the property value
                    var propertyDateOnly = Expression.Property(valueProperty, "Date");

                    var fromDateComparison = Expression.GreaterThanOrEqual(propertyDateOnly, fromDateConstant);
                    var fromDateCondition = Expression.AndAlso(hasValueProperty, fromDateComparison);
                    predicate = Expression.AndAlso(predicate, fromDateCondition);
                }
                else
                {
                    // Remove the time part of the property value
                    var propertyDateOnly = Expression.Property(property, "Date");

                    var fromDateComparison = Expression.GreaterThanOrEqual(propertyDateOnly, fromDateConstant);
                    predicate = Expression.AndAlso(predicate, fromDateComparison);
                }
            }
            if (toDate.HasValue)
            {
                // Remove the time part of the toDate for comparison
                var toDateOnly = toDate.Value.Date;
                var toDateConstant = Expression.Constant(toDateOnly, typeof(DateTime));

                if (property.Type == typeof(DateTime?))
                {
                    var hasValueProperty = Expression.Property(property, "HasValue");
                    var valueProperty = Expression.Property(property, "Value");

                    // Remove the time part of the property value
                    var propertyDateOnly = Expression.Property(valueProperty, "Date");

                    var toDateComparison = Expression.LessThanOrEqual(propertyDateOnly, toDateConstant);
                    var toDateCondition = Expression.AndAlso(hasValueProperty, toDateComparison);
                    predicate = Expression.AndAlso(predicate, toDateCondition);
                }
                else
                {
                    // Remove the time part of the property value
                    var propertyDateOnly = Expression.Property(property, "Date");

                    var toDateComparison = Expression.LessThanOrEqual(propertyDateOnly, toDateConstant);
                    predicate = Expression.AndAlso(predicate, toDateComparison);
                }
            }
            return predicate;
        }
        private static Expression ApplyEqualitySearch(Expression predicate, MemberExpression property, Type propertyType, object value)
        {
            var constant = Expression.Constant(Convert.ChangeType(value, propertyType));
            Expression comparison;

            if (Nullable.GetUnderlyingType(property.Type) != null)
            {
                var hasValueProperty = Expression.Property(property, "HasValue");
                var valueProperty = Expression.Property(property, "Value");
                var valueEquals = Expression.Equal(valueProperty, constant);
                comparison = Expression.AndAlso(hasValueProperty, valueEquals);
            }
            else
            {
                comparison = Expression.Equal(property, constant);
            }

            return Expression.AndAlso(predicate, comparison);
        }

        public static IQueryable<T> SearchAllProperties<T>(this IQueryable<T> query, string keyword)
        {
            if (string.IsNullOrEmpty(keyword))
            {
                return query; // Return all listings if the keyword is empty
            }
            var parameter = Expression.Parameter(typeof(T), "x");
            Expression predicate = null!;
            foreach (var property in typeof(T).GetProperties())
            {
                if (property.PropertyType == typeof(string))
                {
                    var propertyAccess = Expression.Property(parameter, property);
                    var toLowerMethod = typeof(string).GetMethod("ToLower", Type.EmptyTypes);
                    var keywordExpr = Expression.Constant(keyword.ToLower());
                    var containsMethod = typeof(string).GetMethod("Contains", new[] { typeof(string) });

                    if (toLowerMethod != null && containsMethod != null)
                    {
                        var containsCall = Expression.Call(Expression.Call(propertyAccess, toLowerMethod), containsMethod, keywordExpr);
                        predicate = predicate == null ? containsCall : Expression.OrElse(predicate, containsCall);
                    }
                }
            }
            var lambda = Expression.Lambda<Func<T, bool>>(predicate, parameter);
            return query.Where(lambda);
        }

        public static IQueryable<T> SearchByProperties<T>(this IQueryable<T> source, string searchTerm, params Expression<Func<T, string>>[] propertiesToSearch)
        {
            if (string.IsNullOrWhiteSpace(searchTerm) || propertiesToSearch == null || propertiesToSearch.Length == 0)
            {
                return source;
            }

            // Build the search term as a parameter to avoid SQL injection issues
            var searchTermExpression = Expression.Constant(searchTerm);

            // Parameter for the entity (e.g., x => x.Property)
            var parameter = Expression.Parameter(typeof(T), "x");

            // Build OR expressions for each property
            Expression orExpression = null;

            foreach (var propertySelector in propertiesToSearch)
            {
                var property = Expression.Invoke(propertySelector, parameter);

                // Create the `Contains` expression dynamically
                var containsMethod = typeof(string).GetMethod("Contains", new[] { typeof(string) });
                var containsExpression = Expression.Call(property, containsMethod, searchTermExpression);

                // Combine expressions with OR (||)
                orExpression = orExpression == null
                    ? containsExpression
                    : Expression.OrElse(orExpression, containsExpression);
            }

            // Create the final predicate (x => x.Property1.Contains(searchTerm) || x.Property2.Contains(searchTerm) || ...)
            var predicate = Expression.Lambda<Func<T, bool>>(orExpression, parameter);

            // Apply the predicate to the source query
            return source.Where(predicate);
        }
    }
}