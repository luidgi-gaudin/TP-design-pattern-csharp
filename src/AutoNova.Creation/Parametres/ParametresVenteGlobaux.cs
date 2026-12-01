namespace AutoNova.Creation.Parametres;

// Partie C.1 : à transformer en Singleton
public sealed class ParametresVenteGlobaux : IParametresVente
{
    static int _nombreInstancesCreees;
    static readonly Lazy<ParametresVenteGlobaux> _instance =
        new Lazy<ParametresVenteGlobaux>(() => new ParametresVenteGlobaux());

    ParametresVenteGlobaux()
    {
        Thread.Sleep(50); // simule le chargement des paramètres depuis la base de données
        Interlocked.Increment(ref _nombreInstancesCreees);
    }

    public static ParametresVenteGlobaux Instance => _instance.Value;

    /// <summary>Compteur de diagnostic, utilisé par les tests. Ne pas modifier.</summary>
    public static int NombreInstancesCreees => _nombreInstancesCreees;

    public decimal TauxTva => 0.20m;
    public decimal TauxCreditSociete => 0.049m;
}
