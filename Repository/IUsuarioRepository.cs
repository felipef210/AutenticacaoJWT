using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutenticacaoJWT.Models;

namespace AutenticacaoJWT.Repository;

public interface IUsuarioRepository
{
    Task<List<Usuario>> GetUsuarios();
    Task<Usuario> GetUsuarioById(string id);
    Task<bool> EmailExiste(string email);
}
