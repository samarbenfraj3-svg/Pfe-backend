using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace STB_API.Models // <--- TRÈS IMPORTANT : Doit être identique au using
{
    [Table("systemeai")]
    public class SystemeAi
    {
        [Key]
        public int id { get; set; }
        public string? categorie { get; set; }
        public int ordre { get; set; }
        public string? question_texte { get; set; }
        public string? champ_cible { get; set; }
    }
}