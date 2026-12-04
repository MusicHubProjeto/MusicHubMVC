using System;
using System.Collections.Generic;

namespace MusicHubMVC.Models;

public partial class Artistas
{
    public int ID_Artista { get; set; }

    public string Nome_Artista { get; set; } = null!;

    public string? Biografia { get; set; }

    public DateTime? Data_Criacao_Artista { get; set; }

    public bool? Inativar_Artista { get; set; }

    public string? Motivo_Inativacao { get; set; }

    public string? Prazo_Inativacao { get; set; }

    public virtual ICollection<Musica> Musica { get; set; } = new List<Musica>();

    public virtual ICollection<Musica> ID_Musica { get; set; } = new List<Musica>();
}
