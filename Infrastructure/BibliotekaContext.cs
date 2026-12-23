using Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace Infrastructure;

public class BibliotekaContext
    : IdentityDbContext<Korisnik, IdentityRole<int>, int>
{
    public BibliotekaContext(DbContextOptions<BibliotekaContext> options) : base(options)
    {
    }

    public DbSet<Kompozicija> Kompozicije { get; set; }
    public DbSet<Aranzman> Aranzmani { get; set; }
    public DbSet<Kompozitor> Kompozitori { get; set; }
    public DbSet<Instrument> Instrumenti { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<Kompozitor>().Property(x => x.Ime).HasMaxLength(80);
        modelBuilder.Entity<Kompozitor>().Property(x => x.Prezime).HasMaxLength(80);
        modelBuilder.Entity<Instrument>().Property(x => x.Naziv).HasMaxLength(40);
        modelBuilder.Entity<Instrument>().HasIndex(x => x.Naziv).IsUnique();

        modelBuilder.Entity<Kompozicija>().Property(x => x.Naziv).HasMaxLength(160);
        modelBuilder.Entity<Kompozicija>().Property(x => x.Opis).HasMaxLength(2000);
        modelBuilder.Entity<Kompozicija>()
            .HasOne(x => x.Korisnik)
            .WithMany()
            .HasForeignKey(x => x.KorisnikId)
            .OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Kompozicija>()
            .HasOne(x => x.Kompozitor)
            .WithMany()
            .HasForeignKey(x => x.KompozitorId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Kompozicija>()
            .HasMany(k => k.Aranzmani)
            .WithOne(a => a.Kompozicija)
            .HasForeignKey(a => a.KompozicijaId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Aranzman>()
            .HasOne(x => x.Instrument)
            .WithMany()
            .HasForeignKey(x => x.InstrumentId)
            .OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Aranzman>().Property(x => x.NazivVerzije).HasMaxLength(100);
        modelBuilder.Entity<Aranzman>().Property(x => x.NivoTezine).HasMaxLength(20);
        modelBuilder.Entity<Aranzman>().Property(x => x.PutanjaDoNota).HasMaxLength(120);
        modelBuilder.Entity<Aranzman>().ToTable(t => t.HasCheckConstraint("CK_Nivo", "NivoTezine IN (N'Početni', N'Srednji', N'Napredni')"));
    }
}
