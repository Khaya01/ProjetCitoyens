namespace ProjetCitoyens.Security;

// Les differents rôles dans l'application
public static class Roles
{
    public const string Moderateur = "Moderateur";
    public const string Gestionnaire = "Gestionnaire";
    public const string SuperAdmin = "SuperAdmin";
}

// Les politiques d'autorisation 
public static class Policies
{
    public const string PeutApprouver = "PeutApprouver";
    public const string PeutGererActivites = "PeutGererActivites";
    public const string PeutSupprimer = "PeutSupprimer";
    public const string PeutValiderPropositions = "PeutValiderPropositions";
}