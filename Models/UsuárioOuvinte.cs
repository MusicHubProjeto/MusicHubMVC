using System;
using System.Collections.Generic;

namespace MusicHubMVC.Models;

public partial class UsuárioOuvinte
{
    public int ID_Usuario_Ouvinte { get; set; }
     
    public virtual Usuário ID_Usuario_OuvinteNavigation { get; set; } = null!; 
}
