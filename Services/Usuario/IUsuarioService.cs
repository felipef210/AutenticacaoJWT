using AutenticacaoJWT.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace AutenticacaoJWT.Services;

public interface IUsuarioService
{
    Task<List<UsuarioDTO>> GetUsuarios();
    Task<UsuarioDTO> GetUsuarioById();
    Task Cadastrar([FromBody] CadastroDTO cadastroDTO);
    Task<string> Logar(LoginDTO loginDTO);
}
