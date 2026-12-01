# TP 1 · Réponses

Binôme :

## Partie A · Factory Method

1. Diagramme de classes et participants :

```mermaid
classDiagram
  class Conseiller {
    <<abstract>>
    +Proposer(client, montantTtc) Proposition
    #CreerFinancement()* IFinancement
  }
  class ConseillerParticulier {
    #CreerFinancement() IFinancement
  }
  class ConseillerSociete {
    -parametres : IParametresVente
    #CreerFinancement() IFinancement
  }
  class ConseillerLoa {
    #CreerFinancement() IFinancement
  }
  class IFinancement {
    <<interface>>
    +Nom : string
    +DureeMois : int
    +Mensualite(montantTtc) decimal
    +CoutTotal(montantTtc) decimal
  }
  class PaiementComptant
  class CreditClassique
  class LocationAvecOptionAchat
  class Proposition {
    <<record>>
  }

  Conseiller <|-- ConseillerParticulier
  Conseiller <|-- ConseillerSociete
  Conseiller <|-- ConseillerLoa
  IFinancement <|.. PaiementComptant
  IFinancement <|.. CreditClassique
  IFinancement <|.. LocationAvecOptionAchat
  Conseiller ..> IFinancement : utilise
  Conseiller ..> Proposition : crée
  ConseillerParticulier ..> PaiementComptant : crée
  ConseillerSociete ..> CreditClassique : crée
  ConseillerLoa ..> LocationAvecOptionAchat : crée
```

| Participant     | Classe(s)                                                                                    |
|-----------------|----------------------------------------------------------------------------------------------|
| Creator         | `Conseiller` (déclare la fabrique abstraite `CreerFinancement` et l'utilise dans `Proposer`) |
| ConcreteCreator | `ConseillerParticulier`, `ConseillerSociete`, `ConseillerLoa`                                |
| Product         | `IFinancement`                                                                               |
| ConcreteProduct | `PaiementComptant`, `CreditClassique`, `LocationAvecOptionAchat`                             |

2. Pour ajouter la LOA, nous avons seulement **ajouté** du code : la classe `LocationAvecOptionAchat` dans
   `Financements.cs` (un nouveau produit concret) et la classe `ConseillerLoa` dans `Conseillers.cs` (un nouveau
   créateur concret). Aucune ligne existante n'a été modifiée : ni `Conseiller.Proposer`, ni les autres conseillers ou
   financements, ni le code client qui ne manipule que `Conseiller`. C'est le principe **ouvert/fermé** (O de SOLID) :
   le code est ouvert à l'extension (un nouveau mode de financement) mais fermé à la modification.

3. La méthode de fabrique est un **détail d'implémentation** de l'algorithme `Proposer` : c'est le point de variation
   que les sous-classes redéfinissent, pas un service offert aux clients. `protected` la rend visible et redéfinissable
   par les sous-classes, mais pas appelable de l'extérieur. Le client n'a ainsi qu'un seul point d'entrée, `Proposer`,
   et ne peut pas obtenir un `IFinancement` « nu » ni contourner le calcul commun de la proposition. Si elle était
   `public`, elle ferait partie du contrat de `Conseiller` et l'on ne pourrait plus la changer sans risquer de casser
   des clients.

## Partie B · Builder

4. Le directeur `Packs` ne connaît que l'interface `IConfigurateur<TResultat>` ; chaque builder concret produit sa
   propre représentation.

| Participant     | Classe(s)                                                                                                           |
|-----------------|---------------------------------------------------------------------------------------------------------------------|
| Builder         | `IConfigurateur<TResultat>` (déclare les étapes `PourModele`, `EnCouleur`, `AvecOption`, `Resultat`)                |
| ConcreteBuilder | `ConfigurationBuilder`, `FicheTexteBuilder`                                                                         |
| Director        | `Packs` (méthodes `Famille` et `Urbain`)                                                                            |
| Product         | `Configuration` (produit par `ConfigurationBuilder`) et `string` (la fiche texte, produite par `FicheTexteBuilder`) |

5. **Rien.** `Packs` n'a pas été modifié. Ses méthodes sont génériques en `TResultat` et reçoivent le builder en
   paramètre sous la forme d'un `IConfigurateur<TResultat>` : le directeur ne crée jamais de builder et ne connaît ni
   la classe concrète ni le type du produit. Il ne fait qu'enchaîner les étapes. Avec un `FicheTexteBuilder`, le
   compilateur déduit `TResultat = string` et la même recette produit une fiche texte. C'est l'intention du pattern
   Builder : séparer le **processus de construction** (le directeur) de la **représentation** produite (le builder).
   On ajoute une représentation sans modifier le directeur (principe ouvert/fermé), parce qu'il dépend d'une
   abstraction et non d'une classe concrète (inversion des dépendances).

6. C'est le **`ConfigurationBuilder`** qui refuse, dans `Resultat()` : l'option `Attelage` est réservée aux véhicules
   de type `Automobile` (`ReserveeA`), or la Zip est un `Scooter` ; il lève donc une `InvalidOperationException` dont
   le message contient « Attelage ».
   Ce n'est pas au directeur de le faire, car son rôle se limite à la **recette** (quelles étapes, dans quel ordre). La
   règle de compatibilité porte sur la validité du **produit** et appartient donc à celui qui le construit :
   - si `Packs` vérifiait, il faudrait dupliquer la règle dans chaque directeur, et un client qui utilise le builder
     directement, sans directeur, pourrait quand même produire une configuration invalide ;
   - la validité dépend de la représentation : une `Configuration` chiffrée doit être cohérente, alors que
     `FicheTexteBuilder` se contente de décrire les étapes reçues. Le directeur, qui ignore quel builder il pilote,
     ne peut pas savoir quelle règle appliquer.

## Partie C · Singleton

Version naïve : nombre d'instances créées, et explication :

7.

8.

## Bonus · Abstract Factory

9.
