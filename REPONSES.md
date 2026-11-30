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

4.

| Participant     | Classe(s) |
|-----------------|-----------|
| Builder         |           |
| ConcreteBuilder |           |
| Director        |           |
| Product         |           |

5.

6.

## Partie C · Singleton

Version naïve : nombre d'instances créées, et explication :

7.

8.

## Bonus · Abstract Factory

9.
