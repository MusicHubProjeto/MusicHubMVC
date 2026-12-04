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

    public virtual DbSet<Usuario> Usuario { get; set; }

    public virtual DbSet<UsuarioOuvinte> UsuarioOuvinte { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Administrador>(entity =>
        {
            entity.HasKey(e => e.IdAdministrador);

            entity.Property(e => e.IdAdministrador)
                .HasColumnName("ID_Administrador")
                .ValueGeneratedNever();

            entity.HasOne(d => d.IdAdministradorNavigation).WithOne(p => p.Administrador)
                .HasForeignKey<Administrador>(d => d.IdAdministrador)
                .HasConstraintName("FK_Administrador_Usuário");
        });

        modelBuilder.Entity<Artistas>(entity =>
        {
            entity.HasKey(e => e.IdArtista);

            entity.Property(e => e.IdArtista).HasColumnName("ID_Artista");
            entity.Property(e => e.Biografia)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.DataCriacaoArtista)
                .HasColumnName("Data_Criacao_Artista")
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.InativarArtista)
                .HasColumnName("Inativar_Artista")
                .HasDefaultValue(false);
            entity.Property(e => e.MotivoInativacao)
                .HasColumnName("Motivo_Inativacao")
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.NomeArtista)
                .HasColumnName("Nome_Artista")
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.PrazoInativacao)
                .HasColumnName("Prazo_Inativacao")
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Genero>(entity =>
        {
            entity.HasKey(e => e.IdGenero);

            entity.Property(e => e.IdGenero).HasColumnName("ID_Genero");
            entity.Property(e => e.NomeGenero)
                .HasColumnName("Nome_Genero")
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Musica>(entity =>
        {
            entity.HasKey(e => e.IdMusica);

            entity.Property(e => e.IdMusica).HasColumnName("ID_Musica");
            entity.Property(e => e.DuracaoSegundos).HasColumnName("Duracao_Segundos");
            entity.Property(e => e.IdArtista).HasColumnName("Id_Artista");
            entity.Property(e => e.IdGenero).HasColumnName("Id_Genero");
            entity.Property(e => e.InativarMusica)
                .HasColumnName("Inativar_Musica")
                .HasDefaultValue(false);
            entity.Property(e => e.MotivoInativacao)
                .HasColumnName("Motivo_Inativacao")
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.PrazoInativacao)
                .HasColumnName("Prazo_Inativacao")
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Status).HasDefaultValue(1);
            entity.Property(e => e.Titulo)
                .HasMaxLength(200)
                .IsUnicode(false);

            entity.HasOne(d => d.IdArtistaNavigation).WithMany(p => p.Musica)
                .HasForeignKey(d => d.IdArtista)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Musica_Artistas");

            entity.HasOne(d => d.IdGeneroNavigation).WithMany(p => p.Musica)
                .HasForeignKey(d => d.IdGenero)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Musica_Genero");

            entity.HasMany(d => d.IdGeneroNavigationCollection).WithMany(p => p.IdMusica)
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

            entity.HasMany(d => d.IdArtistaNavigationCollection).WithMany(p => p.IdMusica)
                .UsingEntity<Dictionary<string, object>>(
                    "Artista_Musica",
                    r => r.HasOne<Artistas>().WithMany()
                        .HasForeignKey("ID_Artista")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_Artista_Musica_Artistas"),
                    l => l.HasOne<Musica>().WithMany()
                        .HasForeignKey("ID_Musica")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_Artista_Musica_Musica"),
                    j =>
                    {
                        j.HasKey("ID_Artista", "ID_Musica");
                    });
        });

        modelBuilder.Entity<Playlist>(entity =>
        {
            entity.HasKey(e => e.IdPlaylists);

            entity.Property(e => e.IdPlaylists).HasColumnName("ID_Playlists");
            entity.Property(e => e.DataCriacaoPlaylists)
                .HasColumnName("Data_Criacao_Playlists")
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.IdUsuario).HasColumnName("Id_Usuario");
            entity.Property(e => e.NomePlaylists)
                .HasColumnName("Nome_Playlists")
                .HasMaxLength(100)
                .IsUnicode(false);

            entity.HasOne(d => d.IdUsuarioNavigation).WithMany(p => p.Playlist)
                .HasForeignKey(d => d.IdUsuario)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Playlist_Usuário");

            entity.HasMany(d => d.IdMusica).WithMany(p => p.IdPlaylist)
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

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.ToTable("Usuário");

            entity.HasKey(e => e.IdUsuario);

            entity.HasIndex(e => e.Email).IsUnique();

            entity.Property(e => e.IdUsuario).HasColumnName("ID_Usuario");
            entity.Property(e => e.CaminhoFoto)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.DataCadastro)
                .HasColumnName("Data_Cadastro")
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.ExcluirUsuario)
                .HasColumnName("Excluir_Usuario")
                .HasDefaultValue(false);
            entity.Property(e => e.InativarUsuario)
                .HasColumnName("Inativar_Usuario")
                .HasDefaultValue(false);
            entity.Property(e => e.MotivoInativacao)
                .HasColumnName("Motivo_Inativacao")
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Nome)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.PrazoInativacao)
                .HasColumnName("Prazo_Inativacao")
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Senha)
                .HasMaxLength(100)
                .IsUnicode(false);

            entity.HasMany(d => d.IdMusica).WithMany(p => p.IdUsuario)
                .UsingEntity<Dictionary<string, object>>(
                    "Favoritar_Musica",
                    r => r.HasOne<Musica>().WithMany()
                        .HasForeignKey("ID_Musica")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_Favoritar_Musica_Musica"),
                    l => l.HasOne<Usuario>().WithMany()
                        .HasForeignKey("ID_Usuario")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_Favoritar_Musica_Usuário"),
                    j =>
                    {
                        j.HasKey("ID_Usuario", "ID_Musica");
                    });
        });

        modelBuilder.Entity<UsuarioOuvinte>(entity =>
        {
            entity.ToTable("UsuárioOuvinte");

            entity.HasKey(e => e.IdUsuarioOuvinte);

            entity.Property(e => e.IdUsuarioOuvinte)
                .HasColumnName("ID_Usuario_Ouvinte")
                .ValueGeneratedNever();

            entity.HasOne(d => d.IdUsuarioOuvinteNavigation).WithOne(p => p.UsuarioOuvinte)
                .HasForeignKey<UsuarioOuvinte>(d => d.IdUsuarioOuvinte)
                .HasConstraintName("FK_UsuárioOuvinte_Usuário");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}