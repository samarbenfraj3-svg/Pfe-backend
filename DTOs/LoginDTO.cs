namespace STB_API.DTOs;

public class LoginDTO
{
    public string Email { get; set; } = "";
    public string Mdp { get; set; } = "";
}

public class TransferFlashDTO
{
    public int CinSource { get; set; }
    public int RIBBeneficiaire { get; set; }
    public float Montant { get; set; }
    public string Mode { get; set; } = "RIB manuel";
    public bool FaceIDValide { get; set; }
}

public class PayerFactureDTO
{
    public int CinUser { get; set; }
    public string CodeBarre { get; set; } = "";
    public float Montant { get; set; }
    public string Fournisseur { get; set; } = "STEG";
}

public class ReclamationDTO
{
    public int CinUser { get; set; }
    public string Sujet { get; set; } = "";
    public string Description { get; set; } = "";
}

public class ChatDTO
{
    public string Message { get; set; } = "";
    public int? CinUser { get; set; }
}

public class UpdateUserDTO
{
    public string? Telephone { get; set; }
    public string? Adresse { get; set; }
    public string? Email { get; set; }
}

public class ChangerMdpDTO
{
    public string AncienMdp { get; set; } = "";
    public string NouveauMdp { get; set; } = "";
    public string ConfirmationMdp { get; set; } = "";
}