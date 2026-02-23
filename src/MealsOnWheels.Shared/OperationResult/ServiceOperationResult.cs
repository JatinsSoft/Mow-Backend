namespace MealsOnWheels.Shared.OperationResult
{
    public sealed class ServiceOperationResult<T>
    {
        public T? Payload { get; set; }
        public string? Error { get; set; }
        public bool Success { get; set; }
        public string? SuccessMessage { get; set; } = string.Empty;
    }

    public sealed class ServiceOperationResult
    {
        private ServiceOperationResult() { }

        public static ServiceOperationResult<T> CreateWithFailure<T>(string error)
            => new ServiceOperationResult<T>
            {
                Error = error,
                Success = false,
                Payload = default
            };

        public static ServiceOperationResult<T> CreateWithSuccess<T>(T result, string? message = null)
            => new ServiceOperationResult<T>
            {
                Payload = result,
                Success = true,
                SuccessMessage = message ?? string.Empty
            };
    }

    public sealed class ServiceOperationPaginatedResult<T, TP>
    {
        public T? Payload { get; set; }
        public TP? Pagination { get; set; }
        public string? Error { get; set; }
        public bool Success { get; set; }
        public string? SuccessMessage { get; set; } = string.Empty;
    }
    public sealed class ServiceOperationPaginatedResult
    {
        private ServiceOperationPaginatedResult() { }

        public static ServiceOperationPaginatedResult<T, TP> CreateWithFailure<T, TP>(string error)
            => new ServiceOperationPaginatedResult<T, TP>
            {
                Error = error,
                Success = false,
                Payload = default,
                Pagination = default
            };

        public static ServiceOperationPaginatedResult<T, TP> CreateWithSuccess<T, TP>(T result, TP pagination, string? message = null)
            => new ServiceOperationPaginatedResult<T, TP>
            {
                Payload = result,
                Pagination = pagination,
                Success = true,
                SuccessMessage = message ?? string.Empty
            };
    }
}
