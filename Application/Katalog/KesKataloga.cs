using Microsoft.Extensions.Caching.Memory;

namespace Application;

public record Kljuc(string Tekst, int? InstrumentId, string Nivo);

public sealed class KesKataloga : IDisposable
{
    private readonly MemoryCache kes = new(new MemoryCacheOptions { SizeLimit = 500 });
    // Ograničen broj brava sprečava rast kolekcije za proizvoljan unos pretrage.
    private readonly SemaphoreSlim[] brave = Enumerable.Range(0, 64).Select(_ => new SemaphoreSlim(1, 1)).ToArray();
    private readonly object kontrola = new();
    private long generacija;

    public void Ocisti()
    {
        lock (kontrola)
        {
            generacija++;
            kes.Clear();
        }
    }

    public async Task<Rezultat> Procitaj(Kljuc kljuc, Func<Task<List<Stavka>>> ucitaj, CancellationToken ct)
    {
        if (kes.TryGetValue(kljuc, out List<Stavka>? pogodak) && pogodak != null)
            return new Rezultat(pogodak, "HIT");

        var brava = brave[(int)((uint)kljuc.GetHashCode() % brave.Length)];
        await brava.WaitAsync(ct);
        try
        {
            // Dok smo čekali, drugi zahtjev je možda već učitao podatke.
            if (kes.TryGetValue(kljuc, out pogodak) && pogodak != null)
                return new Rezultat(pogodak, "HIT");

            long pocetak;
            lock (kontrola) pocetak = generacija;
            var lista = await ucitaj();
            // Upit započet prije izmjene ne smije ponovo popuniti očišćeni keš.
            lock (kontrola)
                if (pocetak == generacija)
                    kes.Set(kljuc, lista, new MemoryCacheEntryOptions()
                        .SetSize(1).SetAbsoluteExpiration(TimeSpan.FromMinutes(2)));
            return new(lista, "MISS");
        }
        finally
        {
            brava.Release();
        }
    }
    public void Dispose() => kes.Dispose();
}
