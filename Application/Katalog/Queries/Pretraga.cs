using Infrastructure;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application;

public record Pretraga(string? Tekst, int? InstrumentId, string? Nivo, bool BezKesa = false) : IRequest<Rezultat>;

public class PretragaHandler : IRequestHandler<Pretraga, Rezultat>
{
    private readonly BibliotekaContext context;
    private readonly KesKataloga kes;

    public PretragaHandler(BibliotekaContext context, KesKataloga kes)
    {
        this.context = context;
        this.kes = kes;
    }

    public async Task<Rezultat> Handle(Pretraga request, CancellationToken cancellationToken)
    {
        var kljuc = new Kljuc(request.Tekst?.Trim().ToUpperInvariant() ?? "", request.InstrumentId, request.Nivo?.Trim() ?? "");
        if (kljuc.Tekst.Length > 120 || kljuc.InstrumentId is <= 0 || (kljuc.Nivo != "" && !Pravila.Nivoi.Contains(kljuc.Nivo)))
            throw new ArgumentException("Neispravan filter pretrage.");

        if (request.BezKesa)
        {
            var stavke = await UcitajIzBaze(kljuc, cancellationToken);
            return new Rezultat(stavke, "BYPASS");
        }

        return await kes.Procitaj(kljuc, () => UcitajIzBaze(kljuc, cancellationToken), cancellationToken);
    }

    private async Task<List<Stavka>> UcitajIzBaze(Kljuc kljuc, CancellationToken cancellationToken)
    {
        var upit = context.Aranzmani.AsNoTracking();
        if (kljuc.Tekst != "")
            upit = upit.Where(a => a.Kompozicija.Naziv.ToUpper().Contains(kljuc.Tekst) ||
            (a.Kompozicija.Kompozitor.Ime + " " + a.Kompozicija.Kompozitor.Prezime).ToUpper().Contains(kljuc.Tekst));
        if (kljuc.InstrumentId != null)
            upit = upit.Where(a => a.InstrumentId == kljuc.InstrumentId);
        if (kljuc.Nivo != "")
            upit = upit.Where(a => a.NivoTezine == kljuc.Nivo);
        return await upit.OrderBy(a => a.Kompozicija.Naziv).ThenBy(a => a.Id)
            .Select(a => new Stavka(a.Id, a.KompozicijaId, a.Kompozicija.Naziv,
                a.Kompozicija.Kompozitor.Ime + " " + a.Kompozicija.Kompozitor.Prezime,
                a.Instrument.Naziv, a.NivoTezine, a.NazivVerzije, a.PutanjaDoNota != null)).ToListAsync(cancellationToken);
    }
}
