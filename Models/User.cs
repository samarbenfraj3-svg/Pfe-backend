using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace STB_API.Models;

[Table("user")]
public class User
{
    [Key][Column("Cin")]
    public int Cin { get; set; }
    [Column("Nom")]
    public string Nom { get; set; } = "";
    [Column("Prenom")]
    public string Prenom { get; set; } = "";
    [Column("Date naissance")]
    public DateTime DateNaissance { get; set; }
    [Column("Adresse")]
    public string Adresse { get; set; } = "";
    [Column("Telephone")]
    public string Telephone { get; set; } = "";
    [Column("Email")]
    public string Email { get; set; } = "";
    [Column("Mdp")]
    public string Mdp { get; set; } = "";
    public CompteBancaire? Compte { get; set; }
    public ICollection<Reclamation> Reclamations { get; set; } = new List<Reclamation>();
}