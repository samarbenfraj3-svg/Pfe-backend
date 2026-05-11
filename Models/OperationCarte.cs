using System.ComponentModel.DataAnnotations;

namespace STB_API.Models
{
    public class OperationCarte
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int NumeroCarte { get; set; }

        [Required]
        [StringLength(20)]
        public string TypeOperation { get; set; } = string.Empty; // BLOCAGE, DEBLOCAGE, OPPOSITION, ANNULATION

        public DateTime DateOperation { get; set; } = DateTime.Now;

        [StringLength(20)]
        public string Statut { get; set; } = "SUCCESS"; // SUCCESS, ECHEC
    }
}