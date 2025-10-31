using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutenticacaoJWT.DTOs;
using AutenticacaoJWT.Services;
using Microsoft.AspNetCore.Mvc;

namespace AutenticacaoJWT.Controllers;

[ApiController]
[Route("[controller]")]
public class UsuarioController : ControllerBase
{
    private readonly IUsuarioService _usuarioService;

    public UsuarioController(IUsuarioService usuarioService)
    {
        _usuarioService = usuarioService;
    }

    [HttpGet]
    public async Task<List<UsuarioDTO>> GetUsuarios()
    {
        var usuariosDTO = await _usuarioService.GetUsuarios();
        return usuariosDTO;
    }

    [HttpPost("cadastro")]
    public async Task<IActionResult> Cadastrar([FromBody] CadastroDTO cadastroDTO)
    {
        await _usuarioService.Cadastrar(cadastroDTO);
        return Ok("Cadastro efetuado com sucesso!");
    }

    [HttpPost("login")]
    public async Task<IActionResult> Logar([FromBody] LoginDTO loginDTO)
    {
        var token = await _usuarioService.Logar(loginDTO);
        return Ok(token);
    }
}
