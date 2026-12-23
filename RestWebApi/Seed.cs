using Domain;
using Infrastructure;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

public static class Seed
{
    public static async Task Pokreni(IServiceProvider sp)
    {
        var db = sp.GetRequiredService<BibliotekaContext>();
        await db.Database.MigrateAsync();
        var users = sp.GetRequiredService<UserManager<Korisnik>>();
        var roles = sp.GetRequiredService<RoleManager<IdentityRole<int>>>();
        static void Provjeri(IdentityResult r)
        {
            if (!r.Succeeded) throw new InvalidOperationException(string.Join(", ", r.Errors.Select(e => e.Description)));
        }
        foreach (var role in new[] { "Admin", "Ucenik" })
        {
            if (!await roles.RoleExistsAsync(role)) Provjeri(await roles.CreateAsync(new(role)));
            var email = role.ToLowerInvariant() + "@skola.test";
            var u = await users.FindByEmailAsync(email);
            if (u == null)
            {
                u = new Korisnik { Email = email, UserName = email };
                Provjeri(await users.CreateAsync(u, role + "!2026"));
            }
            if (!await users.IsInRoleAsync(u, role)) Provjeri(await users.AddToRoleAsync(u, role));
        }
        if (await db.Instrumenti.AnyAsync()) return;
        var admin = (await users.FindByEmailAsync("admin@skola.test"))!;
        var p = new Instrument { Naziv = "Klavir" };
        var g = new Instrument { Naziv = "Gitara" };
        var b = new Kompozitor { Ime = "Ludwig van", Prezime = "Beethoven" };
        var m = new Kompozitor { Ime = "Wolfgang Amadeus", Prezime = "Mozart" };
        var j = new Kompozitor { Ime = "Johann Sebastian", Prezime = "Bach" };
        var c = new Kompozitor { Ime = "Frédéric", Prezime = "Chopin" };
        var t = new Kompozitor { Ime = "Francisco", Prezime = "Tárrega" };
        Aranzman V(Instrument i, string nivo, string naziv) => new() { Instrument = i, NivoTezine = nivo, NazivVerzije = naziv };
        void Dodaj(Kompozitor autor, string naziv, string opis, params Aranzman[] verzije) =>
            db.Kompozicije.Add(new() { Naziv = naziv, Opis = opis, Kompozitor = autor, Korisnik = admin, Aranzmani = [.. verzije] });
        Dodaj(b, "Oda radosti", "Tema iz završnog stava Devete simfonije. Za rad na ravnomjernom pulsu i oblikovanju fraze.",
            V(p, "Početni", "Melodija za desnu ruku"), V(g, "Srednji", "Tema s pratnjom"));
        Dodaj(b, "Za Elizu", "Bagatela u a-molu. Posebnu pažnju posveti prelazima između fraza.",
            V(p, "Početni", "Uvodna tema"), V(p, "Srednji", "Cijela bagatela"));
        Dodaj(j, "Preludij u C-duru", "Prvi preludij iz Dobro temperovanog klavira, BWV 846.",
            V(p, "Srednji", "Solo klavir"), V(g, "Napredni", "Transkripcija za gitaru"));
        Dodaj(m, "Mala noćna muzika", "Serenada u G-duru, K. 525. U ovoj verziji obrađuje se prvi stav.",
            V(g, "Početni", "Glavna tema"), V(p, "Srednji", "Allegro"));
        Dodaj(c, "Nokturno u Es-duru", "Opus 9, broj 2. Vježba za vođenje melodije iznad ujednačene pratnje.",
            V(p, "Napredni", "Solo klavir"));
        Dodaj(t, "Lágrima", "Kratki preludij za gitaru u dva kontrastna dijela.", V(g, "Srednji", "Solo gitara"));
        Dodaj(t, "Recuerdos de la Alhambra", "Koncertna studija za gitaru koja zahtijeva ujednačen tremolo.",
            V(g, "Napredni", "Koncertna verzija"));
        Dodaj(j, "Bure u e-molu", "Stilizovani ples iz suite BWV 996.", V(g, "Srednji", "Dvoglasna verzija"));
        await db.SaveChangesAsync();
    }
}
