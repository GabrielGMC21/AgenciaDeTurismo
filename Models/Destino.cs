using System.ComponentModel.DataAnnotations;

namespace AgenciaDeTurismo.Models
{
    public class Destino
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "O nome do destino é obrigatório.")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "O nome do destino deve ter no máximo 100 caracteres.")]
        public string Nome { get; set; }
        [Required(ErrorMessage = "O país do destino é obrigatório.")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "O país do destino deve ter no máximo 100 caracteres.")]
        public string Pais { get; set; }

        public List<PacoteTuristico> PacotesTuristicos { get; set; } = new List<PacoteTuristico>();
    }
}
