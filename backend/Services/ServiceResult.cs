namespace backend.Services
{
    public enum ServiceError { None, Validation, Forbidden, NotFound, Conflict }

    public record ServiceResult<T>(T? Value, ServiceError Error, string? Message)
    {
        public bool IsSuccess => Error == ServiceError.None;

        public static ServiceResult<T> Ok(T value) => new(value, ServiceError.None, null);
        public static ServiceResult<T> Invalid(string message) => new(default, ServiceError.Validation, message);
        public static ServiceResult<T> Forbidden(string message) => new(default, ServiceError.Forbidden, message);
        public static ServiceResult<T> NotFound(string message) => new(default, ServiceError.NotFound, message);
        public static ServiceResult<T> Conflict(string message) => new(default, ServiceError.Conflict, message);
    }
}