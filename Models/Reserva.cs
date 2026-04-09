using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AgenciaDeTurismo.Models
{
    public class Reserva
    {   
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "O nome da reserva é obrigatório.")]
        [MinLength(3, ErrorMessage = "O nome da reserva deve ter pelo menos 3 caracteres.")]
        [MaxLength(100, ErrorMessage = "O nome da reserva deve ter no máximo 100 caracteres.")]
        [Display(Name = "Nome da Reserva")]
        public string NomeReserva { get; set; } = string.Empty;

        public string? ClienteId { get; set; }
        [ForeignKey("ClienteId")]
        public Cliente? Cliente { get; set; }
        
        [Required(ErrorMessage = "Selecionar um pacote turístico é obrigatório.")]
        [Range(1, int.MaxValue, ErrorMessage = "Selecionar um pacote turístico válido.")]
        [Display(Name = "Pacote Turístico")]
        public int PacoteTuristicoId { get; set; }
        [ForeignKey("PacoteTuristicoId")]
        public PacoteTuristico? PacoteTuristico { get; set; }
        
        [Required(ErrorMessage = "A data da reserva é obrigatória.")]
        [DataType(DataType.DateTime)]
        [Display(Name = "Data da Reserva")]
        public DateTime DataReserva { get; set; } = DateTime.Now;

        public delegate void CapacityReachedHandler(string message);

        public event CapacityReachedHandler? CapacityReached;

        public void VerificarCapacidade(int totalReservas, int capacidadeMaxima)
        {
            if (totalReservas > capacidadeMaxima)
            {
                OnCapacityReached("Capacidade do pacote atingida!");
            }
        }

        protected virtual void OnCapacityReached(string message)
        {
            CapacityReached?.Invoke(message);
        }
    }
}
