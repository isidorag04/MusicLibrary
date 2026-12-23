namespace Infrastructure.Services;

public interface IJwtService
{
    string GenerateToken(int korisnikId, string uloga);
}
