using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace AgenciaDeTurismo.Models
{
    public class Cliente : IdentityUser
    {
        //Como a classe Cliente herda de IdentityUser, ela já possui propriedades como ID e Email.
        [Required(ErrorMessage = "O nome do cliente é obrigatório.")]
        [MinLength(3, ErrorMessage = "O nome do cliente deve ter pelo menos 3 caracteres.")]
        public string Nome { get; set; }

        public List<Reserva> Reservas { get; set; } = new List<Reserva>();
    }
}
