using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using ProjetCitoyens.Models;

namespace ProjetCitoyens.Data;

public partial class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Activite> Activites { get; set; }

    public virtual DbSet<ActivityRequest> ActivityRequests { get; set; }

    public virtual DbSet<ActivityRequestDocument> ActivityRequestDocuments { get; set; }

    public virtual DbSet<Citoyen> Citoyens { get; set; }

    public virtual DbSet<DocumentActivite> DocumentActivites { get; set; }

    public virtual DbSet<Efmigrationshistory> Efmigrationshistories { get; set; }

    public virtual DbSet<Inscription> Inscriptions { get; set; }

    public virtual DbSet<LogAudit> LogAudits { get; set; }

    public virtual DbSet<ParticipantInscription> ParticipantInscriptions { get; set; }

    public virtual DbSet<Utilisateur> Utilisateurs { get; set; }

    public DbSet<ListeAttente> ListesAttente => Set<ListeAttente>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .UseCollation("utf8mb4_0900_ai_ci")
            .HasCharSet("utf8mb4");

        modelBuilder.Entity<Activite>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("activite");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Categorie).HasMaxLength(50);
            entity.Property(e => e.DateHeure).HasColumnType("datetime");
            entity.Property(e => e.Description).HasColumnType("text");
            entity.Property(e => e.Image).HasMaxLength(255);
            entity.Property(e => e.Latitude).HasPrecision(9, 6);
            entity.Property(e => e.Location).HasMaxLength(255);
            entity.Property(e => e.Longitude).HasPrecision(9, 6);
            entity.Property(e => e.Statut).HasMaxLength(50);
            entity.Property(e => e.Titre).HasMaxLength(100);
        });

        modelBuilder.Entity<ListeAttente>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");
            entity.ToTable("liste_attente");

            entity.HasIndex(e => new { e.IdActivite, e.Courriel },
                "UQ_liste_attente_activite_courriel").IsUnique();

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.IdActivite).HasColumnName("ID_Activite");
            entity.Property(e => e.Prenom).HasMaxLength(50);
            entity.Property(e => e.Nom).HasMaxLength(50);
            entity.Property(e => e.Courriel).HasMaxLength(150);
            entity.Property(e => e.CreeLeUtc).HasColumnType("datetime");

            entity.HasOne(d => d.IdActiviteNavigation).WithMany()
                .HasForeignKey(d => d.IdActivite)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("fk_liste_attente_activite");
        });

        modelBuilder.Entity<ActivityRequest>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("activity_request");

            entity.Property(e => e.ActivityDate).HasColumnType("datetime");
            entity.Property(e => e.ActivityDescription).HasColumnType("text");
            entity.Property(e => e.ActivityImage).HasMaxLength(500);
            entity.Property(e => e.ActivityName).HasMaxLength(50);
            entity.Property(e => e.CreatedAtUtc).HasColumnType("datetime");
            entity.Property(e => e.Email).HasMaxLength(254);
            entity.Property(e => e.EmailVerifiedAtUtc).HasColumnType("datetime");
            entity.Property(e => e.Latitude).HasPrecision(9, 6);
            entity.Property(e => e.Location).HasMaxLength(255);
            entity.Property(e => e.Longitude).HasPrecision(9, 6);
            entity.Property(e => e.RejectionReason).HasColumnType("text");
            entity.Property(e => e.ReviewedAtUtc).HasColumnType("datetime");
            entity.Property(e => e.ReviewedByUserId).HasMaxLength(450);
            entity.Property(e => e.Status).HasMaxLength(50);
            entity.Property(e => e.UserFirstName).HasMaxLength(50);
            entity.Property(e => e.UserName).HasMaxLength(50);
        });

        modelBuilder.Entity<ActivityRequestDocument>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("activity_request_document");

            entity.HasIndex(e => e.IdActivityRequest, "IX_ActivityRequestDocument_ActivityRequest");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.CheminFichier).HasMaxLength(500);
            entity.Property(e => e.DateAjout)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.IdActivityRequest).HasColumnName("ID_ActivityRequest");
            entity.Property(e => e.NomFichier).HasMaxLength(255);
            entity.Property(e => e.TypeMime).HasMaxLength(127);

            entity.HasOne(d => d.IdActivityRequestNavigation).WithMany(p => p.ActivityRequestDocuments)
                .HasForeignKey(d => d.IdActivityRequest)
                .HasConstraintName("FK_ActivityRequestDocument_ActivityRequest");
        });

        modelBuilder.Entity<Citoyen>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("citoyen");

            entity.HasIndex(e => e.Courriel, "Courriel").IsUnique();

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Courriel).HasMaxLength(150);
            entity.Property(e => e.Nom).HasMaxLength(50);
            entity.Property(e => e.Prenom).HasMaxLength(50);
        });

        modelBuilder.Entity<DocumentActivite>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("document_activite");

            entity.HasIndex(e => e.IdActivite, "fk_doc_activite");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.CheminFichier).HasMaxLength(500);
            entity.Property(e => e.DateAjout)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime");
            entity.Property(e => e.IdActivite).HasColumnName("ID_Activite");
            entity.Property(e => e.NomFichier).HasMaxLength(255);
            entity.Property(e => e.TypeMime)
                .HasMaxLength(127)
                .HasDefaultValueSql("'application/octet-stream'");

            entity.HasOne(d => d.IdActiviteNavigation).WithMany(p => p.DocumentActivites)
                .HasForeignKey(d => d.IdActivite)
                .HasConstraintName("fk_doc_activite");
        });

        modelBuilder.Entity<Efmigrationshistory>(entity =>
        {
            entity.HasKey(e => e.MigrationId).HasName("PRIMARY");

            entity.ToTable("__efmigrationshistory");

            entity.Property(e => e.MigrationId).HasMaxLength(150);
            entity.Property(e => e.ProductVersion).HasMaxLength(32);
        });

        modelBuilder.Entity<Inscription>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("inscription");

            entity.HasIndex(e => e.IdActivite, "fk_activite");

            entity.HasIndex(e => e.IdCitoyen, "fk_citoyen");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.DateInscription).HasColumnType("datetime");
            entity.Property(e => e.IdActivite).HasColumnName("ID_Activite");
            entity.Property(e => e.IdCitoyen).HasColumnName("ID_Citoyen");
            entity.Property(e => e.Statut).HasMaxLength(50);

            entity.HasOne(d => d.IdActiviteNavigation).WithMany(p => p.Inscriptions)
                .HasForeignKey(d => d.IdActivite)
                .HasConstraintName("fk_activite");

            entity.HasOne(d => d.IdCitoyenNavigation).WithMany(p => p.Inscriptions)
                .HasForeignKey(d => d.IdCitoyen)
                .HasConstraintName("fk_citoyen");
        });

        modelBuilder.Entity<LogAudit>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("log_audit");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.ActionType)
                .HasMaxLength(100)
                .HasColumnName("Action_Type");
            entity.Property(e => e.DateHeure)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp");
            entity.Property(e => e.Description).HasColumnType("text");
            entity.Property(e => e.IdUtilisateur).HasColumnName("ID_Utilisateur");
        });

        modelBuilder.Entity<ParticipantInscription>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("participant_inscription");

            entity.HasIndex(e => e.IdInscription, "fk_participant_inscription");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.IdInscription).HasColumnName("ID_Inscription");
            entity.Property(e => e.Nom).HasMaxLength(50);
            entity.Property(e => e.Prenom).HasMaxLength(50);

            entity.HasOne(d => d.IdInscriptionNavigation).WithMany(p => p.ParticipantInscriptions)
                .HasForeignKey(d => d.IdInscription)
                .HasConstraintName("fk_participant_inscription");
        });

        modelBuilder.Entity<Utilisateur>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("utilisateur");

            entity.HasIndex(e => e.Identifiant, "Identifiant").IsUnique();

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Identifiant).HasMaxLength(150);
            entity.Property(e => e.MotDePasseHash).HasMaxLength(255);
            entity.Property(e => e.Role).HasMaxLength(50);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
