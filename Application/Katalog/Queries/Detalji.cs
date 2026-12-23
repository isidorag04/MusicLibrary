using Infrastructure;
using MediatR;

namespace Application;

public record Detalji(int Id) : IRequest<Djelo>;

public class DetaljiHandler : IRequestHandler<Detalji, Djelo>
{
    private readonly BibliotekaContext context;
    
    public DetaljiHandler(BibliotekaContext context)
    {
        this.context = context;
    }

    public async Task<Djelo> Handle(Detalji request, CancellationToken cancellationToken)
    {
        var kompozicija = await context.Nadji(request.Id, cancellationToken);
        return new(kompozicija.Naziv, kompozicija.Opis, kompozicija.KompozitorId, kompozicija.Aranzmani.OrderBy(a => a.Id)
            .Select(a => new Verzija(a.Id, a.NazivVerzije, a.InstrumentId, a.NivoTezine, a.PutanjaDoNota)).ToList());
    }
}
