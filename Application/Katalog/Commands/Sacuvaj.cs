using Domain;
using Infrastructure;
using MediatR;
using Microsoft.EntityFrameworkCore;
using FluentValidation;

namespace Application;

public record Sacuvaj(int? Id, Djelo Podaci, int Autor) : IRequest<int>;

public class SacuvajHandler : IRequestHandler<Sacuvaj, int>
{
    private readonly BibliotekaContext context;
    private readonly IValidator<Djelo> validator;
    private readonly KesKataloga kes;

    public SacuvajHandler(BibliotekaContext context, IValidator<Djelo> validator, KesKataloga kes)
    {
        this.context = context;
        this.validator = validator;
        this.kes = kes;
    }

    public async Task<int> Handle(Sacuvaj request, CancellationToken cancellationToken)
    {
        var podaci = request.Podaci;
        await validator.ValidateAndThrowAsync(podaci, cancellationToken);
        if (!await context.Kompozitori.AnyAsync(x => x.Id == podaci.KompozitorId, cancellationToken))
            throw new ArgumentException("Nepoznat kompozitor.");
        var instrumentIds = podaci.Aranzmani.Select(x => x.InstrumentId).Distinct().ToArray();
        if (await context.Instrumenti.CountAsync(x => instrumentIds.Contains(x.Id), cancellationToken) != instrumentIds.Length)
            throw new ArgumentException("Nepoznat instrument.");

        Kompozicija kompozicija;
        if (request.Id.HasValue)
        {
            kompozicija = await context.Nadji(request.Id.Value, cancellationToken);
            kompozicija.Naziv = podaci.Naziv.Trim();
            kompozicija.Opis = podaci.Opis.Trim();
        }
        else
        {
            kompozicija = new Kompozicija
            {
                Naziv = podaci.Naziv.Trim(),
                Opis = podaci.Opis.Trim(),
                KorisnikId = request.Autor
            };
            context.Kompozicije.Add(kompozicija);
        }

        kompozicija.KompozitorId = podaci.KompozitorId;
        UskladiAranzmane(kompozicija, podaci.Aranzmani);

        await context.SaveChangesAsync(cancellationToken);
        kes.Ocisti();
        return kompozicija.Id;
    }

    private static void UskladiAranzmane(Kompozicija kompozicija, List<Verzija> verzije)
    {
        // Forma šalje sve verzije koje treba da ostanu u katalogu.
        var zadrzani = verzije.Where(v => v.Id != 0).Select(v => v.Id).ToList();
        if (zadrzani.Distinct().Count() != zadrzani.Count)
            throw new ArgumentException("Isti aranžman je poslat više puta.");

        kompozicija.Aranzmani.RemoveAll(a => !zadrzani.Contains(a.Id));

        foreach (var verzija in verzije)
        {
            Aranzman aranzman;
            if (verzija.Id == 0)
            {
                aranzman = new Aranzman
                {
                    NazivVerzije = verzija.NazivVerzije.Trim(),
                    NivoTezine = verzija.NivoTezine
                };
                kompozicija.Aranzmani.Add(aranzman);
            }
            else
            {
                aranzman = kompozicija.Aranzmani.SingleOrDefault(a => a.Id == verzija.Id)
                    ?? throw new ArgumentException("Aranžman ne pripada ovoj kompoziciji.");
                aranzman.NazivVerzije = verzija.NazivVerzije.Trim();
                aranzman.NivoTezine = verzija.NivoTezine;
            }

            aranzman.InstrumentId = verzija.InstrumentId;
            aranzman.PutanjaDoNota = verzija.PutanjaDoNota;
        }
    }
}
