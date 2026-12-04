using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MusicHubMVC.Data;
using MusicHubMVC.Models;

namespace MusicHubMVC.Controllers;

public class UsuariosController : Controller
{
    private readonly AppDbContext _context;

    public UsuariosController(AppDbContext context)
    {
        _context = context;
    }

    // GET: /Usuarios/Editar/1
    [HttpGet]
    public async Task<IActionResult> Editar(int id)
    {
        var usuario = await _context.Usuario
            .Include(u => u.Administrador)
            .Include(u => u.UsuarioOuvinte)
            .FirstOrDefaultAsync(u => u.IdUsuario == id && !(u.ExcluirUsuario ?? false));

        if (usuario == null)
            return NotFound();

        ViewBag.TipoPerfil = usuario.Administrador != null ? "Administrador" : "Ouvinte";
        return View(usuario);
    }

    // POST: /Usuarios/Editar/1
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Editar(int id, string nome, string email, string status, string? motivoInativacao, string? prazoInativacao)
    {
        var usuario = await _context.Usuario
            .Include(u => u.Administrador)
            .FirstOrDefaultAsync(u => u.IdUsuario == id && !(u.ExcluirUsuario ?? false));

        if (usuario == null)
            return NotFound();

        ViewBag.TipoPerfil = usuario.Administrador != null ? "Administrador" : "Ouvinte";

        bool emailEmUso = await _context.Usuario
            .AnyAsync(u => u.Email == email && u.IdUsuario != id);

        if (emailEmUso)
        {
            ViewBag.Erro = "Este e-mail já está cadastrado para outro usuário.";
            return View(usuario);
        }

        // inativar
        bool inativar = status == "inativo";
        if (inativar && (string.IsNullOrWhiteSpace(motivoInativacao) || string.IsNullOrWhiteSpace(prazoInativacao)))
        {
            ViewBag.Erro = "Ao inativar um usuário, o Motivo e o Prazo de Inativação são obrigatórios.";
            usuario.InativarUsuario = true;
            return View(usuario);
        }

        usuario.Nome = nome.Trim();
        usuario.Email = email.Trim();
        usuario.InativarUsuario = inativar;
        usuario.MotivoInativacao = inativar ? motivoInativacao?.Trim() : null;
        usuario.PrazoInativacao = inativar ? prazoInativacao?.Trim() : null;

        await _context.SaveChangesAsync();

        TempData["Sucesso"] = "Alterações salvas com sucesso!";
        return RedirectToAction(nameof(Editar), new { id = usuario.IdUsuario });
    }

   //post: /Usuarios/RedefinirSenha/1
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RedefinirSenha(int id)
    {
        var usuario = await _context.Usuario.FindAsync(id);
        if (usuario == null)
            return NotFound();

        TempData["Sucesso"] = $"Link de redefinição de senha enviado para {usuario.Email}.";
        return RedirectToAction(nameof(Editar), new { id = usuario.IdUsuario });
    }

    // POST: /Usuarios/Excluir/1
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Excluir(int id)
    {
        var usuario = await _context.Usuario.FindAsync(id);
        if (usuario == null)
            return NotFound();

        usuario.ExcluirUsuario = true;
        await _context.SaveChangesAsync();

        return RedirectToAction("Index");
    }
}