namespace MoviesLog.Domain.Common
{
    public class OperationResult<T>
    {
        public bool Success { get; private set; }
        public string Message { get; private set; }
        public T? Data { get; private set; }

        private OperationResult(bool success, string message, T? data = default)
        {
            Success = success;
            Message = message;
            Data = data;
        }

        public static OperationResult<T> Ok(T? data = default, string message = "Operación completada correctamente")
        {
            return new OperationResult<T>(true, message, data);
        }

        public static OperationResult<T> Fail(string message)
        {
            return new OperationResult<T>(false, message);
        }

        public override string ToString()
        {
            return $"Success: {Success}, Message: {Message}, Data: {(Data == null ? "null" : Data.ToString())}";
        }
    }
}
