using Microsoft.Extensions.DependencyInjection;

namespace AutoNova.Creation;

/// <summary>Le seul endroit où l'on choisit les classes concrètes et leur durée de vie.</summary>
public static class Composition
{
    // Partie C.2
    public static IServiceCollection AjouterAutoNova(this IServiceCollection services) =>
        // TODO : enregistrer IParametresVente, ConfigurationBuilder, Packs et ConseillerSociete
        services;
}
