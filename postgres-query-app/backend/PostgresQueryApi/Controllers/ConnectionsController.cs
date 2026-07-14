using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PostgresQueryApi.Data;
using PostgresQueryApi.DTOs;
using PostgresQueryApi.Models;
using PostgresQueryApi.Services;

namespace PostgresQueryApi.Controllers;

[ApiController]
[Route("api/connections")]
public class ConnectionsController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly IEncryptionService _encryption;
    private readonly IPostgresQueryService _queryService;

    public ConnectionsController(AppDbContext db, IEncryptionService encryption, IPostgresQueryService queryService)
    {
        _db = db;
        _encryption = encryption;
        _queryService = queryService;
    }

    private static ConnectionProfileDto ToDto(ConnectionProfile p) => new()
    {
        Id = p.Id,
        Name = p.Name,
        Host = p.Host,
        Port = p.Port,
        Database = p.Database,
        Username = p.Username,
        UseSsl = p.UseSsl,
    };

    [HttpGet]
    public async Task<ActionResult<List<ConnectionProfileDto>>> GetAll()
    {
        var profiles = await _db.ConnectionProfiles.OrderBy(p => p.Name).ToListAsync();
        return profiles.Select(ToDto).ToList();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ConnectionProfileDto>> GetById(int id)
    {
        var profile = await _db.ConnectionProfiles.FindAsync(id);
        if (profile is null) return NotFound();
        return ToDto(profile);
    }

    [HttpPost]
    public async Task<ActionResult<ConnectionProfileDto>> Create(CreateConnectionProfileDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Name) || string.IsNullOrWhiteSpace(dto.Host) || string.IsNullOrWhiteSpace(dto.Database))
            return BadRequest("Name, Host y Database son obligatorios.");

        var profile = new ConnectionProfile
        {
            Name = dto.Name,
            Host = dto.Host,
            Port = dto.Port,
            Database = dto.Database,
            Username = dto.Username,
            EncryptedPassword = _encryption.Encrypt(dto.Password ?? string.Empty),
            UseSsl = dto.UseSsl,
        };

        _db.ConnectionProfiles.Add(profile);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = profile.Id }, ToDto(profile));
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<ConnectionProfileDto>> Update(int id, UpdateConnectionProfileDto dto)
    {
        var profile = await _db.ConnectionProfiles.FindAsync(id);
        if (profile is null) return NotFound();

        profile.Name = dto.Name;
        profile.Host = dto.Host;
        profile.Port = dto.Port;
        profile.Database = dto.Database;
        profile.Username = dto.Username;
        profile.UseSsl = dto.UseSsl;
        if (!string.IsNullOrEmpty(dto.Password))
            profile.EncryptedPassword = _encryption.Encrypt(dto.Password);

        await _db.SaveChangesAsync();
        return ToDto(profile);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var profile = await _db.ConnectionProfiles.FindAsync(id);
        if (profile is null) return NotFound();

        _db.ConnectionProfiles.Remove(profile);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpPost("{id}/test")]
    public async Task<ActionResult> TestConnection(int id)
    {
        var profile = await _db.ConnectionProfiles.FindAsync(id);
        if (profile is null) return NotFound();

        var password = _encryption.Decrypt(profile.EncryptedPassword);
        var (success, error) = await _queryService.TestConnectionAsync(profile, password);
        return Ok(new { success, error });
    }
}
