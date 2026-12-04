using System;
using System.Collections.Generic;

namespace MusicHubMVC.Models;

public partial class Administrador
{
    public int ID_Administrador { get; set; }

    public virtual Usuário ID_AdministradorNavigation { get; set; } = null!;
}
