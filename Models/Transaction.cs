using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace STB_API.Models;

[Table("transaction")]
public class Transaction
{
    [Key][Column("Id_transaction")]
    public int IdTransaction { get; set; }
    [Column("Type transaction")]
    public string TypeTransaction { get; set; } = "";
    [Column("Montant")]
    public float Montant { get; set; }
    [Column("Date transaction")]
    public DateTime DateTransaction { get; set; }
    [Column("Beneficiaire")]
    public int Beneficiaire { get; set; }
    [Column("Numero_compte")]
    public int NumeroCompte { get; set; }
    public CompteBancaire? Compte { get; set; }
    public TransferFlash? TransferFlash { get; set; }
}