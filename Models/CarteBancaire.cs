using System.ComponentModel.DataAnnotations;

using System.ComponentModel.DataAnnotations.Schema;



namespace STB_API.Models;



[Table("carte_bancaire")]

public class CarteBancaire

{

    [Key][Column("numero_carte")]

    public int NumeroCarte { get; set; }

    [Column("plafond_mensuel")]

    public float PlafondMensuel { get; set; }

    [Column("nom_titulaire")]

    public string NomTitulaire { get; set; } = "";

    [Column("code")]

    public int Code { get; set; }

    [Column("Numero_compte")]

    public int NumeroCompte { get; set; }

    public CompteBancaire? Compte { get; set; }

}