namespace Api.Common.Errors;

public static class ErrorMessages
{
    public const string BadRequest = "La solicitud no es válida.";

    public const string Unauthorized = "No autorizado.";

    public const string Forbidden = "No tienes permisos para realizar esta operación.";

    public const string NotFound = "El recurso solicitado no existe.";

    public const string Conflict = "La operación entra en conflicto con el estado actual del recurso.";

    public const string UnprocessableEntity = "No se pudo procesar la solicitud.";

    public const string Timeout = "La operación tardó demasiado tiempo. Intenta de nuevo.";

    public const string InternalServerError = "Ocurrió un error inesperado. Intenta de nuevo más tarde.";
}
