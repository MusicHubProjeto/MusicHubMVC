using System;
using System.Collections.Generic;

namespace MusicHubMVC.ViewModels;

public class AccountViewModels
{
    public LoginViewModels Login {get; set;} = new();
    public CadastroViewModels Cadastro {get; set;} = new();
      
}