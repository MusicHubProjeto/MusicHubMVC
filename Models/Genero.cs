using System;
using System.Collections.Generic;

namespace MusicHubMVC.Models;

public partial class Genero
{
    public int ID_Genero { get; set; }

    public string Nome_Genero { get; set; } = null!;

    public virtual ICollection<Musica> Musica { get; set; } = new List<Musica>();

    public virtual ICollection<Musica> ID_Musica { get; set; } = new List<Musica>();
}
