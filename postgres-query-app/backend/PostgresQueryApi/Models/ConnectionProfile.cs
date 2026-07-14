namespace PostgresQueryApi.Models;

// Perfil de conexión guardado. La contraseña nunca se guarda en texto plano:
// se cifra con EncryptionService antes de persistirse.
public class ConnectionProfile
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Host { get; set; } = string.Empty;
    public int Port { get; set; } = 5432;
    public string Database { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string EncryptedPassword { get; set; } = string.Empty;
    public bool UseSsl { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
