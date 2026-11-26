namespace ProjetCitoyens.Models;

public static class CategorieActivite
{
    public const string Sports = "Sports";
    public const string Culture = "Culture";
    public const string Loisirs = "Loisirs";
    public const string PleinAir = "Plein air";
    public const string Famille = "Famille";
    public const string Communaute = "Communauté";
    public const string Education = "Éducation";
    public const string Autre = "Autre";

    public static readonly string[] Toutes =
    {
        Sports,
        Culture,
        Loisirs,
        PleinAir,
        Famille,
        Communaute,
        Education,
        Autre
    };
}