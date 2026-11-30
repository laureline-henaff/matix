# matix

> Les matières du lycée, en un clic.

**matix** (contraction de *matières*) est une petite application de bureau Windows Forms (C# / .NET Framework 4.5) qui gère la liste des matières enseignées dans un lycée. Elle se connecte à une base Microsoft Access (`Lycee2012.accdb`) et permet de consulter, filtrer, ajouter, modifier et supprimer des matières.

Le projet était jusqu'ici nommé *Projet IHM2* (solution, dossier, projet, namespace et exécutable portent désormais le nom `matix`) : c'est un exercice d'interface homme-machine (IHM) sur l'accès aux données avec ADO.NET / OLE DB.

## Fonctionnalités

L'unique fenêtre, *Gestion des matières*, regroupe :

| Zone | Rôle |
|------|------|
| **Liste des matières** | Affiche chaque matière sous la forme `CODE - Libellé`, triée par code. Sélectionner une ligne remplit la zone *Modifier*. |
| **Filtre** | Filtre la liste en direct sur le début du code matière (`LIKE 'xxx%'`). |
| **Ajouter** | Insère une matière (code mis en majuscules automatiquement + libellé). |
| **Modifier** | Met à jour le libellé de la matière sélectionnée. |
| **Supprimer** | Supprime la matière sélectionnée. |
| **Quitter** | Ferme l'application et la connexion à la base. |

## Base de données

Le fichier `Lycee2012.accdb` contient les données d'un lycée (classes, élèves, professeurs, matières…). L'application n'utilise que la table **`Matieres`** :

| Colonne | Description |
|---------|-------------|
| `CodeMatiere` | Code court de la matière (clé) |
| `LibelleMatiere` | Libellé complet de la matière |

Chaîne de connexion utilisée :

```
Provider=Microsoft.ACE.OLEDB.12.0;Data Source=Lycee2012.accdb;
```

La base est cherchée dans le dossier d'exécution (`bin/Debug` ou `bin/x64/Debug`). Le fichier de référence est `matix/Lycee2012.accdb` : il y est copié à chaque compilation s'il est plus récent que la copie existante (`PreserveNewest`). Les modifications faites en lançant l'application ne touchent donc que la copie dans `bin/`, qui n'est pas versionnée.

## Prérequis

- Windows
- Visual Studio 2013 ou plus récent
- .NET Framework 4.5
- Le moteur **Microsoft Access Database Engine** (fournisseur `Microsoft.ACE.OLEDB.12.0`), dans la même architecture (32 ou 64 bits) que la configuration compilée

## Lancer le projet

1. Ouvrir `matix.sln` dans Visual Studio.
2. Choisir la configuration `Debug` (`Any CPU` ou `x64` selon le moteur Access installé).
3. Lancer avec **F5**.

## Structure

```
.
├── .gitignore
├── matix.sln
└── matix/
    ├── Program.cs           # point d'entrée
    ├── Form1.cs             # logique : connexion, requêtes SQL, événements
    ├── Form1.Designer.cs    # description de l'interface
    ├── Form1.resx
    ├── App.config
    ├── Lycee2012.accdb      # base de données Access
    └── matix.csproj
```

Les dossiers `bin/` et `obj/` sont générés à la compilation et ignorés par Git (voir `.gitignore`).

## Limites connues

- Le dossier `Properties/` (`AssemblyInfo.cs`, `Resources`, `Settings`) référencé par le `.csproj` n'est pas versionné : il faut le recréer pour compiler.
- La requête de suppression (`btnSupprimer_Click`) est mal formée et échoue.
- Les requêtes SQL sont construites par concaténation de chaînes (risque d'injection SQL) ; des requêtes paramétrées seraient préférables.
- Les codes sont complétés à 3 caractères (`PadRight(3)`) alors que la sélection découpe la ligne en supposant 5 caractères (`Substring(0, 5)` / `Substring(8)`) : pour un code de moins de 5 caractères, la zone *Modifier* reçoit un code et un libellé erronés.
