using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace SmartDoc.Models
{
    public partial class SmartDocContext : DbContext
    {
        public SmartDocContext()
        {
        }

        public SmartDocContext(DbContextOptions<SmartDocContext> options)
            : base(options)
        {
        }

        public virtual DbSet<Drzave> Drzave { get; set; }
        public virtual DbSet<JezikInterfejsa> JezikInterfejsa { get; set; }
        public virtual DbSet<Konfiguracija> Konfiguracija { get; set; }
        public virtual DbSet<Korisnici> Korisnici { get; set; }
        public virtual DbSet<NacinPlacanja> NacinPlacanja { get; set; }
        public virtual DbSet<Odjeli> Odjeli { get; set; }
        public virtual DbSet<Pacijenti> Pacijenti { get; set; }
        public virtual DbSet<Pdvstope> Pdvstope { get; set; }
        public virtual DbSet<Racuni> Racuni { get; set; }
        public virtual DbSet<RacuniPlacanja> RacuniPlacanja { get; set; }
        public virtual DbSet<RacuniStavke> RacuniStavke { get; set; }
        public virtual DbSet<Roba> Roba { get; set; }
        public virtual DbSet<TipoviRobe> TipoviRobe { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. See http://go.microsoft.com/fwlink/?LinkId=723263 for guidance on storing connection strings.
                optionsBuilder.UseMySql("server=localhost;port=3306;user=as_mir09;password=6asp2nk;database=SmartDoc;sslmode=none", x => x.ServerVersion("5.7.13-mysql"));
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Drzave>(entity =>
            {
                entity.HasKey(e => e.Sifra)
                    .HasName("PRIMARY");

                entity.Property(e => e.Sifra)
                    .HasColumnType("char(5)")
                    .HasCharSet("utf8")
                    .HasCollation("utf8_general_ci");

                entity.Property(e => e.NazivBs)
                    .IsRequired()
                    .HasColumnName("NazivBS")
                    .HasColumnType("char(50)")
                    .HasCharSet("utf8")
                    .HasCollation("utf8_general_ci");

                entity.Property(e => e.NazivEn)
                    .HasColumnName("NazivEN")
                    .HasColumnType("char(50)")
                    .HasCharSet("utf8")
                    .HasCollation("utf8_general_ci");
            });

            modelBuilder.Entity<JezikInterfejsa>(entity =>
            {
                entity.HasKey(e => e.Sifra)
                    .HasName("PRIMARY");

                entity.Property(e => e.Sifra)
                    .HasColumnType("char(20)")
                    .HasCharSet("utf8")
                    .HasCollation("utf8_general_ci");

                entity.Property(e => e.NazivBs)
                    .IsRequired()
                    .HasColumnName("NazivBS")
                    .HasColumnType("varchar(50)")
                    .HasCharSet("utf8")
                    .HasCollation("utf8_general_ci");

                entity.Property(e => e.NazivEn)
                    .HasColumnName("NazivEN")
                    .HasColumnType("varchar(50)")
                    .HasCharSet("utf8")
                    .HasCollation("utf8_general_ci");
            });

            modelBuilder.Entity<Konfiguracija>(entity =>
            {
                entity.HasKey(e => e.Sifra)
                    .HasName("PRIMARY");

                entity.Property(e => e.Sifra)
                    .HasColumnType("varchar(20)")
                    .HasCharSet("utf8")
                    .HasCollation("utf8_general_ci");

                entity.Property(e => e.Value)
                    .HasColumnType("varchar(100)")
                    .HasCharSet("utf8")
                    .HasCollation("utf8_general_ci");
            });

            modelBuilder.Entity<Korisnici>(entity =>
            {
                entity.HasIndex(e => e.KreatorId)
                    .HasName("FK_Korisnici");

                entity.HasIndex(e => e.ModifikatorId)
                    .HasName("FK_Korisnici_ModifikatorID");

                entity.HasIndex(e => e.Odjel)
                    .HasName("FK_Korisnici3");

                entity.Property(e => e.Id)
                    .HasColumnName("ID")
                    .HasColumnType("int(11)");

                entity.Property(e => e.Adresa)
                    .HasColumnType("varchar(50)")
                    .HasCharSet("utf8")
                    .HasCollation("utf8_general_ci");

                entity.Property(e => e.Aktivan)
                    .IsRequired()
                    .HasDefaultValueSql("'1'");

                entity.Property(e => e.Diploma)
                    .HasColumnType("varchar(50)")
                    .HasCharSet("utf8")
                    .HasCollation("utf8_general_ci");

                entity.Property(e => e.Edukacija)
                    .HasColumnType("varchar(500)")
                    .HasCharSet("utf8")
                    .HasCollation("utf8_general_ci");

                entity.Property(e => e.Funkcija)
                    .HasColumnType("varchar(30)")
                    .HasCharSet("utf8")
                    .HasCollation("utf8_general_ci");

                entity.Property(e => e.ImePrezime)
                    .IsRequired()
                    .HasColumnType("varchar(50)")
                    .HasCharSet("utf8")
                    .HasCollation("utf8_general_ci");

                entity.Property(e => e.Iskustvo)
                    .HasColumnType("varchar(500)")
                    .HasCharSet("utf8")
                    .HasCollation("utf8_general_ci");

                entity.Property(e => e.KorisnickoIme)
                    .IsRequired()
                    .HasColumnType("varchar(20)")
                    .HasCharSet("utf8")
                    .HasCollation("utf8_general_ci");

                entity.Property(e => e.KreatorId)
                    .HasColumnName("KreatorID")
                    .HasColumnType("int(11)");

                entity.Property(e => e.Lozinka)
                    .IsRequired()
                    .HasColumnType("varchar(20)")
                    .HasCharSet("utf8")
                    .HasCollation("utf8_general_ci");

                entity.Property(e => e.Mail)
                    .HasColumnType("varchar(50)")
                    .HasCharSet("utf8")
                    .HasCollation("utf8_general_ci");

                entity.Property(e => e.ModifikatorId)
                    .HasColumnName("ModifikatorID")
                    .HasColumnType("int(11)");

                entity.Property(e => e.Odjel)
                    .HasColumnType("varchar(2)")
                    .HasCharSet("utf8")
                    .HasCollation("utf8_general_ci");

                entity.Property(e => e.Opis)
                    .HasColumnType("varchar(500)")
                    .HasCharSet("utf8")
                    .HasCollation("utf8_general_ci");

                entity.Property(e => e.Pol)
                    .HasColumnType("varchar(10)")
                    .HasCharSet("utf8")
                    .HasCollation("utf8_general_ci");

                entity.Property(e => e.Rodjendan).HasColumnType("date");

                entity.Property(e => e.Slika).HasColumnType("blob");

                entity.Property(e => e.Specijalizacija)
                    .HasColumnType("varchar(100)")
                    .HasCharSet("utf8")
                    .HasCollation("utf8_general_ci");

                entity.Property(e => e.Telefon)
                    .HasColumnType("varchar(20)")
                    .HasCharSet("utf8")
                    .HasCollation("utf8_general_ci");

                entity.Property(e => e.VrijemeKreiranja).HasColumnType("datetime");

                entity.Property(e => e.VrijemeModifikacije)
                    .HasColumnType("timestamp")
                    .HasDefaultValueSql("CURRENT_TIMESTAMP");

                entity.Property(e => e.ZadnjaPrijava).HasColumnType("timestamp");

                entity.HasOne(d => d.Kreator)
                    .WithMany(p => p.InverseKreator)
                    .HasForeignKey(d => d.KreatorId)
                    .HasConstraintName("FK_Korisnici");

                entity.HasOne(d => d.Modifikator)
                    .WithMany(p => p.InverseModifikator)
                    .HasForeignKey(d => d.ModifikatorId)
                    .HasConstraintName("FK_Korisnici2");

                entity.HasOne(d => d.OdjelNavigation)
                    .WithMany(p => p.Korisnici)
                    .HasForeignKey(d => d.Odjel)
                    .HasConstraintName("FK_Korisnici3");
            });

            modelBuilder.Entity<NacinPlacanja>(entity =>
            {
                entity.HasKey(e => e.Sifra)
                    .HasName("PRIMARY");

                entity.Property(e => e.Sifra)
                    .HasColumnType("varchar(3)")
                    .HasCharSet("utf8")
                    .HasCollation("utf8_general_ci");

                entity.Property(e => e.NazivBs)
                    .IsRequired()
                    .HasColumnName("NazivBS")
                    .HasColumnType("char(30)")
                    .HasCharSet("utf8")
                    .HasCollation("utf8_general_ci");

                entity.Property(e => e.NazivEn)
                    .HasColumnName("NazivEN")
                    .HasColumnType("char(30)")
                    .HasCharSet("utf8")
                    .HasCollation("utf8_general_ci");
            });

            modelBuilder.Entity<Odjeli>(entity =>
            {
                entity.HasKey(e => e.Sifra)
                    .HasName("PRIMARY");

                entity.Property(e => e.Sifra)
                    .HasColumnType("varchar(2)")
                    .HasCharSet("utf8")
                    .HasCollation("utf8_general_ci");

                entity.Property(e => e.NazivBs)
                    .IsRequired()
                    .HasColumnName("NazivBS")
                    .HasColumnType("varchar(60)")
                    .HasCharSet("utf8")
                    .HasCollation("utf8_general_ci");

                entity.Property(e => e.NazivEn)
                    .HasColumnName("NazivEN")
                    .HasColumnType("varchar(60)")
                    .HasCharSet("utf8")
                    .HasCollation("utf8_general_ci");

                entity.Property(e => e.Opis)
                    .HasColumnType("varchar(200)")
                    .HasCharSet("utf8")
                    .HasCollation("utf8_general_ci");

                entity.Property(e => e.Slika).HasColumnType("blob");

                entity.Property(e => e.Telefon)
                    .HasColumnType("varchar(20)")
                    .HasCharSet("utf8")
                    .HasCollation("utf8_general_ci");
            });

            modelBuilder.Entity<Pacijenti>(entity =>
            {
                entity.HasIndex(e => e.Drzava)
                    .HasName("FK_Pacijenti3");

                entity.HasIndex(e => e.KreatorId)
                    .HasName("FK_Komitenti_KreatorID");

                entity.HasIndex(e => e.ModifikatorId)
                    .HasName("FK_Komitenti_ModifikatorID");

                entity.Property(e => e.Id)
                    .HasColumnName("ID")
                    .HasColumnType("int(11)");

                entity.Property(e => e.Adresa)
                    .HasColumnType("varchar(50)")
                    .HasCharSet("utf8")
                    .HasCollation("utf8_general_ci");

                entity.Property(e => e.DatumRodjenja).HasColumnType("datetime");

                entity.Property(e => e.Drzava)
                    .HasColumnType("char(5)")
                    .HasCharSet("utf8")
                    .HasCollation("utf8_general_ci");

                entity.Property(e => e.Idb)
                    .HasColumnName("IDB")
                    .HasColumnType("varchar(13)")
                    .HasCharSet("utf8")
                    .HasCollation("utf8_general_ci");

                entity.Property(e => e.KreatorId)
                    .HasColumnName("KreatorID")
                    .HasColumnType("int(11)");

                entity.Property(e => e.KrvnaGrupa)
                    .HasColumnType("varchar(10)")
                    .HasCharSet("utf8")
                    .HasCollation("utf8_general_ci");

                entity.Property(e => e.Mail)
                    .HasColumnType("varchar(50)")
                    .HasCharSet("latin1")
                    .HasCollation("latin1_swedish_ci");

                entity.Property(e => e.Mjesto)
                    .HasColumnType("varchar(50)")
                    .HasCharSet("utf8")
                    .HasCollation("utf8_general_ci");

                entity.Property(e => e.ModifikatorId)
                    .HasColumnName("ModifikatorID")
                    .HasColumnType("int(11)");

                entity.Property(e => e.Naziv)
                    .IsRequired()
                    .HasColumnType("varchar(50)")
                    .HasCharSet("utf8")
                    .HasCollation("utf8_general_ci");

                entity.Property(e => e.Pdv)
                    .HasColumnName("PDV")
                    .HasColumnType("varchar(13)")
                    .HasCharSet("utf8")
                    .HasCollation("utf8_general_ci");

                entity.Property(e => e.Pol)
                    .HasColumnType("varchar(1)")
                    .HasCharSet("utf8")
                    .HasCollation("utf8_general_ci");

                entity.Property(e => e.Racun)
                    .HasColumnType("varchar(20)")
                    .HasCharSet("utf8")
                    .HasCollation("utf8_general_ci");

                entity.Property(e => e.Telefon)
                    .HasColumnType("varchar(20)")
                    .HasCharSet("utf8")
                    .HasCollation("utf8_general_ci");

                entity.Property(e => e.Tip)
                    .IsRequired()
                    .HasColumnType("varchar(1)")
                    .HasCharSet("utf8")
                    .HasCollation("utf8_general_ci");

                entity.Property(e => e.VrijemeKreiranja).HasColumnType("datetime");

                entity.Property(e => e.VrijemeModifikacije)
                    .HasColumnType("timestamp")
                    .HasDefaultValueSql("CURRENT_TIMESTAMP");

                entity.HasOne(d => d.DrzavaNavigation)
                    .WithMany(p => p.Pacijenti)
                    .HasForeignKey(d => d.Drzava)
                    .HasConstraintName("FK_Pacijenti3");

                entity.HasOne(d => d.Kreator)
                    .WithMany(p => p.PacijentiKreator)
                    .HasForeignKey(d => d.KreatorId)
                    .HasConstraintName("FK_Pacijenti");

                entity.HasOne(d => d.Modifikator)
                    .WithMany(p => p.PacijentiModifikator)
                    .HasForeignKey(d => d.ModifikatorId)
                    .HasConstraintName("FK_Pacijenti2");
            });

            modelBuilder.Entity<Pdvstope>(entity =>
            {
                entity.HasKey(e => e.Sifra)
                    .HasName("PRIMARY");

                entity.ToTable("PDVStope");

                entity.Property(e => e.Sifra).HasColumnType("int(11)");

                entity.Property(e => e.Naziv)
                    .HasColumnType("varchar(50)")
                    .HasCharSet("utf8")
                    .HasCollation("utf8_general_ci");

                entity.Property(e => e.Opis)
                    .HasColumnType("varchar(50)")
                    .HasCharSet("utf8")
                    .HasCollation("utf8_general_ci");

                entity.Property(e => e.Stopa).HasColumnType("decimal(5,2)");
            });

            modelBuilder.Entity<Racuni>(entity =>
            {
                entity.HasIndex(e => e.Datum)
                    .HasName("IX_Datum");

                entity.HasIndex(e => e.Id)
                    .HasName("IX_ID");

                entity.HasIndex(e => e.KreatorId)
                    .HasName("FK_Racuni_KreatorID");

                entity.HasIndex(e => e.ModifikatorId)
                    .HasName("FK_Racuni_ModifikatorID");

                entity.HasIndex(e => e.Pacijent)
                    .HasName("FK_Racuni");

                entity.Property(e => e.Id)
                    .HasColumnName("ID")
                    .HasColumnType("int(11)");

                entity.Property(e => e.BrojFisk).HasColumnType("int(11)");

                entity.Property(e => e.BrojKase).HasColumnType("int(11)");

                entity.Property(e => e.Datum).HasColumnType("date");

                entity.Property(e => e.Iznos).HasColumnType("decimal(14,2)");

                entity.Property(e => e.IznosPopusta).HasColumnType("decimal(12,2)");

                entity.Property(e => e.KreatorId)
                    .HasColumnName("KreatorID")
                    .HasColumnType("int(11)");

                entity.Property(e => e.ModifikatorId)
                    .HasColumnName("ModifikatorID")
                    .HasColumnType("int(11)");

                entity.Property(e => e.Pacijent).HasColumnType("int(11)");

                entity.Property(e => e.Popust).HasColumnType("decimal(12,2)");

                entity.Property(e => e.Vrijednost).HasColumnType("decimal(14,2)");

                entity.Property(e => e.VrijemeKreiranja).HasColumnType("datetime");

                entity.Property(e => e.VrijemeModifikacije)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("CURRENT_TIMESTAMP");

                entity.HasOne(d => d.Kreator)
                    .WithMany(p => p.RacuniKreator)
                    .HasForeignKey(d => d.KreatorId)
                    .HasConstraintName("FK_Racuni2");

                entity.HasOne(d => d.Modifikator)
                    .WithMany(p => p.RacuniModifikator)
                    .HasForeignKey(d => d.ModifikatorId)
                    .HasConstraintName("FK_Racuni3");

                entity.HasOne(d => d.PacijentNavigation)
                    .WithMany(p => p.Racuni)
                    .HasForeignKey(d => d.Pacijent)
                    .HasConstraintName("FK_Racuni");
            });

            modelBuilder.Entity<RacuniPlacanja>(entity =>
            {
                entity.HasIndex(e => e.NacinPlacanja)
                    .HasName("FK_RacuniPlacanja2");

                entity.HasIndex(e => e.Racun)
                    .HasName("FK_RacuniPlacanja");

                entity.Property(e => e.Id)
                    .HasColumnName("ID")
                    .HasColumnType("int(11)");

                entity.Property(e => e.Iznos).HasColumnType("decimal(12,2)");

                entity.Property(e => e.NacinPlacanja)
                    .IsRequired()
                    .HasColumnType("varchar(3)")
                    .HasCharSet("utf8")
                    .HasCollation("utf8_general_ci");

                entity.Property(e => e.Racun).HasColumnType("int(11)");

                entity.HasOne(d => d.NacinPlacanjaNavigation)
                    .WithMany(p => p.RacuniPlacanja)
                    .HasForeignKey(d => d.NacinPlacanja)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_RacuniPlacanja2");

                entity.HasOne(d => d.RacunNavigation)
                    .WithMany(p => p.RacuniPlacanja)
                    .HasForeignKey(d => d.Racun)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_RacuniPlacanja");
            });

            modelBuilder.Entity<RacuniStavke>(entity =>
            {
                entity.HasIndex(e => e.DoktorId)
                    .HasName("FK_RacuniStavke4");

                entity.HasIndex(e => e.KreatorId)
                    .HasName("FK_StavkeRacuna_KreatorID");

                entity.HasIndex(e => e.ModifikatorId)
                    .HasName("FK_StavkeRacuna_ModifikatorID");

                entity.HasIndex(e => e.Pdvstopa)
                    .HasName("FK_RacuniStavke3");

                entity.HasIndex(e => e.RacunId)
                    .HasName("FK_StavkeRacuna_RacunID");

                entity.HasIndex(e => e.RobaId)
                    .HasName("FK_StavkeRacuna_RobaID");

                entity.Property(e => e.Id)
                    .HasColumnName("ID")
                    .HasColumnType("int(11)");

                entity.Property(e => e.Cijena).HasColumnType("decimal(14,2)");

                entity.Property(e => e.DoktorId)
                    .HasColumnName("DoktorID")
                    .HasColumnType("int(11)");

                entity.Property(e => e.Iznos).HasColumnType("decimal(14,2)");

                entity.Property(e => e.IznosPopusta).HasColumnType("decimal(12,2)");

                entity.Property(e => e.Kolicina).HasColumnType("decimal(14,2)");

                entity.Property(e => e.KreatorId)
                    .HasColumnName("KreatorID")
                    .HasColumnType("int(11)");

                entity.Property(e => e.ModifikatorId)
                    .HasColumnName("ModifikatorID")
                    .HasColumnType("int(11)");

                entity.Property(e => e.Pdvstopa)
                    .HasColumnName("PDVStopa")
                    .HasColumnType("int(11)");

                entity.Property(e => e.Popust).HasColumnType("decimal(10,2)");

                entity.Property(e => e.RacunId)
                    .HasColumnName("RacunID")
                    .HasColumnType("int(11)");

                entity.Property(e => e.RobaId)
                    .HasColumnName("RobaID")
                    .HasColumnType("int(11)");

                entity.Property(e => e.Vrijednost).HasColumnType("decimal(14,2)");

                entity.Property(e => e.VrijemeKreiranja).HasColumnType("datetime");

                entity.Property(e => e.VrijemeModifikacije)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("CURRENT_TIMESTAMP");

                entity.HasOne(d => d.Doktor)
                    .WithMany(p => p.RacuniStavkeDoktor)
                    .HasForeignKey(d => d.DoktorId)
                    .HasConstraintName("FK_RacuniStavke4");

                entity.HasOne(d => d.Kreator)
                    .WithMany(p => p.RacuniStavkeKreator)
                    .HasForeignKey(d => d.KreatorId)
                    .HasConstraintName("FK_RacuniStavke5");

                entity.HasOne(d => d.Modifikator)
                    .WithMany(p => p.RacuniStavkeModifikator)
                    .HasForeignKey(d => d.ModifikatorId)
                    .HasConstraintName("FK_RacuniStavke6");

                entity.HasOne(d => d.PdvstopaNavigation)
                    .WithMany(p => p.RacuniStavke)
                    .HasForeignKey(d => d.Pdvstopa)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_RacuniStavke3");

                entity.HasOne(d => d.Racun)
                    .WithMany(p => p.RacuniStavke)
                    .HasForeignKey(d => d.RacunId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_RacuniStavke");

                entity.HasOne(d => d.Roba)
                    .WithMany(p => p.RacuniStavke)
                    .HasForeignKey(d => d.RobaId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_RacuniStavke2");
            });

            modelBuilder.Entity<Roba>(entity =>
            {
                entity.HasIndex(e => e.KreatorId)
                    .HasName("FK_Roba_KreatorID");

                entity.HasIndex(e => e.Mjera)
                    .HasName("FK_Roba_MjeraID");

                entity.HasIndex(e => e.ModifikatorId)
                    .HasName("FK_Roba_ModifikatorID");

                entity.HasIndex(e => e.Pdvstopa)
                    .HasName("FK_Roba_PDVStopaID");

                entity.HasIndex(e => e.Sifra)
                    .HasName("Sifra")
                    .IsUnique();

                entity.HasIndex(e => e.TipRobe)
                    .HasName("FK_Roba2");

                entity.Property(e => e.Id)
                    .HasColumnName("ID")
                    .HasColumnType("int(11)");

                entity.Property(e => e.Barcode)
                    .HasColumnName("BARCODE")
                    .HasColumnType("char(13)")
                    .HasCharSet("utf8")
                    .HasCollation("utf8_general_ci");

                entity.Property(e => e.FakturnaCijena).HasColumnType("decimal(10,3)");

                entity.Property(e => e.KreatorId)
                    .HasColumnName("KreatorID")
                    .HasColumnType("int(11)");

                entity.Property(e => e.Mjera)
                    .HasColumnType("varchar(10)")
                    .HasCharSet("utf8")
                    .HasCollation("utf8_general_ci");

                entity.Property(e => e.ModifikatorId)
                    .HasColumnName("ModifikatorID")
                    .HasColumnType("int(11)");

                entity.Property(e => e.Mpc)
                    .HasColumnName("MPC")
                    .HasColumnType("decimal(12,2)");

                entity.Property(e => e.Naziv)
                    .IsRequired()
                    .HasColumnType("varchar(80)")
                    .HasCharSet("utf8")
                    .HasCollation("utf8_general_ci");

                entity.Property(e => e.Opis)
                    .HasColumnType("varchar(50)")
                    .HasCharSet("utf8")
                    .HasCollation("utf8_general_ci");

                entity.Property(e => e.Pdvstopa)
                    .HasColumnName("PDVStopa")
                    .HasColumnType("int(11)");

                entity.Property(e => e.Popust).HasColumnType("decimal(10,2)");

                entity.Property(e => e.Sifra)
                    .IsRequired()
                    .HasColumnType("char(5)")
                    .HasCharSet("utf8")
                    .HasCollation("utf8_general_ci");

                entity.Property(e => e.StopaMarze).HasColumnType("decimal(5,2)");

                entity.Property(e => e.TipRobe)
                    .IsRequired()
                    .HasColumnType("varchar(3)")
                    .HasCharSet("utf8")
                    .HasCollation("utf8_general_ci");

                entity.Property(e => e.VrijemeKreiranja).HasColumnType("datetime");

                entity.Property(e => e.VrijemeModifikacije)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("CURRENT_TIMESTAMP");

                entity.Property(e => e.Zaliha).HasColumnType("decimal(12,3)");

                entity.HasOne(d => d.Kreator)
                    .WithMany(p => p.RobaKreator)
                    .HasForeignKey(d => d.KreatorId)
                    .HasConstraintName("FK_Roba3");

                entity.HasOne(d => d.Modifikator)
                    .WithMany(p => p.RobaModifikator)
                    .HasForeignKey(d => d.ModifikatorId)
                    .HasConstraintName("FK_Roba4");

                entity.HasOne(d => d.PdvstopaNavigation)
                    .WithMany(p => p.Roba)
                    .HasForeignKey(d => d.Pdvstopa)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Roba");

                entity.HasOne(d => d.TipRobeNavigation)
                    .WithMany(p => p.Roba)
                    .HasForeignKey(d => d.TipRobe)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Roba2");
            });

            modelBuilder.Entity<TipoviRobe>(entity =>
            {
                entity.HasKey(e => e.Sifra)
                    .HasName("PRIMARY");

                entity.Property(e => e.Sifra)
                    .HasColumnType("char(3)")
                    .HasCharSet("utf8")
                    .HasCollation("utf8_general_ci");

                entity.Property(e => e.NazivBs)
                    .IsRequired()
                    .HasColumnName("NazivBS")
                    .HasColumnType("varchar(50)")
                    .HasCharSet("utf8")
                    .HasCollation("utf8_general_ci");

                entity.Property(e => e.NazivEn)
                    .HasColumnName("NazivEN")
                    .HasColumnType("varchar(50)")
                    .HasCharSet("utf8")
                    .HasCollation("utf8_general_ci");
            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
