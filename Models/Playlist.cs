using System;
using System.Collections.Generic;

namespace MusicHubMVC.Models;

public partial class Playlist
{
    public int IdPlaylists { get; set; }

    public string NomePlaylists { get; set; } = null!;

    public int IdUsuario { get; set; }

    public DateTime DataCriacaoPlaylists { get; set; }

    public virtual Usuario IdUsuarioNavigation { get; set; } = null!;

    public virtual ICollection<Musica> IdMusica { get; set; } = new List<Musica>();
}