using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace STB_API.Models;

[Table("facture")]
public class Facture
{
    [Key][Column("codeBarre")]
    public string CodeBarre { get; set; } = "";
    [Column("montant")]
    public float Montant { get; set; }
    [Column("founisseur")]
    public string Fournisseur { get; set; } = "";
    [Column("Numero_compte")]
    public int NumeroCompte { get; set; }
    public CompteBancaire? Compte { get; set; }
}