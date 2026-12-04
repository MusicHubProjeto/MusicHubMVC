using System;
using System.Collections.Generic;

namespace MusicHubMVC.Models;

public partial class Musica
{
    public int IdMusica { get; set; }

    public string Titulo { get; set; } = null!;

    public int? DuracaoSegundos { get; set; }

    public int IdArtista { get; set; }

    public int IdGenero { get; set; }

    public int? Status { get; set; }

    public bool? InativarMusica { get; set; }

    public string? MotivoInativacao { get; set; }

    public string? PrazoInativacao { get; set; }

    public virtual Artistas IdArtistaNavigation { get; set; } = null!;

    public virtual Genero IdGeneroNavigation { get; set; } = null!;

    public virtual ICollection<Artistas> IdArtistaNavigationCollection { get; set; } = new List<Artistas>();

    public virtual ICollection<Genero> IdGeneroNavigationCollection { get; set; } = new List<Genero>();

    public virtual ICollection<Playlist> IdPlaylist { get; set; } = new List<Playlist>();

    public virtual ICollection<Usuario> IdUsuario { get; set; } = new List<Usuario>();
}