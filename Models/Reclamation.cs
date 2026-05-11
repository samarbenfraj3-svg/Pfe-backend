using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace STB_API.Models;

[Table("reclamation")]
public class Reclamation
{
    [Key][Column("id_reclamation")]
    public int IdReclamation { get; set; }
    [Column("sujet")]
    public string Sujet { get; set; } = "";
    [Column("description")]
    public string Description { get; set; } = "";
    [Column("date_soumission")]
    public DateTime DateSoumission { get; set; }
    [Column("statut_reclamation")]
    public string StatutReclamation { get; set; } = "En Analyse";
    [Column("reponseAI")]
    public string ReponseAI { get; set; } = "";
    [Column("traiterAI")]
    public bool TraiterAI { get; set; }
    [Column("transferAgence")]
    public bool TransferAgence { get; set; }
    [Column("Cin_user")]
    public int CinUser { get; set; }
    public User? User { get; set; }
}