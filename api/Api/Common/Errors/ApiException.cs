using System.Net;

namespace Api.Common.Errors;

public class ApiException : Exception
{
    public ApiException(HttpStatusCode statusCode, string message, Exception? innerException = null)
        : base(message, innerException)
    {
        StatusCode = statusCode;
    }

    public HttpStatusCode StatusCode { get; }

    public static ApiException BadRequest(string message = ErrorMessages.BadRequest)
        => new(HttpStatusCode.BadRequest, message);

    public static ApiException Unauthorized(string message = ErrorMessages.Unauthorized)
        => new(HttpStatusCode.Unauthorized, message);

    public static ApiException Forbidden(string message = ErrorMessages.Forbidden)
        => new(HttpStatusCode.Forbidden, message);

    public static ApiException NotFound(string message = ErrorMessages.NotFound)
        => new(HttpStatusCode.NotFound, message);

    public static ApiException Conflict(string message = ErrorMessages.Conflict)
        => new(HttpStatusCode.Conflict, message);

    public static ApiException UnprocessableEntity(string message = ErrorMessages.UnprocessableEntity)
        => new(HttpStatusCode.UnprocessableEntity, message);
}
