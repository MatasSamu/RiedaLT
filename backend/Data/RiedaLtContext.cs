using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using RiedaLT.Api.Models;

namespace RiedaLT.Api.Data;

public partial class RiedaLtContext : DbContext
{
    public RiedaLtContext(DbContextOptions<RiedaLtContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Ataskaita> Ataskaita { get; set; }

    public virtual DbSet<AtaskaitosTipas> AtaskaitosTipas { get; set; }

    public virtual DbSet<Atsiliepimas> Atsiliepimas { get; set; }

    public virtual DbSet<AutomobilioBūsena> AutomobilioBūsena { get; set; }

    public virtual DbSet<Automobilis> Automobilis { get; set; }

    public virtual DbSet<Darbuotojas> Darbuotojas { get; set; }

    public virtual DbSet<DarbuotojųPareigos> DarbuotojųPareigos { get; set; }

    public virtual DbSet<Klientas> Klientas { get; set; }

    public virtual DbSet<KuroTipas> KuroTipas { get; set; }

    public virtual DbSet<KėbuloTipas> KėbuloTipas { get; set; }

    public virtual DbSet<Mokėjimas> Mokėjimas { get; set; }

    public virtual DbSet<MokėjimoBūdas> MokėjimoBūdas { get; set; }

    public virtual DbSet<Naujienlaiškis> Naujienlaiškis { get; set; }

    public virtual DbSet<NuolaidosKodas> NuolaidosKodas { get; set; }

    public virtual DbSet<NuolaidosKodoTipas> NuolaidosKodoTipas { get; set; }

    public virtual DbSet<Paslauga> Paslauga { get; set; }

    public virtual DbSet<PavarųDėžė> PavarųDėžė { get; set; }

    public virtual DbSet<Rezervacija> Rezervacija { get; set; }

    public virtual DbSet<RezervacijosBūsena> RezervacijosBūsena { get; set; }

    public virtual DbSet<RezervacijosPaslauga> RezervacijosPaslauga { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Ataskaita>(entity =>
        {
            entity.HasKey(e => e.IdAtaskaita).HasName("PRIMARY");

            entity.ToTable("ataskaita");

            entity.HasIndex(e => e.Tipas, "fk_Ataskaita_1");

            entity.HasIndex(e => e.FkDarbuotojasidDarbuotojas, "fk_Ataskaita_2");

            entity.Property(e => e.IdAtaskaita).HasColumnName("id_Ataskaita");
            entity.Property(e => e.Data)
                .HasColumnType("date")
                .HasColumnName("data");
            entity.Property(e => e.FkDarbuotojasidDarbuotojas).HasColumnName("fk_Darbuotojasid_Darbuotojas");
            entity.Property(e => e.Pavadinimas)
                .HasMaxLength(255)
                .HasColumnName("pavadinimas");
            entity.Property(e => e.Tipas).HasColumnName("tipas");
            entity.Property(e => e.LaikotarpioPradžia)
                .HasColumnType("date")
                .HasColumnName("laikotarpio pradžia");
            entity.Property(e => e.LaikotarpioPabaiga)
                .HasColumnType("date")
                .HasColumnName("laikotarpio pabaiga");
            entity.Property(e => e.Turinys)
                .HasColumnType("longtext")
                .HasColumnName("turinys");

            entity.HasOne(d => d.FkDarbuotojasidDarbuotojasNavigation).WithMany(p => p.Ataskaita)
                .HasForeignKey(d => d.FkDarbuotojasidDarbuotojas)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_Ataskaita_2");

            entity.HasOne(d => d.TipasNavigation).WithMany(p => p.Ataskaita)
                .HasForeignKey(d => d.Tipas)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_Ataskaita_1");
        });

        modelBuilder.Entity<AtaskaitosTipas>(entity =>
        {
            entity.HasKey(e => e.IdAtaskaitosTipas).HasName("PRIMARY");

            entity.ToTable("ataskaitos_tipas");

            entity.Property(e => e.IdAtaskaitosTipas).HasColumnName("id_Ataskaitos tipas");
            entity.Property(e => e.Name)
                .HasMaxLength(9)
                .HasColumnName("name");
        });

        modelBuilder.Entity<Atsiliepimas>(entity =>
        {
            entity.HasKey(e => e.IdAtsiliepimas).HasName("PRIMARY");

            entity.ToTable("atsiliepimas");

            entity.HasIndex(e => e.FkKlientasidKlientas, "fk_Atsiliepimas_1");

            entity.Property(e => e.IdAtsiliepimas).HasColumnName("id_Atsiliepimas");
            entity.Property(e => e.Data)
                .HasColumnType("date")
                .HasColumnName("data");
            entity.Property(e => e.FkKlientasidKlientas).HasColumnName("fk_Klientasid_Klientas");
            entity.Property(e => e.Tekstas)
                .HasMaxLength(255)
                .HasColumnName("tekstas");
            entity.Property(e => e.Įvertinimas).HasColumnName("įvertinimas");

            entity.HasOne(d => d.FkKlientasidKlientasNavigation).WithMany(p => p.Atsiliepimas)
                .HasForeignKey(d => d.FkKlientasidKlientas)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_Atsiliepimas_1");
        });

        modelBuilder.Entity<AutomobilioBūsena>(entity =>
        {
            entity.HasKey(e => e.IdAutomobilioBūsena).HasName("PRIMARY");

            entity.ToTable("automobilio_būsena");

            entity.Property(e => e.IdAutomobilioBūsena).HasColumnName("id_Automobilio būsena");
            entity.Property(e => e.Name)
                .HasMaxLength(10)
                .HasColumnName("name");
        });

        modelBuilder.Entity<Automobilis>(entity =>
        {
            entity.HasKey(e => e.IdAutomobilis).HasName("PRIMARY");

            entity.ToTable("automobilis");

            entity.HasIndex(e => e.KuroTipas, "fk_Automobilis_1");

            entity.HasIndex(e => e.PavarųDėžė, "fk_Automobilis_2");

            entity.HasIndex(e => e.KėbuloTipas, "fk_Automobilis_3");

            entity.HasIndex(e => e.Būsena, "fk_Automobilis_4");

            entity.Property(e => e.IdAutomobilis).HasColumnName("id_Automobilis");
            entity.Property(e => e.BagažinėsLitražas).HasColumnName("bagažinės litražas");
            entity.Property(e => e.Būsena).HasColumnName("būsena");
            entity.Property(e => e.KuroSuvartojimas).HasColumnName("kuro suvartojimas");
            entity.Property(e => e.KuroTipas).HasColumnName("kuro tipas");
            entity.Property(e => e.KėbuloTipas).HasColumnName("kėbulo tipas");
            entity.Property(e => e.Markė)
                .HasMaxLength(255)
                .HasColumnName("markė");
            entity.Property(e => e.Metai).HasColumnName("metai");
            entity.Property(e => e.Modelis)
                .HasMaxLength(255)
                .HasColumnName("modelis");
            entity.Property(e => e.ParosKaina)
                .HasPrecision(10)
                .HasColumnName("paros kaina");
            entity.Property(e => e.PavarųDėžė).HasColumnName("pavarų dėžė");
            entity.Property(e => e.Rida).HasColumnName("rida");
            entity.Property(e => e.ValstybiniaiNumeriai)
                .HasMaxLength(255)
                .HasColumnName("valstybiniai numeriai");
            entity.Property(e => e.VietųSkaičius).HasColumnName("vietų skaičius");
            entity.Property(e => e.VinKodas)
                .HasMaxLength(255)
                .HasColumnName("vin kodas");

            entity.HasOne(d => d.BūsenaNavigation).WithMany(p => p.Automobilis)
                .HasForeignKey(d => d.Būsena)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_Automobilis_4");

            entity.HasOne(d => d.KuroTipasNavigation).WithMany(p => p.Automobilis)
                .HasForeignKey(d => d.KuroTipas)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_Automobilis_1");

            entity.HasOne(d => d.KėbuloTipasNavigation).WithMany(p => p.Automobilis)
                .HasForeignKey(d => d.KėbuloTipas)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_Automobilis_3");

            entity.HasOne(d => d.PavarųDėžėNavigation).WithMany(p => p.Automobilis)
                .HasForeignKey(d => d.PavarųDėžė)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_Automobilis_2");

            entity.HasMany(d => d.FkDarbuotojasidDarbuotojas).WithMany(p => p.FkAutomobilisidAutomobilis)
                .UsingEntity<Dictionary<string, object>>(
                    "Aptarnauja",
                    r => r.HasOne<Darbuotojas>().WithMany()
                        .HasForeignKey("FkDarbuotojasidDarbuotojas")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("fk_Aptarnauja_2"),
                    l => l.HasOne<Automobilis>().WithMany()
                        .HasForeignKey("FkAutomobilisidAutomobilis")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("fk_Aptarnauja_1"),
                    j =>
                    {
                        j.HasKey("FkAutomobilisidAutomobilis", "FkDarbuotojasidDarbuotojas").HasName("PRIMARY");
                        j.ToTable("aptarnauja");
                        j.HasIndex(new[] { "FkDarbuotojasidDarbuotojas" }, "fk_Aptarnauja_2");
                        j.IndexerProperty<int>("FkAutomobilisidAutomobilis").HasColumnName("fk_Automobilisid_Automobilis");
                        j.IndexerProperty<int>("FkDarbuotojasidDarbuotojas").HasColumnName("fk_Darbuotojasid_Darbuotojas");
                    });
        });

        modelBuilder.Entity<Darbuotojas>(entity =>
        {
            entity.HasKey(e => e.IdDarbuotojas).HasName("PRIMARY");

            entity.ToTable("darbuotojas");

            entity.HasIndex(e => e.Pareigos, "fk_Darbuotojas_1");

            entity.Property(e => e.IdDarbuotojas).HasColumnName("id_Darbuotojas");
            entity.Property(e => e.DarboStažas).HasColumnName("darbo stažas");
            entity.Property(e => e.Elpaštas)
                .HasMaxLength(255)
                .HasColumnName("elpaštas");
            entity.Property(e => e.Pareigos).HasColumnName("pareigos");
            entity.Property(e => e.Pavardė)
                .HasMaxLength(255)
                .HasColumnName("pavardė");
            entity.Property(e => e.SlaptažodžioMaiša)
                .HasMaxLength(255)
                .HasColumnName("slaptažodžio maiša");
            entity.Property(e => e.TabelioNr).HasColumnName("tabelio nr.");
            entity.Property(e => e.Telefonas)
                .HasMaxLength(20)
                .HasColumnName("telefonas");
            entity.Property(e => e.Vardas)
                .HasMaxLength(255)
                .HasColumnName("vardas");

            entity.HasOne(d => d.PareigosNavigation).WithMany(p => p.Darbuotojas)
                .HasForeignKey(d => d.Pareigos)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_Darbuotojas_1");
        });

        modelBuilder.Entity<DarbuotojųPareigos>(entity =>
        {
            entity.HasKey(e => e.IdDarbuotojųPareigos).HasName("PRIMARY");

            entity.ToTable("darbuotojų_pareigos");

            entity.Property(e => e.IdDarbuotojųPareigos).HasColumnName("id_Darbuotojų pareigos");
            entity.Property(e => e.Name)
                .HasMaxLength(16)
                .HasColumnName("name");
        });

        modelBuilder.Entity<Klientas>(entity =>
        {
            entity.HasKey(e => e.IdKlientas).HasName("PRIMARY");

            entity.ToTable("klientas");

            entity.Property(e => e.IdKlientas).HasColumnName("id_Klientas");
            entity.Property(e => e.ElPaštas)
                .HasMaxLength(255)
                .HasColumnName("elPaštas");
            entity.Property(e => e.GimimoData)
                .HasColumnType("date")
                .HasColumnName("gimimo data");
            entity.Property(e => e.Pavardė)
                .HasMaxLength(255)
                .HasColumnName("pavardė");
            entity.Property(e => e.SlaptažodžioMaiša)
                .HasMaxLength(255)
                .HasColumnName("slaptažodžio maiša");
            entity.Property(e => e.Telefonas)
                .HasMaxLength(20)
                .HasColumnName("telefonas");
            entity.Property(e => e.Vardas)
                .HasMaxLength(255)
                .HasColumnName("vardas");
        });

        modelBuilder.Entity<KuroTipas>(entity =>
        {
            entity.HasKey(e => e.IdKuroTipas).HasName("PRIMARY");

            entity.ToTable("kuro_tipas");

            entity.Property(e => e.IdKuroTipas).HasColumnName("id_Kuro tipas");
            entity.Property(e => e.Name)
                .HasMaxLength(9)
                .HasColumnName("name");
        });

        modelBuilder.Entity<KėbuloTipas>(entity =>
        {
            entity.HasKey(e => e.IdKėbuloTipas).HasName("PRIMARY");

            entity.ToTable("kėbulo_tipas");

            entity.Property(e => e.IdKėbuloTipas).HasColumnName("id_Kėbulo tipas");
            entity.Property(e => e.Name)
                .HasMaxLength(11)
                .HasColumnName("name");
        });

        modelBuilder.Entity<Mokėjimas>(entity =>
        {
            entity.HasKey(e => e.IdMokėjimas).HasName("PRIMARY");

            entity.ToTable("mokėjimas");

            entity.HasIndex(e => e.MokėjimoBūdas, "fk_Mokėjimas_1");

            entity.HasIndex(e => e.FkRezervacijaidRezervacija, "fk_Mokėjimas_2");

            entity.HasIndex(e => e.FkNuolaidosKodasidNuolaidosKodas, "fk_Mokėjimas_3");

            entity.Property(e => e.IdMokėjimas).HasColumnName("id_Mokėjimas");
            entity.Property(e => e.Data)
                .HasColumnType("date")
                .HasColumnName("data");
            entity.Property(e => e.FkNuolaidosKodasidNuolaidosKodas).HasColumnName("fk_Nuolaidos kodasid_Nuolaidos kodas");
            entity.Property(e => e.FkRezervacijaidRezervacija).HasColumnName("fk_Rezervacijaid_Rezervacija");
            entity.Property(e => e.MokėjimoBūdas).HasColumnName("mokėjimo būdas");
            entity.Property(e => e.MokėjimoNr).HasColumnName("mokėjimo nr.");
            entity.Property(e => e.Suma)
                .HasPrecision(10)
                .HasColumnName("suma");

            entity.HasOne(d => d.FkNuolaidosKodasidNuolaidosKodasNavigation).WithMany(p => p.Mokėjimas)
                .HasForeignKey(d => d.FkNuolaidosKodasidNuolaidosKodas)
                .HasConstraintName("fk_Mokėjimas_3");

            entity.HasOne(d => d.FkRezervacijaidRezervacijaNavigation).WithMany(p => p.Mokėjimas)
                .HasForeignKey(d => d.FkRezervacijaidRezervacija)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_Mokėjimas_2");

            entity.HasOne(d => d.MokėjimoBūdasNavigation).WithMany(p => p.Mokėjimas)
                .HasForeignKey(d => d.MokėjimoBūdas)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_Mokėjimas_1");
        });

        modelBuilder.Entity<MokėjimoBūdas>(entity =>
        {
            entity.HasKey(e => e.IdMokėjimoBūdas).HasName("PRIMARY");

            entity.ToTable("mokėjimo_būdas");

            entity.Property(e => e.IdMokėjimoBūdas).HasColumnName("id_Mokėjimo būdas");
            entity.Property(e => e.Name)
                .HasMaxLength(17)
                .HasColumnName("name");
        });

        modelBuilder.Entity<Naujienlaiškis>(entity =>
        {
            entity.HasKey(e => e.IdNaujienlaiškis).HasName("PRIMARY");

            entity.ToTable("naujienlaiškis");

            entity.HasIndex(e => e.FkDarbuotojasidDarbuotojas, "fk_Naujienlaiškis_1");

            entity.Property(e => e.IdNaujienlaiškis).HasColumnName("id_Naujienlaiškis");
            entity.Property(e => e.Data)
                .HasColumnType("date")
                .HasColumnName("data");
            entity.Property(e => e.FkDarbuotojasidDarbuotojas).HasColumnName("fk_Darbuotojasid_Darbuotojas");
            entity.Property(e => e.Pavadinimas)
                .HasMaxLength(255)
                .HasColumnName("pavadinimas");
            entity.Property(e => e.Tekstas)
                .HasColumnType("text")
                .HasColumnName("tekstas");
            entity.Property(e => e.Tema)
                .HasMaxLength(255)
                .HasColumnName("tema");

            entity.HasOne(d => d.FkDarbuotojasidDarbuotojasNavigation).WithMany(p => p.Naujienlaiškis)
                .HasForeignKey(d => d.FkDarbuotojasidDarbuotojas)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_Naujienlaiškis_1");
        });

        modelBuilder.Entity<NuolaidosKodas>(entity =>
        {
            entity.HasKey(e => e.IdNuolaidosKodas).HasName("PRIMARY");

            entity.ToTable("nuolaidos_kodas");

            entity.HasIndex(e => e.Tipas, "fk_Nuolaidos_kodas_1");

            entity.HasIndex(e => e.FkDarbuotojasidDarbuotojas, "fk_Nuolaidos_kodas_2");

            entity.Property(e => e.IdNuolaidosKodas).HasColumnName("id_Nuolaidos kodas");
            entity.Property(e => e.Aktyvus).HasColumnName("aktyvus");
            entity.Property(e => e.FkDarbuotojasidDarbuotojas).HasColumnName("fk_Darbuotojasid_Darbuotojas");
            entity.Property(e => e.GaliojimoPabaiga)
                .HasColumnType("date")
                .HasColumnName("galiojimo pabaiga");
            entity.Property(e => e.GaliojimoPradžia)
                .HasColumnType("date")
                .HasColumnName("galiojimo pradžia");
            entity.Property(e => e.Kodas)
                .HasMaxLength(255)
                .HasColumnName("kodas");
            entity.Property(e => e.NuolaidosDydis)
                .HasPrecision(10)
                .HasColumnName("nuolaidos dydis");
            entity.Property(e => e.MaksimalusPanaudojimųSkaičius)
                .HasColumnName("maksimalus panaudojimų skaičius");
            entity.Property(e => e.Tipas).HasColumnName("tipas");

            entity.HasOne(d => d.FkDarbuotojasidDarbuotojasNavigation).WithMany(p => p.NuolaidosKodas)
                .HasForeignKey(d => d.FkDarbuotojasidDarbuotojas)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_Nuolaidos_kodas_2");

            entity.HasOne(d => d.TipasNavigation).WithMany(p => p.NuolaidosKodas)
                .HasForeignKey(d => d.Tipas)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_Nuolaidos_kodas_1");
        });

        modelBuilder.Entity<NuolaidosKodoTipas>(entity =>
        {
            entity.HasKey(e => e.IdNuolaidosKodoTipas).HasName("PRIMARY");

            entity.ToTable("nuolaidos_kodo_tipas");

            entity.Property(e => e.IdNuolaidosKodoTipas).HasColumnName("id_Nuolaidos kodo tipas");
            entity.Property(e => e.Name)
                .HasMaxLength(12)
                .HasColumnName("name");
        });

        modelBuilder.Entity<Paslauga>(entity =>
        {
            entity.HasKey(e => e.IdPaslauga).HasName("PRIMARY");

            entity.ToTable("paslauga");

            entity.Property(e => e.IdPaslauga).HasColumnName("id_Paslauga");
            entity.Property(e => e.Kaina)
                .HasPrecision(10)
                .HasColumnName("kaina");
            entity.Property(e => e.Pavadinimas)
                .HasMaxLength(255)
                .HasColumnName("pavadinimas");
        });

        modelBuilder.Entity<PavarųDėžė>(entity =>
        {
            entity.HasKey(e => e.IdPavarųDėžė).HasName("PRIMARY");

            entity.ToTable("pavarų_dėžė");

            entity.Property(e => e.IdPavarųDėžė).HasColumnName("id_Pavarų dėžė");
            entity.Property(e => e.Name)
                .HasMaxLength(10)
                .HasColumnName("name");
        });

        modelBuilder.Entity<Rezervacija>(entity =>
        {
            entity.HasKey(e => e.IdRezervacija).HasName("PRIMARY");

            entity.ToTable("rezervacija");

            entity.HasIndex(e => e.Būsena, "fk_Rezervacija_1");

            entity.HasIndex(e => e.FkKlientasidKlientas, "fk_Rezervacija_2");

            entity.HasIndex(e => e.FkDarbuotojasidDarbuotojas, "fk_Rezervacija_3");

            entity.HasIndex(e => e.FkAutomobilisidAutomobilis, "fk_Rezervacija_4");

            entity.Property(e => e.IdRezervacija).HasColumnName("id_Rezervacija");
            entity.Property(e => e.BendraKaina)
                .HasPrecision(10)
                .HasColumnName("bendra kaina");
            entity.Property(e => e.Būsena).HasColumnName("būsena");
            entity.Property(e => e.FkAutomobilisidAutomobilis).HasColumnName("fk_Automobilisid_Automobilis");
            entity.Property(e => e.FkDarbuotojasidDarbuotojas).HasColumnName("fk_Darbuotojasid_Darbuotojas");
            entity.Property(e => e.FkKlientasidKlientas).HasColumnName("fk_Klientasid_Klientas");
            entity.Property(e => e.GrąžinimoVieta)
                .HasMaxLength(255)
                .HasColumnName("grąžinimo vieta");
            entity.Property(e => e.Pabaiga)
                .HasColumnType("date")
                .HasColumnName("pabaiga");
            entity.Property(e => e.PaėmimoVieta)
                .HasMaxLength(255)
                .HasColumnName("paėmimo vieta");
            entity.Property(e => e.Pradžia)
                .HasColumnType("date")
                .HasColumnName("pradžia");
            entity.Property(e => e.RezervacijosNr)
                .HasMaxLength(255)
                .HasColumnName("rezervacijos nr.");

            entity.HasOne(d => d.BūsenaNavigation).WithMany(p => p.Rezervacija)
                .HasForeignKey(d => d.Būsena)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_Rezervacija_1");

            entity.HasOne(d => d.FkAutomobilisidAutomobilisNavigation).WithMany(p => p.Rezervacija)
                .HasForeignKey(d => d.FkAutomobilisidAutomobilis)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_Rezervacija_4");

            entity.HasOne(d => d.FkDarbuotojasidDarbuotojasNavigation).WithMany(p => p.Rezervacija)
                .HasForeignKey(d => d.FkDarbuotojasidDarbuotojas)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_Rezervacija_3");

            entity.HasOne(d => d.FkKlientasidKlientasNavigation).WithMany(p => p.Rezervacija)
                .HasForeignKey(d => d.FkKlientasidKlientas)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_Rezervacija_2");
        });

        modelBuilder.Entity<RezervacijosBūsena>(entity =>
        {
            entity.HasKey(e => e.IdRezervacijosBūsena).HasName("PRIMARY");

            entity.ToTable("rezervacijos_būsena");

            entity.Property(e => e.IdRezervacijosBūsena).HasColumnName("id_Rezervacijos būsena");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasColumnName("name");
        });

        modelBuilder.Entity<RezervacijosPaslauga>(entity =>
        {
            entity.HasKey(e => e.IdRezervacijosPaslauga).HasName("PRIMARY");

            entity.ToTable("rezervacijos_paslauga");

            entity.HasIndex(e => e.FkRezervacijaidRezervacija, "fk_Rezervacijos_paslauga_1");

            entity.HasIndex(e => e.FkPaslaugaidPaslauga, "fk_Rezervacijos_paslauga_2");

            entity.Property(e => e.IdRezervacijosPaslauga).HasColumnName("id_Rezervacijos paslauga");
            entity.Property(e => e.FkPaslaugaidPaslauga).HasColumnName("fk_Paslaugaid_Paslauga");
            entity.Property(e => e.FkRezervacijaidRezervacija).HasColumnName("fk_Rezervacijaid_Rezervacija");
            entity.Property(e => e.Kaina)
                .HasPrecision(10)
                .HasColumnName("kaina");
            entity.Property(e => e.Kiekis).HasColumnName("kiekis");

            entity.HasOne(d => d.FkPaslaugaidPaslaugaNavigation).WithMany(p => p.RezervacijosPaslauga)
                .HasForeignKey(d => d.FkPaslaugaidPaslauga)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_Rezervacijos_paslauga_2");

            entity.HasOne(d => d.FkRezervacijaidRezervacijaNavigation).WithMany(p => p.RezervacijosPaslauga)
                .HasForeignKey(d => d.FkRezervacijaidRezervacija)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_Rezervacijos_paslauga_1");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
