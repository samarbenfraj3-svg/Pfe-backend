using System.ComponentModel.DataAnnotations;

using System.ComponentModel.DataAnnotations.Schema;



namespace STB_API.Models;



[Table("compte_bancaire")]

public class CompteBancaire

{

    [Key][Column("Numero_compte")]

    public int NumeroCompte { get; set; }

    [Column("RIB")]

    public int RIB { get; set; }

    [Column("Solde")]

    public float Solde { get; set; }

    [Column("Retrait_bloque")]

    public bool RetraitBloque { get; set; }

    [Column("Plafond")]

    public float Plafond { get; set; }

    [Column("Cin_user")]

    public int CinUser { get; set; }

    public User? User { get; set; }

    public ICollection<CarteBancaire> Cartes { get; set; } = new List<CarteBancaire>();

    public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();

    public ICollection<Facture> Factures { get; set; } = new List<Facture>();

}