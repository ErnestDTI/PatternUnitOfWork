namespace UnitOfWork.Exceptions;

public class BusinessException : Exception
{
    public string ErrorCode { get; }
    public int StatusCode { get; }

    // Constructor básico
    public BusinessException(string message)
        : base(message)
    {
        StatusCode = 400; // Bad Request por defecto
    }

    // Constructor con código de error
    public BusinessException(string message, string errorCode)
        : base(message)
    {
        ErrorCode = errorCode;
        StatusCode = 400;
    }

    // Constructor con código de error y status code personalizado
    public BusinessException(string message, string errorCode, int statusCode)
        : base(message)
    {
        ErrorCode = errorCode;
        StatusCode = statusCode;
    }

    // Constructor con inner exception
    public BusinessException(string message, Exception innerException)
        : base(message, innerException)
    {
        StatusCode = 400;
    }
}