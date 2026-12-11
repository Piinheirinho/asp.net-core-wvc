using System.ComponentModel.DataAnnotations;
namespace EmployeesManagement.Models
{
    public class Service
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "O Serviço é obrigatório.")]
        [StringLength(100, MinimumLength = 3)]
        public string Servico  { get; set; } = string.Empty;

        [Range(1, 100000, ErrorMessage = "O ValorHora deve ser um valor positivo.")]
        public decimal ValorHora { get; set; }

        public bool Activo { get; set; } = false;
    }
}