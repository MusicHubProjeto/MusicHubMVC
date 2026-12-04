using System;
using System.Collections.Generic;

namespace MusicHubMVC.ViewModels;

public class CadastroViewModels
{
    public string Nome { get; set; } = null!;
     public string Email { get; set; } = null!;

    
    public string Senha { get; set; } = null!;
    public string ConfirmarSenha { get; set; } = null!;
}