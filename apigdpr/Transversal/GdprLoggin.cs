using apigdpr.Domain;

namespace apigdpr.Transversal;

public static partial class GdprLoggin
{
    [LoggerMessage(LogLevel.Information, "Cliente creado")]
    public static partial void LogInfoClienteCreado(this ILogger logger, [LogProperties] Cliente data);
}