using Domain;
using Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace Application;

internal static class UpitiKompozicije
{
    internal static async Task<Kompozicija> Nadji(this BibliotekaContext context, int id, CancellationToken ct) =>
        await context.Kompozicije.Include(x => x.Aranzmani).SingleOrDefaultAsync(x => x.Id == id, ct)
        ?? throw new KeyNotFoundException("Kompozicija nije pronađena.");
}
