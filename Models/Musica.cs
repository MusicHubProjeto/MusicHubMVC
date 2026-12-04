using System;
using System.Collections.Generic;

namespace MusicHubMVC.Models;

public partial class Musica
{
    public int ID_Musica { get; set; }

    public string Titulo { get; set; } = null!;

    public int? Duracao_Segundos { get; set; }

    public int Id_Artista { get; set; }

    public int Id_Genero { get; set; }

    public int? Status { get; set; }

    public bool? Inativar_Musica { get; set; }

    public string? Motivo_Inativacao { get; set; }

    public string? Prazo_Inativacao { get; set; }

    public virtual Artistas Id_ArtistaNavigation { get; set; } = null!;

    public virtual Genero Id_GeneroNavigation { get; set; } = null!;

    public virtual ICollection<Artistas> ID_Artista { get; set; } = new List<Artistas>();

    public virtual ICollection<Genero> ID_Genero { get; set; } = new List<Genero>();

    public virtual ICollection<Playlist> ID_Playlist { get; set; } = new List<Playlist>();

    public virtual ICollection<Usuário> ID_Usuario { get; set; } = new List<Usuário>();
}
