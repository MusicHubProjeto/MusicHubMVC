using System;
using System.Collections.Generic;

namespace MusicHubMVC.Models;

public partial class Usuário
{
    public int ID_Usuario { get; set; }

    public string Nome { get; set; } = null!;

    public string Email { get; set; } = null!;

    public DateTime? Data_Cadastro { get; set; }

    public bool? Excluir_Usuario { get; set; }

    public string Senha { get; set; } = null!;

    public string? CaminhoFoto { get; set; }

    public bool? Inativar_Usuario { get; set; }

    public string? Motivo_Inativacao { get; set; }

    public string? Prazo_Inativacao { get; set; }

    public virtual Administrador? Administrador { get; set; }

    public virtual ICollection<Playlist> Playlist { get; set; } = new List<Playlist>();

    public virtual UsuárioOuvinte? UsuárioOuvinte { get; set; }

    public virtual ICollection<Musica> ID_Musica { get; set; } = new List<Musica>();
}
