using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutenticacaoJWT.DTOs;
using AutenticacaoJWT.Models;
using AutenticacaoJWT.Repository;
using AutenticacaoJWT.Services.Token;
using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace AutenticacaoJWT.Services;

public class UsuarioService : IUsuarioService
{
    private readonly IUsuarioRepository _usuarioRepository;
    private readonly UserManager<Usuario> _userManager;
    private readonly SignInManager<Usuario> _signInManager;
    private readonly IMapper _mapper;
    private readonly ITokenService _tokenService;
    private readonly IHttpContextAccessor _httpContextAcessor;

    public UsuarioService(IUsuarioRepository usuarioRepository, UserManager<Usuario> userManager, SignInManager<Usuario> signInManager, IMapper mapper, ITokenService tokenService, IHttpContextAccessor httpContextAcessor)
    {
        _usuarioRepository = usuarioRepository;
        _userManager = userManager;
        _signInManager = signInManager;
        _mapper = mapper;
        _tokenService = tokenService;
        _httpContextAcessor = httpContextAcessor;
    }

    public async Task Cadastrar([FromBody] CadastroDTO cadastroDTO)
    {
        if (await EmailExiste(cadastroDTO.Email))
            throw new ApplicationException("Email existente!");

        var usuario = _mapper.Map<Usuario>(cadastroDTO);

        IdentityResult resultado = await _userManager.CreateAsync(usuario, cadastroDTO.Senha);

        if (!resultado.Succeeded)
            throw new ApplicationException("Falha ao cadastrar o usuário!");
    }

    public Task<UsuarioDTO> GetUsuarioById()
    {
        throw new NotImplementedException();
    }

    public async Task<List<UsuarioDTO>> GetUsuarios()
    {
        var usuarios = await _usuarioRepository.GetUsuarios();
        var usuariosDTO = _mapper.Map<List<UsuarioDTO>>(usuarios);
        return usuariosDTO;
    }

    public async Task<string> Logar([FromBody]LoginDTO loginDTO)
    {
        var resultado = await _signInManager.PasswordSignInAsync(loginDTO.Email, loginDTO.Senha, false, false);

        if (!resultado.Succeeded)
            throw new ApplicationException("E-mail ou senha inválido.");

        var usuario = _signInManager
            .UserManager
            .Users
            .FirstOrDefault(u => u.Email == loginDTO.Email);

        var token = _tokenService.GerarToken(usuario!);
        return token;
    }

    private async Task<bool> EmailExiste(string email)
    {
        return await _usuarioRepository.EmailExiste(email);
    }
}
