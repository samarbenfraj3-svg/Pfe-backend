using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace STB_API.Models;

[Table("transferflash")]
public class TransferFlash
{
    [Key][Column("id_transfer")]
    public int IdTransfer { get; set; }

    [Column("mode_transfer")]
    public string ModeTransfer { get; set; } = "";

    [Column("qrCode")]
    public int QrCode { get; set; }

    [Column("RIB_beneficier")]
    public int RIBBeneficier { get; set; }

    [Column("montant")]
    public float Montant { get; set; }

    [Column("faceIDValide")]
    public bool FaceIDValide { get; set; }

    [Column("Id_transaction")]
    public int? IdTransaction { get; set; } // Badelneha Nullable khater meloul ma famech transaction

    [Column("nom_beneficier")]
    public string NomBeneficier { get; set; } = ""; // El colonne el jdida

    public Transaction? Transaction { get; set; }
}