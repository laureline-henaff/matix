# matix

> Les matières du lycée, en un clic.

**matix** (contraction de *matières*) est une petite application de bureau Windows Forms (C# / .NET Framework) qui gère la liste des matières enseignées dans un lycée. Elle se connecte à une base Microsoft Access (`Lycee2012.accdb`) et permet de consulter, filtrer, ajouter, modifier et supprimer des matières.

Le projet était jusqu'ici nommé *Projet IHM2* (solution, dossier, projet, namespace et exécutable portent désormais le nom `matix`) : c'est un exercice d'interface homme-machine (IHM) sur l'accès aux données avec ADO.NET / OLE DB.

## Fonctionnalités

L'unique fenêtre, *Gestion des matières*, regroupe :

| Zone | Rôle |
|------|------|
| **Liste des matières** | Affiche chaque matière sous la forme `CODE - Libellé`, triée par code. Sélectionner une ligne remplit la zone *Modifier*. |
| **Filtre** | Filtre la liste en direct sur le début du code matière (`LIKE 'xxx%'`). |
| **Ajouter** | Insère une matière (code mis en majuscules automatiquement + libellé). |
| **Modifier** | Met à jour le libellé de la matière sélectionnée. |
| **Supprimer** | Supprime la matière sélectionnée, après confirmation (« Non » par défaut). |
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

## Versions et automatisation

<!-- readme-sync:start -->

| Tool | Version |
| --- | --- |
| .NET Framework (cible) | `v4.5` |
| Microsoft.NETFramework.ReferenceAssemblies (compilation) | `1.0.3` |

<!-- readme-sync:end -->

La [CI Windows](.github/workflows/build.yml) compile le projet en mode `Release` pour `AnyCPU` et `x64` sur les pull requests et après chaque mise à jour de `main`. Pour vérifier la connexion à la base Access, lancer l’application sous Windows avec le fournisseur OLE DB correspondant à l’architecture choisie.

Le [workflow de mise à jour des dépendances](.github/workflows/dependency-updates.yml) utilise Renovate pour vérifier chaque semaine les mises à jour NuGet et GitHub Actions.

## Prérequis

- Windows
- Visual Studio 2013 ou plus récent
- Version de .NET Framework indiquée dans [Versions et automatisation](#versions-et-automatisation)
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
    ├── Properties/          # infos d'assembly, ressources et paramètres
    ├── Program.cs           # point d'entrée
    ├── Form1.cs             # logique : connexion, requêtes SQL, événements
    ├── Form1.Designer.cs    # description de l'interface
    ├── Form1.resx
    ├── App.config
    ├── Lycee2012.accdb      # base de données Access
    └── matix.csproj
```

Les dossiers `bin/` et `obj/` sont générés à la compilation et ignorés par Git (voir `.gitignore`).

## Accès aux données

Toutes les requêtes (`SELECT`, `INSERT`, `UPDATE`, `DELETE`) sont **paramétrées** : les valeurs saisies sont transmises via des paramètres `?` (`OleDbCommand.Parameters`) et ne sont jamais concaténées dans le texte SQL, ce qui protège contre les injections SQL et gère naturellement les apostrophes (*« Economie d'entreprise »*).

Dans la liste, chaque ligne a la forme `CODE  - Libellé` : le code est complété à 5 caractères (taille du champ `CodeMatiere`), ce qui permet de retrouver le code (caractères 0 à 4) et le libellé (à partir du caractère 8) de la ligne sélectionnée.
