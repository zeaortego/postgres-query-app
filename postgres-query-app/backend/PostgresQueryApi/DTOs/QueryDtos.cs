namespace PostgresQueryApi.DTOs;

public class SavedQueryDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string QueryText { get; set; } = string.Empty;
    public int? ConnectionProfileId { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

public class UpsertSavedQueryDto
{
    public string Name { get; set; } = string.Empty;
    public string QueryText { get; set; } = string.Empty;
    public int? ConnectionProfileId { get; set; }
}

// Petición para ejecutar una query contra un perfil de conexión ya guardado.
public class ExecuteQueryRequest
{
    public int ConnectionProfileId { get; set; }
    public string QueryText { get; set; } = string.Empty;
    public int MaxRows { get; set; } = 500;
}

public class QueryResultDto
{
    public bool Success { get; set; }
    public string? Error { get; set; }
    public List<string> Columns { get; set; } = new();
    public List<Dictionary<string, object?>> Rows { get; set; } = new();
    public int RowCount { get; set; }
    public long ElapsedMs { get; set; }
}
