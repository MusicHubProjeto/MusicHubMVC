using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using MusicHubMVC.Models;

namespace MusicHubMVC.Data;

public partial class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Administrador> Administrador { get; set; }

    public virtual DbSet<Artistas> Artistas { get; set; }

    public virtual DbSet<Genero> Genero { get; set; }

    public virtual DbSet<Musica> Musica { get; set; }

    public virtual DbSet<Playlist> Playlist { get; set; }

    public virtual DbSet<Usuário> Usuário { get; set; }

    public virtual DbSet<UsuárioOuvinte> UsuárioOuvinte { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Administrador>(entity =>
        {
            entity.HasKey(e => e.ID_Administrador).HasName("PK__Administ__2D89616F5BB07539");

            entity.Property(e => e.ID_Administrador).ValueGeneratedNever();

            entity.HasOne(d => d.ID_AdministradorNavigation).WithOne(p => p.Administrador)
                .HasForeignKey<Administrador>(d => d.ID_Administrador)
                .HasConstraintName("FK_Administrador_Usuário");
        });

        modelBuilder.Entity<Artistas>(entity =>
        {
            entity.HasKey(e => e.ID_Artista).HasName("PK__Artistas__29D7595573438B68");

            entity.Property(e => e.Biografia)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.Data_Criacao_Artista)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Inativar_Artista).HasDefaultValue(false);
            entity.Property(e => e.Motivo_Inativacao)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Nome_Artista)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Prazo_Inativacao)
                .HasMaxLength(100)
                .IsUnicode(false);

            entity.HasMany(d => d.ID_Musica).WithMany(p => p.ID_Artista)
                .UsingEntity<Dictionary<string, object>>(
                    "Artista_Musica",
                    r => r.HasOne<Musica>().WithMany()
                        .HasForeignKey("ID_Musica")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_Artista_Musica_Musica"),
                    l => l.HasOne<Artistas>().WithMany()
                        .HasForeignKey("ID_Artista")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_Artista_Musica_Artistas"),
                    j =>
                    {
                        j.HasKey("ID_Artista", "ID_Musica");
                    });
        });

        modelBuilder.Entity<Genero>(entity =>
        {
            entity.HasKey(e => e.ID_Genero).HasName("PK__Genero__52F05F3D3B4B6C99");

            entity.Property(e => e.Nome_Genero)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Musica>(entity =>
        {
            entity.HasKey(e => e.ID_Musica).HasName("PK__Musica__4E3739E769AF38C1");

            entity.Property(e => e.Inativar_Musica).HasDefaultValue(false);
            entity.Property(e => e.Motivo_Inativacao)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Prazo_Inativacao)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Status).HasDefaultValue(1);
            entity.Property(e => e.Titulo)
                .HasMaxLength(200)
                .IsUnicode(false);

            entity.HasOne(d => d.Id_ArtistaNavigation).WithMany(p => p.Musica)
                .HasForeignKey(d => d.Id_Artista)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Musica_Artistas");

            entity.HasOne(d => d.Id_GeneroNavigation).WithMany(p => p.Musica)
                .HasForeignKey(d => d.Id_Genero)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Musica_Genero");

            entity.HasMany(d => d.ID_Genero).WithMany(p => p.ID_Musica)
                .UsingEntity<Dictionary<string, object>>(
                    "Genero_Musica",
                    r => r.HasOne<Genero>().WithMany()
                        .HasForeignKey("ID_Genero")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_Genero_Musica_Genero"),
                    l => l.HasOne<Musica>().WithMany()
                        .HasForeignKey("ID_Musica")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_Genero_Musica_Musica"),
                    j =>
                    {
                        j.HasKey("ID_Musica", "ID_Genero");
                    });
        });

        modelBuilder.Entity<Playlist>(entity =>
        {
            entity.HasKey(e => e.ID_Playlists).HasName("PK__Playlist__0CEEC387AC55795C");

            entity.Property(e => e.Data_Criacao_Playlists)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Nome_Playlists)
                .HasMaxLength(100)
                .IsUnicode(false);

            entity.HasOne(d => d.Id_UsuarioNavigation).WithMany(p => p.Playlist)
                .HasForeignKey(d => d.Id_Usuario)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Playlist_Usuário");

            entity.HasMany(d => d.ID_Musica).WithMany(p => p.ID_Playlist)
                .UsingEntity<Dictionary<string, object>>(
                    "Playlist_Musica",
                    r => r.HasOne<Musica>().WithMany()
                        .HasForeignKey("ID_Musica")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_Playlist_Musica_Musica"),
                    l => l.HasOne<Playlist>().WithMany()
                        .HasForeignKey("ID_Playlist")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_Playlist_Musica_Playlist"),
                    j =>
                    {
                        j.HasKey("ID_Playlist", "ID_Musica");
                    });
        });

        modelBuilder.Entity<Usuário>(entity =>
        {
            entity.HasKey(e => e.ID_Usuario).HasName("PK__Usuário__DE4431C53260BF61");

            entity.HasIndex(e => e.Email, "UQ__Usuário__A9D105349C493B2B").IsUnique();

            entity.Property(e => e.CaminhoFoto)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Data_Cadastro)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Excluir_Usuario).HasDefaultValue(false);
            entity.Property(e => e.Inativar_Usuario).HasDefaultValue(false);
            entity.Property(e => e.Motivo_Inativacao)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Nome)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Prazo_Inativacao)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Senha)
                .HasMaxLength(100)
                .IsUnicode(false);

            entity.HasMany(d => d.ID_Musica).WithMany(p => p.ID_Usuario)
                .UsingEntity<Dictionary<string, object>>(
                    "Favoritar_Musica",
                    r => r.HasOne<Musica>().WithMany()
                        .HasForeignKey("ID_Musica")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_Favoritar_Musica_Musica"),
                    l => l.HasOne<Usuário>().WithMany()
                        .HasForeignKey("ID_Usuario")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_Favoritar_Musica_Usuário"),
                    j =>
                    {
                        j.HasKey("ID_Usuario", "ID_Musica");
                    });
        });

        modelBuilder.Entity<UsuárioOuvinte>(entity =>
        {
            entity.HasKey(e => e.ID_Usuario_Ouvinte).HasName("PK__UsuárioO__42EB1CEB73F5193E");

            entity.Property(e => e.ID_Usuario_Ouvinte).ValueGeneratedNever();

            entity.HasOne(d => d.ID_Usuario_OuvinteNavigation).WithOne(p => p.UsuárioOuvinte)
                .HasForeignKey<UsuárioOuvinte>(d => d.ID_Usuario_Ouvinte)
                .HasConstraintName("FK_UsuárioOuvinte_Usuário");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
