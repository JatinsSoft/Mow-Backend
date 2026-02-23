using System.Linq.Expressions;

namespace MealsOnWheels.Data.IRepository.UserManagement
{
    public interface IMowRepository<T> where T : class
    {
        Task<T> GetFirstOrDefault(Expression<Func<T, bool>> filter, CancellationToken ct, string? includeProperties = null);
        Task<List<T>> GetAll(Models.Master.CustomData? customData, CancellationToken ct, string? includeProperties = null);
        Task<List<T>> GetAll(CancellationToken ct, string? includeProperties = null);
        Task<List<T>> GetAll(CancellationToken ct, string? includeProperties, string? whereCondition, object? whereConditionValue);
        Task<List<T>> GetAll(CancellationToken ct, string? includeProperties, string? whereCondition, object? whereConditionValue, string? orderBy, bool isOrderByDesc = false);
        Task<List<T>> GetAll(CancellationToken ct, string? includeProperties, Dictionary<string, object>? whereConditionsDictionary, Dictionary<string, DateTime> startDate = null!, Dictionary<string, DateTime> endDate = null!);
        Task<List<T>> GetAll(CancellationToken ct, string? includeProperties, Dictionary<string, object>? whereConditionsDictionary, Dictionary<string, bool>? orderByConditionsDictionary, Dictionary<string, DateTime> startDate = null!, Dictionary<string, DateTime> endDate = null!);
        Task<int> Add(T entity, CancellationToken ct);
        Task<int> AddRange(List<T> entities, CancellationToken ct);
        Task<int> UpdateRange(List<T> entities, CancellationToken ct);
        void Remove(T entity);
        void RemoveRange(IEnumerable<T> entities);
        Task<T> AddAndReturnEntity(T entity, CancellationToken ct);
        Task<List<T>> AddAndReturnEntity(List<T> entities, CancellationToken ct);
        Task<int> AddWithAssociationsAsync<TAssociation>(T entity, List<int> associationNames,
                                                   Func<T, ICollection<TAssociation>> associationSelector,
                                                   Func<int, Task<TAssociation>> getAssociationFunc, CancellationToken ct);

        Task<int> UpdateWithAssociationsAsync<TAssociation>(T entityOld, T entity, List<int> associationNames,
                                                    Func<T, ICollection<TAssociation>> associationSelector,
                                                    Func<int, Task<TAssociation>> getAssociationFunc,
                                                    Func<TAssociation, int> getAssociationNameFunc, CancellationToken ct);
    }
}
