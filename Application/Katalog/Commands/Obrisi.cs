using Infrastructure;
using MediatR;

namespace Application;

public record Obrisi(int Id) : IRequest;

public class ObrisiHandler : IRequestHandler<Obrisi>
{
    private readonly BibliotekaContext context;
    private readonly KesKataloga kes;

    public ObrisiHandler(BibliotekaContext context, KesKataloga kes)
    {
        this.context = context;
        this.kes = kes;
    }

    public async Task Handle(Obrisi request, CancellationToken cancellationToken)
    {
        context.Kompozicije.Remove(await context.Nadji(request.Id, cancellationToken));
        await context.SaveChangesAsync(cancellationToken);
        kes.Ocisti();
    }
}
