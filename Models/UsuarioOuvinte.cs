using System;
using System.Collections.Generic;

namespace MusicHubMVC.Models;

public partial class UsuarioOuvinte
{
    public int IdUsuarioOuvinte { get; set; }

    public virtual Usuario IdUsuarioOuvinteNavigation { get; set; } = null!;
}