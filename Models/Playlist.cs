using System;
using System.Collections.Generic;

namespace MusicHubMVC.Models;

public partial class Playlist
{
    public int ID_Playlists { get; set; }

    public string Nome_Playlists { get; set; } = null!;

    public int Id_Usuario { get; set; }

    public DateTime Data_Criacao_Playlists { get; set; }

    public virtual Usuário Id_UsuarioNavigation { get; set; } = null!;

    public virtual ICollection<Musica> ID_Musica { get; set; } = new List<Musica>();
}
