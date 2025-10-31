using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace AutenticacaoJWT.DTOs;

public class CadastroDTO
{
    [Required(ErrorMessage = "Você deve preencher o campo {0}")]
    public required string Nome { get; set; }
    [Required(ErrorMessage = "Você deve preencher o campo {0}")]
    public required string Email { get; set; }
    [Required(ErrorMessage = "Você deve preencher o campo {0}")]
    public required DateTime DataNascimento { get; set; }
    [Required(ErrorMessage = "Você deve preencher o campo {0}")]
    [DataType(DataType.Password)]
    public required string Senha { get; set; }
    [Compare("Senha")]
    public required string ConfirmarSenha { get; set; }
}
