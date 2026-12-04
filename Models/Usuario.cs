using System;
using System.Collections.Generic;

namespace MusicHubMVC.Models;

public partial class Usuario
{
    public int IdUsuario { get; set; }

    public string Nome { get; set; } = null!;

    public string Email { get; set; } = null!;

    public DateTime? DataCadastro { get; set; }

    public bool? ExcluirUsuario { get; set; }

    public string Senha { get; set; } = null!;

    public string? CaminhoFoto { get; set; }

    public bool? InativarUsuario { get; set; }

    public string? MotivoInativacao { get; set; }

    public string? PrazoInativacao { get; set; }

    public virtual Administrador? Administrador { get; set; }

    public virtual UsuarioOuvinte? UsuarioOuvinte { get; set; }

    public virtual ICollection<Playlist> Playlist { get; set; } = new List<Playlist>();

    public virtual ICollection<Musica> IdMusica { get; set; } = new List<Musica>();
}