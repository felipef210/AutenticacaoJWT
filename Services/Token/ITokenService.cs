using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutenticacaoJWT.Models;

namespace AutenticacaoJWT.Services.Token;

public interface ITokenService
{
    string GerarToken(Usuario usuario);
}
