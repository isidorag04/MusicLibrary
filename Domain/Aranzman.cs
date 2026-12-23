namespace Domain;

public class Aranzman
{
    public int Id { get; set; }
    public int KompozicijaId { get; set; }
    public Kompozicija Kompozicija { get; set; } = null!;
    public int InstrumentId { get; set; }
    public Instrument Instrument { get; set; } = null!;
    public required string NazivVerzije { get; set; }
    public required string NivoTezine { get; set; }
    public string? PutanjaDoNota { get; set; }
}
