namespace Domain;

public class Kompozicija
{
    public int Id { get; set; }
    public required string Naziv { get; set; }
    public required string Opis { get; set; }
    public int KompozitorId { get; set; }
    public Kompozitor Kompozitor { get; set; } = null!;
    public int KorisnikId { get; set; }
    public Korisnik Korisnik { get; set; } = null!;
    public List<Aranzman> Aranzmani { get; set; } = [];
}
