using System.Text.RegularExpressions;

namespace PostgresQueryApi.Services;

public interface IQueryValidator
{
    (bool IsValid, string? Error) Validate(string query);
}

// Primera línea de defensa contra queries destructivas. La segunda línea (la que
// realmente importa) es que PostgresQueryService abre una transacción READ ONLY
// en Postgres antes de ejecutar cualquier cosa, así que aunque algo se cuele aquí,
// la base de datos lo rechaza igual.
public class QueryValidator : IQueryValidator
{
    private static readonly string[] ForbiddenKeywords =
    {
        "INSERT", "UPDATE", "DELETE", "DROP", "ALTER", "CREATE", "TRUNCATE",
        "GRANT", "REVOKE", "EXECUTE", "CALL", "COPY", "VACUUM", "MERGE",
        "REINDEX", "CLUSTER", "REFRESH", "LOCK", "COMMENT", "SECURITY",
        "DO", "LISTEN", "NOTIFY", "UNLISTEN"
    };

    public (bool IsValid, string? Error) Validate(string query)
    {
        if (string.IsNullOrWhiteSpace(query))
            return (false, "La query no puede estar vacía.");

        var trimmed = query.Trim();

        // Permitimos un único ';' al final, nada de múltiples sentencias.
        var withoutTrailingSemicolon = trimmed.TrimEnd(';', ' ', '\n', '\r', '\t');
        if (withoutTrailingSemicolon.Contains(';'))
            return (false, "Solo se permite ejecutar una sentencia por vez (no se permiten ';' en medio de la query).");

        // Debe empezar con SELECT o WITH (CTE que termina en SELECT).
        if (!Regex.IsMatch(withoutTrailingSemicolon, @"^\s*(SELECT|WITH)\b", RegexOptions.IgnoreCase))
            return (false, "Solo se permiten queries SELECT.");

        // "SELECT ... INTO tabla" crea una tabla nueva: no está permitido.
        if (Regex.IsMatch(withoutTrailingSemicolon, @"\bSELECT\b[\s\S]*?\bINTO\b", RegexOptions.IgnoreCase))
            return (false, "No se permite 'SELECT INTO' (crea tablas).");

        foreach (var keyword in ForbiddenKeywords)
        {
            if (Regex.IsMatch(withoutTrailingSemicolon, $@"\b{keyword}\b", RegexOptions.IgnoreCase))
                return (false, $"La palabra clave '{keyword}' no está permitida.");
        }

        return (true, null);
    }
}
