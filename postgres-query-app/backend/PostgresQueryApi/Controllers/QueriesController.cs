using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PostgresQueryApi.Data;
using PostgresQueryApi.DTOs;
using PostgresQueryApi.Models;
using PostgresQueryApi.Services;

namespace PostgresQueryApi.Controllers;

[ApiController]
[Route("api/queries")]
public class QueriesController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly IEncryptionService _encryption;
    private readonly IPostgresQueryService _queryService;

    public QueriesController(AppDbContext db, IEncryptionService encryption, IPostgresQueryService queryService)
    {
        _db = db;
        _encryption = encryption;
        _queryService = queryService;
    }

    private static SavedQueryDto ToDto(SavedQuery q) => new()
    {
        Id = q.Id,
        Name = q.Name,
        QueryText = q.QueryText,
        ConnectionProfileId = q.ConnectionProfileId,
        CreatedAt = q.CreatedAt,
        UpdatedAt = q.UpdatedAt,
    };

    [HttpGet]
    public async Task<ActionResult<List<SavedQueryDto>>> GetAll()
    {
        var queries = await _db.SavedQueries.OrderByDescending(q => q.UpdatedAt).ToListAsync();
        return queries.Select(ToDto).ToList();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<SavedQueryDto>> GetById(int id)
    {
        var query = await _db.SavedQueries.FindAsync(id);
        if (query is null) return NotFound();
        return ToDto(query);
    }

    [HttpPost]
    public async Task<ActionResult<SavedQueryDto>> Create(UpsertSavedQueryDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Name) || string.IsNullOrWhiteSpace(dto.QueryText))
            return BadRequest("Name y QueryText son obligatorios.");

        var query = new SavedQuery
        {
            Name = dto.Name,
            QueryText = dto.QueryText,
            ConnectionProfileId = dto.ConnectionProfileId,
        };

        _db.SavedQueries.Add(query);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = query.Id }, ToDto(query));
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<SavedQueryDto>> Update(int id, UpsertSavedQueryDto dto)
    {
        var query = await _db.SavedQueries.FindAsync(id);
        if (query is null) return NotFound();

        query.Name = dto.Name;
        query.QueryText = dto.QueryText;
        query.ConnectionProfileId = dto.ConnectionProfileId;
        query.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();
        return ToDto(query);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var query = await _db.SavedQueries.FindAsync(id);
        if (query is null) return NotFound();

        _db.SavedQueries.Remove(query);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    // Ejecuta una query ad-hoc (no necesita estar guardada) contra un perfil de conexión.
    [HttpPost("execute")]
    public async Task<ActionResult<QueryResultDto>> Execute(ExecuteQueryRequest request)
    {
        var profile = await _db.ConnectionProfiles.FindAsync(request.ConnectionProfileId);
        if (profile is null)
            return NotFound(new QueryResultDto { Success = false, Error = "Perfil de conexión no encontrado." });

        var password = _encryption.Decrypt(profile.EncryptedPassword);
        var maxRows = request.MaxRows is > 0 and <= 5000 ? request.MaxRows : 500;
        var result = await _queryService.ExecuteAsync(profile, password, request.QueryText, maxRows);
        return Ok(result);
    }
}
