using AutoNova.Creation.Domaine;
using AutoNova.Creation.Parametres;

namespace AutoNova.Creation.Configurateur;

/// <summary>Les étapes de configuration d'un véhicule (le Builder). TResultat : ce que produit le builder.</summary>
public interface IConfigurateur<out TResultat>
{
    void PourModele(Modele modele);
    void EnCouleur(string couleur);
    void AvecOption(Option option);
    TResultat Resultat();
}

public sealed record Configuration(
    Modele Modele,
    string Couleur,
    IReadOnlyList<Option> Options,
    decimal PrixHt,
    decimal PrixTtc);

// Partie B.1 : le builder qui produit une Configuration validée et chiffrée
public class ConfigurationBuilder(IParametresVente parametres) : IConfigurateur<Configuration>
{
    readonly List<Option> _options = [];
    string _couleur = "blanc";
    Modele? _modele;

    public void PourModele(Modele modele) => _modele = modele;

    public void EnCouleur(string couleur) => _couleur = couleur;

    public void AvecOption(Option option)
    {
        if (!_options.Contains(option))
            _options.Add(option);
    }

    /// <summary>
    ///     Valide puis chiffre la configuration. La validation est faite ici, à la fin :
    ///     les étapes peuvent être appelées dans n'importe quel ordre (option avant modèle, par exemple).
    /// </summary>
    public Configuration Resultat()
    {
        var modele = _modele ?? throw new InvalidOperationException("Aucun modèle n'a été choisi.");

        var incompatible = _options.FirstOrDefault(o => o.ReserveeA is { } type && type != modele.Type);
        if (incompatible is not null)
            throw new InvalidOperationException(
                $"L'option « {incompatible.Libelle} » est réservée au type {incompatible.ReserveeA} : "
              + $"impossible sur {modele.Nom} ({modele.Type}).");

        // Copie : la configuration produite ne doit plus changer si l'on continue d'utiliser le builder.
        IReadOnlyList<Option> options = [.. _options];
        decimal prixHt = modele.PrixHt + options.Sum(o => o.PrixHt);
        decimal prixTtc = Math.Round(prixHt * (1 + parametres.TauxTva), 2);

        return new Configuration(modele, _couleur, options, prixHt, prixTtc);
    }
}

// Partie B.3 : un second builder, autre représentation des mêmes étapes
public class FicheTexteBuilder : IConfigurateur<string>
{
    readonly List<Option> _options = [];
    string _couleur = "blanc";
    Modele? _modele;

    public void PourModele(Modele modele) => _modele = modele;

    public void EnCouleur(string couleur) => _couleur = couleur;

    public void AvecOption(Option option)
    {
        if (!_options.Contains(option))
            _options.Add(option);
    }

    public string Resultat()
    {
        var modele = _modele ?? throw new InvalidOperationException("Aucun modèle n'a été choisi.");
        string texte = $"{modele.Nom} · {_couleur}";
        foreach (var options in _options)
        {
            texte += $"\n+ {options.Libelle}";
        }
        return texte;
    }
}

// Partie B.2 : le directeur
public class Packs
{
    public TResultat Famille<TResultat>(IConfigurateur<TResultat> configurateur, Modele modele)
    {
        configurateur.PourModele(modele);
        configurateur.EnCouleur("gris");
        configurateur.AvecOption(Catalogue.Gps);
        configurateur.AvecOption(Catalogue.Attelage);
        return configurateur.Resultat();
    }

    public TResultat Urbain<TResultat>(IConfigurateur<TResultat> configurateur, Modele modele)
    {
        configurateur.PourModele(modele);
        configurateur.EnCouleur("blanc");
        configurateur.AvecOption(Catalogue.Gps);
        configurateur.AvecOption(Catalogue.TopCase);
        return configurateur.Resultat();
    }
}
