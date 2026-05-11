using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace STB_API.Models;

[Table("beneficiaire")]
public class Beneficiaire
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("nom")]
    public string Nom { get; set; } = "";

    [Column("prenom")]
    public string Prenom { get; set; } = "";

    [Column("rib")]
    public string RIB { get; set; } = "";

    [Column("cin_user")]
    public int CinUser { get; set; }
}