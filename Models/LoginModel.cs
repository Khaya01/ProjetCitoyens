namespace ProjetCitoyens.Models;

public class LoginModel
{
    public string Identifiant { get; set; } = "";

    public string MotDePasse { get; set; } = "";

    public bool SeSouvenir { get; set; }
}