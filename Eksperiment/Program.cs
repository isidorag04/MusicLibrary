using System.Diagnostics;
using System.Net.Http.Json;
using System.Text.Json.Nodes;
using System.Globalization;
using System.Net;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
using var h = new HttpClient { BaseAddress = new Uri("http://localhost:5177/api/") };
void Test(bool ok, string opis)
{
    if (!ok) throw new Exception(opis);
}
async Task Login(string ime)
{
    var r = await h.PostAsJsonAsync("prijava", new { email = ime.ToLowerInvariant() + "@skola.test", lozinka = ime + "!2026" });
    h.DefaultRequestHeaders.Authorization = new("Bearer", (await r.Content.ReadFromJsonAsync<JsonObject>())!["token"]!.GetValue<string>());
}
Test((await h.GetAsync("aranzmani")).StatusCode == HttpStatusCode.Unauthorized, "401");
await Login("Ucenik");
Test((await h.PostAsync("kes/ocisti", null)).StatusCode == HttpStatusCode.Forbidden, "403");
await Login("Admin");
var sif = (await h.GetFromJsonAsync<JsonObject>("sifarnici"))!;
int Instrument(string ime) => sif["instrumenti"]!.AsArray().Single(x => x!["naziv"]!.ToString() == ime)!["id"]!.GetValue<int>();
var put = $"aranzmani?instrumentId={Instrument("Klavir")}&nivo=Po%C4%8Detni";
async Task Ocisti() => (await h.PostAsync("kes/ocisti", null)).EnsureSuccessStatusCode();
async Task<(string izvor, string tijelo, double ms)> Get(string url)
{
    var sat = Stopwatch.StartNew();
    using var r = await h.GetAsync(url);
    var tijelo = await r.Content.ReadAsStringAsync();
    sat.Stop();
    r.EnsureSuccessStatusCode();
    return (r.Headers.GetValues("X-Cache").Single(), tijelo, sat.Elapsed.TotalMilliseconds);
}
var rezultat = new List<string> { "krug,rezim,p95_ms,baza,hit,zahtjevi" };
var sirovo = new List<string> { "krug,rezim,redni_broj,ms,izvor" };
var original = (await Get(put)).tijelo;
Test(JsonNode.Parse(original)!.AsArray().Count > 0, "Nema rezultata.");
for (int i = 0; i < 50; i++) { await Get(put + "&bezKesa=true"); await Get(put); }
for (int krug = 1; krug <= 3; krug++)
{
    foreach (bool bez in krug == 2 ? new[] { false, true } : new[] { true, false })
    {
        await Ocisti();
        var vremena = new List<double>();
        int baza = 0;
        string rezim = bez ? "bez" : "sa";
        for (int i = 1; i <= 1000; i++)
        {
            var r = await Get(put + (bez ? "&bezKesa=true" : ""));
            Test(r.tijelo == original, "Različit sadržaj.");
            Test(r.izvor == (bez ? "BYPASS" : i == 1 ? "MISS" : "HIT"), $"Neočekivan izvor {krug} {i} {r.izvor} {bez}");
            if (r.izvor != "HIT") baza++;
            vremena.Add(r.ms);
            sirovo.Add($"{krug},{rezim},{i},{r.ms:F6},{r.izvor}");
        }
        vremena.Sort();
        rezultat.Add($"{krug},{rezim},{vremena[949]:F4},{baza},{1000 - baza},1000");
        Console.WriteLine(rezultat.Last());
    }
    await Ocisti();
    var grupa = await Task.WhenAll(Enumerable.Range(0, 20).Select(_ => Get(put)));
    Test(grupa.Count(x => x.izvor == "MISS") == 1 && grupa.All(x => x.tijelo == original), "Istovremeni zahtjevi.");
    Test((await Get(put.Replace($"={Instrument("Klavir")}&", $"={Instrument("Gitara")}&"))).izvor == "MISS", "Drugi ključ.");
    var kopija = (await h.GetFromJsonAsync<JsonObject>("kompozicije/" + JsonNode.Parse(original)![0]!["kompozicijaId"]))!;
    foreach (var v in kopija["aranzmani"]!.AsArray()) v!["id"] = 0;
    kopija["naziv"] = "Test" + Guid.NewGuid().ToString("N");
    var post = await h.PostAsJsonAsync("kompozicije", kopija);
    Test(post.StatusCode == HttpStatusCode.Created, "Kreiranje.");
    string url = "kompozicije/" + (await post.Content.ReadFromJsonAsync<JsonObject>())!["id"];
    try
    {
        Test((await Get(put)).izvor == "MISS", "POST invalidacija.");
        var d = (await h.GetFromJsonAsync<JsonObject>(url))!;
        var nova = d["naziv"] + "Novo";
        d["naziv"] = nova;
        (await h.PutAsJsonAsync(url, d)).EnsureSuccessStatusCode();
        var nakon = await Get(put);
        Test(nakon.izvor == "MISS" && nakon.tijelo.Contains(nova) && (await Get(put)).izvor == "HIT", "Svježina.");
        d["aranzmani"] = new JsonArray();
        Test((await h.PutAsJsonAsync(url, d)).StatusCode == HttpStatusCode.BadRequest, "Posljednji aranžman.");
    }
    finally { (await h.DeleteAsync(url)).EnsureSuccessStatusCode(); }
    var kraj = await Get(put);
    Test(kraj.izvor == "MISS" && kraj.tijelo == original, "Brisanje.");
    Console.WriteLine("20 GET: 1 MISS, 19 HIT. POST, PUT, GET nove vrijednosti, validacija i DELETE OK.");
}
File.WriteAllLines("rezultati.csv", rezultat);
File.WriteAllLines("mjerenja.csv", sirovo);

