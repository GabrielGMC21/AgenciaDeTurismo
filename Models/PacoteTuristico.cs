using System.ComponentModel.DataAnnotations;

namespace AgenciaDeTurismo.Models
{
    public class PacoteTuristico
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "O título do pacote turístico é obrigatório.")]
        [StringLength(100, ErrorMessage = "O título do pacote turístico deve ter no máximo 100 caracteres.")]
        public string Titulo { get; set; }

        [Required(ErrorMessage = "A data de início do pacote turístico é obrigatória.")]
        public DateTime DataInicio { get; set; }

        [Required(ErrorMessage = "A capacidade máxima do pacote turístico é obrigatória.")]
        [Range(1, int.MaxValue, ErrorMessage = "A capacidade máxima deve ser um número positivo.")]
        public int CapacidadeMaxima { get; set; }

        [Required(ErrorMessage = "O preço do pacote turístico é obrigatório.")]
         [Range(0.01, 999999.99, ErrorMessage = "O preço deve ser maior que zero.")]
        public decimal Preco { get; set; }
        public List<Destino> Destinos { get; set; } = new List<Destino>();

        public bool IsDeleted { get; set; } = false;
    }
}
