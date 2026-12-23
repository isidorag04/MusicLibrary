using Infrastructure;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application;

public record Sifarnici : IRequest<Izbor>;

public class SifarniciHandler : IRequestHandler<Sifarnici, Izbor>
{
    private readonly BibliotekaContext context;

    public SifarniciHandler(BibliotekaContext context)
    {
        this.context = context;
    }

    public async Task<Izbor> Handle(Sifarnici request, CancellationToken cancellationToken) => new(
        await context.Kompozitori.OrderBy(x => x.Prezime).Select(x => new Opcija(x.Id, x.Ime + " " + x.Prezime)).ToListAsync(cancellationToken),
        await context.Instrumenti.OrderBy(x => x.Id).Select(x => new Opcija(x.Id, x.Naziv)).ToListAsync(cancellationToken), Pravila.Nivoi);
}
