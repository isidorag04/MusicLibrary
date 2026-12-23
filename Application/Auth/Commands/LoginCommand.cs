using Domain;
using Infrastructure.Services;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace Application.Auth.Commands;

public class LoginCommand : IRequest<LoginResult?>
{
    public required string Email { get; set; }
    public required string Lozinka { get; set; }
}

public record LoginResult(string Token, string Uloga);

public class LoginCommandHandler : IRequestHandler<LoginCommand, LoginResult?>
{
    private readonly UserManager<Korisnik> userManager;
    private readonly IJwtService jwtService;

    public LoginCommandHandler(UserManager<Korisnik> userManager, IJwtService jwtService)
    {
        this.userManager = userManager;
        this.jwtService = jwtService;
    }
    


    public async Task<LoginResult?> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var korisnik = await userManager.FindByEmailAsync(request.Email.Trim());
        if (korisnik == null || !await userManager.CheckPasswordAsync(korisnik, request.Lozinka))
            return null;

        var uloge = await userManager.GetRolesAsync(korisnik);
        var uloga = uloge.Single();
        var token = jwtService.GenerateToken(korisnik.Id, uloga);
        return new LoginResult(token, uloga);
    }
}
