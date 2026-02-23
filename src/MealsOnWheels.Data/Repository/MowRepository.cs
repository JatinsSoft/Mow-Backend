using MealsOnWheels.Data.EFContext;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using System.Linq.Dynamic.Core;
using MealsOnWheels.Data.IRepository.UserManagement;

namespace MealsOnWheels.Data.Repository
{
    public class MowRepository<T>(MowContext dbContext) : IMowRepository<T>
        where T : class, new()
    {
        internal DbSet<T> DbSet = dbContext.Set<T>();
        private static readonly char[] separatorArray = [','];

        public async Task<T> GetFirstOrDefault(Expression<Func<T, bool>> filter, CancellationToken ct, string? includeProperties = null)
        {
            IQueryable<T> query = DbSet.Where(filter);
            if (includeProperties != null)
            {
                foreach (var property in includeProperties.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
                {
                    query = query.Include(property);
                }
            }
            var result = await query.FirstOrDefaultAsync(ct);
            return result ?? new T();
        }
        public async Task<List<T>> GetAll(Models.Master.CustomData? customData, CancellationToken ct, string? includeProperties = null)
        {
            IQueryable<T> query = DbSet;
            if (includeProperties != null)
            {
                foreach (var property in includeProperties.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
                {
                    query = query.Include(property);
                }
            }

            if (!string.IsNullOrEmpty(customData.SortByColumns))
            {
                string orderByClause = string.Join(", ", customData.SortByColumns.Split(',')
                    .Select(x => x.Trim()));

                query = query.OrderBy(orderByClause);
            }

            return await query.ToListAsync(ct);
        }
        public async Task<List<T>> GetAll(CancellationToken ct, string? includeProperties = null)
        {
            IQueryable<T> query = DbSet;
            if (includeProperties != null)
            {
                foreach (var property in includeProperties.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
                {
                    query = query.Include(property);
                }
            }
            return await query.ToListAsync(ct);
        }

        public async Task<List<T>> GetAll(CancellationToken ct, string? includeProperties, string? whereCondition, object? whereConditionValue)
        {
            IQueryable<T> query = DbSet;
            if (includeProperties != null && !string.IsNullOrWhiteSpace(includeProperties))
            {
                foreach (var property in includeProperties.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
                {
                    query = query.Include(property);
                }
            }
            if (whereCondition != null && !string.IsNullOrWhiteSpace(whereCondition) && whereConditionValue != null)
            {
                var getWhereColumn = ExecuteWhereClause(whereConditionValue, whereCondition);
                query = query.Where(getWhereColumn);
            }
            return await query.ToListAsync(ct);
        }

        public async Task<List<T>> GetAll(CancellationToken ct, string? includeProperties, string? whereCondition, object? whereConditionValue, string? orderBy, bool isOrderByDesc = false)
        {
            IQueryable<T> query = DbSet;
            if (includeProperties != null && !string.IsNullOrWhiteSpace(includeProperties))
            {
                foreach (var property in includeProperties.Split(separatorArray, StringSplitOptions.RemoveEmptyEntries))
                {
                    query = query.Include(property);
                }
            }
            if (whereCondition != null && !string.IsNullOrWhiteSpace(whereCondition) && whereConditionValue != null)
            {
                var getWhereColumn = ExecuteWhereClause(whereConditionValue, whereCondition);
                query = query.Where(getWhereColumn);
            }
            if (orderBy != null && !string.IsNullOrWhiteSpace(orderBy))
            {
                var getOrderColumn = GetOrderByExpression(orderBy);
                if (isOrderByDesc)
                {
                    query = query.OrderByDescending(getOrderColumn);
                }
                else
                {
                    query = query.OrderBy(getOrderColumn);
                }
            }
            return await query.ToListAsync(ct);
        }

        public async Task<List<T>> GetAll(CancellationToken ct, string? includeProperties, Dictionary<string, object>? whereConditionsDictionary, Dictionary<string, DateTime> startDate = null!, Dictionary<string, DateTime> endDate = null!)
        {
            IQueryable<T> query = DbSet;

            // Include properties if specified
            query = IncludeProperties(query, includeProperties);

            // Apply multiple where conditions if provided
            if (whereConditionsDictionary != null && whereConditionsDictionary.Any())
            {
                foreach (var condition in whereConditionsDictionary)
                {
                    var getWhereColumn = ExecuteWhereClause(condition.Value, condition.Key);
                    query = query.Where(getWhereColumn);
                }
            }

            // Apply range filter if any start and end Date are provided
            query = ApplyDateRangeFilter(query, startDate, endDate);

            return await query.ToListAsync(ct);
        }

        public async Task<List<T>> GetAll(CancellationToken ct, string? includeProperties, Dictionary<string, object>? whereConditionsDictionary, Dictionary<string, bool>? orderByConditionsDictionary, Dictionary<string, DateTime> startDate = null!, Dictionary<string, DateTime> endDate = null!)
        {
            IQueryable<T> query = DbSet;

            // Include properties if specified
            query = IncludeProperties(query, includeProperties);

            // Apply multiple where conditions if provided
            query = ApplyWhereConditions(query, whereConditionsDictionary);

            // Apply range filter if any start and end Date are provided
            query = ApplyDateRangeFilter(query, startDate, endDate);

            // Apply multiple order by conditions if provided
            query = ApplyOrderByConditions(query, orderByConditionsDictionary);

            return await query.ToListAsync(ct);
        }

        private static IQueryable<T> IncludeProperties(IQueryable<T> query, string? includeProperties)
        {
            if (!string.IsNullOrWhiteSpace(includeProperties))
            {
                foreach (var property in includeProperties.Split(separatorArray, StringSplitOptions.RemoveEmptyEntries))
                {
                    query = query.Include(property);
                }
            }
            return query;
        }

        protected static IQueryable<T> ApplyWhereConditions(IQueryable<T> query, Dictionary<string, object>? whereConditionsDictionary)
        {
            if (whereConditionsDictionary != null && whereConditionsDictionary.Count != 0)
            {
                foreach (var condition in whereConditionsDictionary)
                {
                    var parameter = Expression.Parameter(typeof(T), "x");
                    var property = Expression.Property(parameter, condition.Key);
                    var propertyType = Nullable.GetUnderlyingType(property.Type) ?? property.Type;
                    var convertedValue = Expression.Constant(Convert.ChangeType(condition.Value, propertyType), property.Type);
                    var equality = Expression.Equal(property, convertedValue);
                    var getWhereColumn = Expression.Lambda<Func<T, bool>>(equality, parameter);
                    query = query.Where(getWhereColumn);
                }
            }
            return query;
        }

        protected static IQueryable<T> ApplyDateRangeFilter(IQueryable<T> query, Dictionary<string, DateTime> startDate, Dictionary<string, DateTime> endDate)
        {
            if (startDate != null && startDate.Count != 0 && endDate != null && endDate.Count != 0)
            {
                var startDateKey = startDate.Keys.FirstOrDefault();
                var endDateKey = endDate.Keys.FirstOrDefault();
                if (startDateKey != null && endDateKey != null)
                {
                    query = query.Where(item => EF.Property<DateTime>(item, startDateKey) >= startDate[startDateKey] &&
                                                EF.Property<DateTime>(item, endDateKey) <= endDate[endDateKey]);
                }
            }
            return query;
        }

        protected static IQueryable<T> ApplyOrderByConditions(IQueryable<T> query, Dictionary<string, bool>? orderByConditionsDictionary)
        {
            if (orderByConditionsDictionary != null && orderByConditionsDictionary.Count != 0)
            {
                foreach (var condition in orderByConditionsDictionary)
                {
                    var getOrderColumn = GetOrderByExpression(condition.Key);
                    query = condition.Value ? query.OrderByDescending(getOrderColumn) : query.OrderBy(getOrderColumn);
                }
            }
            return query;
        }

        public async Task<int> Add(T entity, CancellationToken ct)
        {
            await DbSet.AddAsync(entity, ct);
            return await dbContext.SaveChangesAsync(ct);
        }

        public async Task<int> AddRange(List<T> entities, CancellationToken ct)
        {
            await DbSet.AddRangeAsync(entities, ct);
            return await dbContext.SaveChangesAsync(ct);
        }

        protected async Task<int> Update(T entity, CancellationToken ct)
        {
            DbSet.Update(entity);
            return await dbContext.SaveChangesAsync(ct);
        }

        public async Task<int> UpdateRange(List<T> entities, CancellationToken ct)
        {
            DbSet.UpdateRange(entities);
            return await dbContext.SaveChangesAsync(ct);
        }

        public void Remove(T entity)
        {
            DbSet.Remove(entity);
        }
        public async Task SaveChanges(CancellationToken ct)
        {
            await dbContext.SaveChangesAsync(ct);
        }

        public void RemoveRange(IEnumerable<T> entities)
        {
            DbSet.RemoveRange(entities);
        }

        private static Expression<Func<T, bool>> ExecuteWhereClause(object? typedValue, string paramName)
        {
            ParameterExpression parameter = Expression.Parameter(typeof(T));
            return Expression.Lambda<Func<T, bool>>(Expression.Equal(Expression.Property(parameter, paramName), Expression.Constant(typedValue)), parameter);
        }

        private static Expression<Func<T, object>> GetOrderByExpression(string propName)
        {
            ParameterExpression parameter = Expression.Parameter(typeof(T), "x");
            MemberExpression property = Expression.Property(parameter, typeof(T).GetProperty(propName));
            return Expression.Lambda<Func<T, object>>(Expression.Convert(property, typeof(object)), parameter);
        }

        public async Task<T> AddAndReturnEntity(T entity, CancellationToken ct)
        {
            await DbSet.AddAsync(entity);
            await dbContext.SaveChangesAsync(ct);
            return entity;
        }

        public async Task<List<T>> AddAndReturnEntity(List<T> entities, CancellationToken ct)
        {
            await DbSet.AddRangeAsync(entities);
            await dbContext.SaveChangesAsync(ct);
            return entities;
        }

        async Task<int> IMowRepository<T>.AddWithAssociationsAsync<TAssociation>(
        T entity,
        List<int> associationNames,
        Func<T, ICollection<TAssociation>> associationSelector,
        Func<int, Task<TAssociation>> getAssociationFunc,
        CancellationToken ct)
        {
            // Get associations (roles, categories, etc.) based on the names
            var associations = new List<TAssociation>();

            foreach (var name in associationNames)
            {
                var association = await getAssociationFunc(name);
                if (association != null)
                {
                    // Attach the association to the context if it's not already tracked
                    var entry = dbContext.Entry(association);
                    if (entry.State == EntityState.Detached)
                    {
                        dbContext.Attach(association);
                    }

                    associations.Add(association);
                }
            }

            // Set associations to the entity
            var entityAssociations = associationSelector(entity);
            foreach (var association in associations)
            {
                entityAssociations.Add(association);
            }

            // Add the entity to the context
            dbContext.Set<T>().Add(entity);
            return await dbContext.SaveChangesAsync(ct);
        }

        async Task<int> IMowRepository<T>.UpdateWithAssociationsAsync<TAssociation>(
            T entityOld,
            T entity,
            List<int> associationNames,
            Func<T, ICollection<TAssociation>> associationSelector,
            Func<int, Task<TAssociation>> getAssociationFunc,
            Func<TAssociation, int> getAssociationNameFunc, CancellationToken ct)
        {
            // Get current associations from the entity (e.g., current roles in user)
            var currentAssociations = associationSelector(entityOld).ToList();

            // Find existing associations that are no longer in the updated list and remove them
            var associationsToRemove = currentAssociations
                .Where(a => !associationNames.Contains(getAssociationNameFunc(a)))
                .ToList();

            foreach (var association in associationsToRemove)
            {
                associationSelector(entity).Remove(association);  // Remove the role from the user
            }

            // Find new associations that are in the updated list but not in the current associations and add them
            foreach (var name in associationNames)
            {
                if (!currentAssociations.Any(a => getAssociationNameFunc(a) == name))
                {
                    var newAssociation = await getAssociationFunc(name);
                    if (newAssociation != null)
                    {
                        // Attach the new association to the context if it's not already tracked
                        var entry = dbContext.Entry(newAssociation);
                        if (entry.State == EntityState.Detached)
                        {
                            dbContext.Attach(newAssociation);
                        }

                        // Add the new association to the entity (e.g., add a new role to the user)
                        associationSelector(entity).Add(newAssociation);
                    }
                }
            }

            // Update the entity in the context
            dbContext.Set<T>().Update(entity);
            return await dbContext.SaveChangesAsync(ct);
        }
    }
}