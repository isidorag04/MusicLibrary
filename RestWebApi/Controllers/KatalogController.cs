using Application;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace RestWebApi.Controllers;

[ApiController]
[Route("api")]
[Authorize]
public class KatalogController : ControllerBase
{
    private readonly ISender sender;
    private readonly IWebHostEnvironment env;

    public KatalogController(ISender sender, IWebHostEnvironment env)
    {
        this.sender = sender;
        this.env = env;
    }

    [HttpGet("sifarnici")]
    public Task<Izbor> Izbor(CancellationToken ct) => sender.Send(new Sifarnici(), ct);

    [HttpGet("aranzmani")]
    public async Task<IActionResult> Lista([FromQuery] Pretraga q, CancellationToken ct)
    {
        if (q.BezKesa && !User.IsInRole("Admin")) return Forbid();
        var r = await sender.Send(q, ct);
        Response.Headers["X-Cache"] = r.Izvor;
        Response.Headers.CacheControl = "no-store";
        return Ok(r.Stavke);
    }

    [HttpGet("kompozicije/{id:int}")]
    public Task<Djelo> Detalj(int id, CancellationToken ct) => sender.Send(new Detalji(id), ct);

    [HttpGet("kompozicije/{id:int}/note/{verzija:int}")]
    public async Task<IActionResult> Note(int id, int verzija, CancellationToken ct)
    {
        var d = await sender.Send(new Detalji(id), ct);
        var ime = d.Aranzmani.SingleOrDefault(a => a.Id == verzija)?.PutanjaDoNota;
        if (ime == null || Path.GetFileName(ime) != ime) return NotFound();
        var putanja = Path.Combine(env.ContentRootPath, "Note", ime);
        if (!System.IO.File.Exists(putanja)) return NotFound(new { title = "PDF nije pronađen u folderu Note." });
        return PhysicalFile(putanja, "application/pdf");
    }

    [Authorize(Roles = "Admin"), HttpPost("kompozicije")]
    public async Task<IActionResult> Dodaj(Djelo djelo, CancellationToken ct)
    {
        var id = await sender.Send(new Sacuvaj(null, djelo, int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!)), ct);
        return CreatedAtAction(nameof(Detalj), new { id }, new { id });
    }

    [Authorize(Roles = "Admin"), HttpPut("kompozicije/{id:int}")]
    public async Task<IActionResult> Izmijeni(int id, Djelo djelo, CancellationToken ct)
    {
        await sender.Send(new Sacuvaj(id, djelo, 0), ct);
        return NoContent();
    }

    [Authorize(Roles = "Admin"), HttpDelete("kompozicije/{id:int}")]
    public async Task<IActionResult> Izbrisi(int id, CancellationToken ct)
    {
        await sender.Send(new Obrisi(id), ct);
        return NoContent();
    }

    [Authorize(Roles = "Admin"), HttpPost("kes/ocisti")]
    public IActionResult Ocisti([FromServices] KesKataloga kes)
    {
        kes.Ocisti();
        return NoContent();
    }
}
