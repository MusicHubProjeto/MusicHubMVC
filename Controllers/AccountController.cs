using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using MusicHubMVC.Data;
using MusicHubMVC.Models;
using MusicHubMVC.ViewModels;

namespace MusicHubMVC.Controllers
{
    [Route("[controller]")]
    public class AccountController : Controller
    {
        
        private readonly AppDbContext _context;

        public AccountController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Index(string painel = "login")
        {
            ViewBag.Painel = painel;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult>Logar(LoginViewModels login)
        {
            if(!ModelState.IsValid)
            {
                return View("Index", new AccountViewModels{Login = login});
            }

            // var email = login.Email.Trim();
            // var usuario = login.Email.Trim();

            // if(Usuário == null || Usuário.Senha != login.Senha)
            // {
            //     ModelState.AddModelError("Login.Senha", "Email ou senha está errado");
            //     return View("Index", new AccountViewModels{Login = login});
            // }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier,"1"),
                new Claim(ClaimTypes.Name,"Usuario Teste"),
                new Claim(ClaimTypes.Email, login.Email),
            };

            var identity = new ClaimsIdentity(claims, "Cookies");
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync("Cookies", principal);

            return RedirectToAction("Index", "Home");
        }
       
        [HttpPost]
         public async Task<IActionResult>Logout()
        {
            await HttpContext.SignOutAsync("MusicHubCookie");
            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        public async Task<IActionResult>Cadastro(CadastroViewModels cadastro)
        {
            if(!ModelState.IsValid)
            {
                return View("Index", new AccountViewModels{Cadastro = cadastro});
            }

            return RedirectToAction("Index","Home");
        }

        
    }
}