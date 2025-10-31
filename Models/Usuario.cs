using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;

namespace AutenticacaoJWT.Models;

public class Usuario : IdentityUser
{
    [Required(ErrorMessage = "Você deve preencher o campo {0}")]
    public required string Nome { get; set; }

    [Required(ErrorMessage = "Você deve preencher o campo {0}")]
    public DateTime DataNascimento { get; set; }
    public Usuario() : base() { }
}
