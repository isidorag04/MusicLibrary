namespace Application;

public record Verzija(int Id, string NazivVerzije, int InstrumentId, string NivoTezine, string? PutanjaDoNota);
public record Djelo(string Naziv, string Opis, int KompozitorId, List<Verzija> Aranzmani);
public record Opcija(int Id, string Naziv);
public record Izbor(List<Opcija> Kompozitori, List<Opcija> Instrumenti, string[] Nivoi);

public record Stavka(int Id, int KompozicijaId, string Naziv, string Kompozitor, string Instrument,
    string NivoTezine, string NazivVerzije, bool ImaNote);
public record Rezultat(List<Stavka> Stavke, string Izvor);
