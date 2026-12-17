# GestionActivitesSolution

Corrigé du TP **« Développement en C# (.NET) — Architecture 3 couches (IHM / BLL / DAL) avec PostgreSQL »** :
application Windows Forms de gestion des activités (ajout, modification, suppression, consultation) sur la table `act.activite` de la base `dbact`.

Le code n'utilise que ce qui est vu dans les cours de M. BOUAABID (voir le tableau plus bas), plus les éléments imposés par l'énoncé lui-même.

## Aperçu de l'interface

![Aperçu du formulaire FrmActivites](apercu-FrmActivites.png)

*Image dessinée pour montrer la disposition du formulaire (ce n'est pas une capture de l'application en exécution ;
dans l'application, les DateTimePicker affichent la date au format court, ex. 10/01/2026).*

## Organisation

```
GestionActivitesSolution/
├── GestionActivitesSolution.sln
├── SQL/
│   └── dbact.sql                  --> script de création + jeu d'essai (donné dans l'énoncé)
└── GestionActivites/              --> projet Application Windows Forms (.NET 10)
    ├── Program.cs
    ├── Entities/Activite.cs       --> classe métier (entité act.activite)
    ├── DAL/ConnexionDB.cs         --> GetConnection() : NpgsqlConnection vers dbact
    ├── DAL/ActiviteDAL.cs         --> GetAll / Insert / Update / Delete (+ Rechercher pour le bonus)
    ├── BLL/ActiviteBLL.cs         --> règles 1 à 4 + contrôle d'unicité (bonus), appel à la DAL
    └── IHM/FrmActivites.cs        --> formulaire principal (liste + ajout / modification / suppression)
```

L'énoncé autorise « des dossiers / espaces de noms bien isolés » : un seul projet avec les dossiers
`Entities`, `DAL`, `BLL`, `IHM` et les espaces de noms `GestionActivites.Entities`, `GestionActivites.DAL`, etc.

## Lancer l'application

Ce dossier est une solution indépendante de clubApp : ouvrir `TP-GestionActivites/GestionActivitesSolution.sln`.
Le fichier `Directory.Build.props` à la racine du dépôt empêche `clubApp.csproj` de compiler les fichiers de ce dossier.

1. **Base de données** : dans pgAdmin (ou psql), exécuter `CREATE DATABASE dbact;`, puis se connecter à `dbact` et exécuter le reste de `SQL/dbact.sql`.
2. **Ouvrir** `TP-GestionActivites/GestionActivitesSolution.sln` dans Visual Studio (la même version que pour clubApp, qui gère .NET 10).
3. **Npgsql** : le package NuGet `Npgsql` (version 11.0.0, comme dans clubApp) est déjà référencé dans le projet ; Visual Studio le restaure tout seul.
   Sinon : Outils → Gestionnaire de package NuGet → Gérer les packages NuGet pour la solution → Parcourir → `Npgsql` → Installer.
4. **Mot de passe** : dans `DAL/ConnexionDB.cs`, remplacer `VotreMotDePasse` par le mot de passe de l'utilisateur `postgres` (et le port si ce n'est pas 5432).
5. Lancer avec **F5**.

## Fonctionnement

- **Chargement (Load)** : la grille `dgvActivites` (lecture seule, `FullRowSelect`, `MultiSelect = false`) affiche toutes les activités.
- **Clic sur une ligne (CellClick)** : remplit `txtId`, `txtNomCat`, `dtpDateDeb`, `dtpDateFin`.
- **Nouveau** : vide les champs. **Ajouter** : `ActiviteBLL.Ajouter(...)`, rafraîchit la grille et vide les champs.
  **Modifier** : `ActiviteBLL.Modifier(...)` puis message de confirmation. **Supprimer** : confirmation Oui / Non puis `ActiviteBLL.Supprimer(...)`.
- **Erreurs** : chaque action est dans un `try / catch` ; le message de l'exception (règle métier ou erreur SQL) est affiché.
- **Bonus 1** : la zone `txtRecherche` filtre la liste à chaque caractère tapé (`TextChanged`, requête `ilike`).
- **Bonus 2** : la BLL refuse une activité qui a exactement le même nom de catégorie qu'une autre activité **sur la même période**
  (les deux périodes se chevauchent). Le même nom sur une autre période est accepté.

### Règles de gestion (BLL)

| Règle | Contrôle |
|---|---|
| 1 Obligation | `NomCat.Trim() == ""` → `ArgumentException` |
| 2 Longueur max | `NomCat.Trim().Length > 60` → `ArgumentException` |
| 3 Chronologie | `DateFin.Date < DateDeb.Date` → `ArgumentException` |
| 4 Identifiant | `Id <= 0` (Modifier / Supprimer) → `ArgumentException` |

## D'où vient chaque instruction (cours de M. BOUAABID)

| Instruction utilisée | Cours |
|---|---|
| Classe entité : attributs privés + propriétés `get / set` | Objet & DataGridView, p.8 (classe `Etudiant`) |
| `List<Activite>`, `liste.Add(...)` | Objet & DataGridView, p.9 (contrôleur) |
| Attribut `bll` dans le formulaire, couches IHM → BLL → DAL | Mode connecté, p.4 et p.10 |
| `using Npgsql;`, package NuGet Npgsql | Mode connecté, p.6 à p.8 |
| Chaîne de connexion `host=...;port=5432;username=...;password=...;database=...`, `new NpgsqlConnection(constr)`, `con.Open()` | Mode connecté, p.9 |
| Chaînes verbatim `@"..."` pour les requêtes sur plusieurs lignes | Mode connecté, p.12 et p.25 |
| `using (var cmd = new NpgsqlCommand(sql, con))`, `using (var dr = cmd.ExecuteReader())` | Mode connecté, p.16, p.17, p.20 |
| `int n = cmd.ExecuteNonQuery();` (INSERT / UPDATE / DELETE) | Mode connecté, p.17 |
| `while (dr.Read())` | Mode connecté, p.18 (Read retourne bool) + boucle `while` du chap. 1 (fichiers) |
| `dr.GetInt32(0)`, `dr.GetString(1)`, `dr.GetValue(2)` | Mode connecté, p.19 |
| `ilike` pour la recherche | Mode connecté, p.30 |
| `TextChanged` pour filtrer en temps réel | Mode connecté, p.31 |
| `DateTime.Parse(...)` | Gestion des dates, p.12 |
| `DateTime.Today`, `.Date` | Gestion des dates, p.6 |
| Comparaison de dates, `ToString("dd/MM/yyyy")` | Gestion des dates, p.9 et p.11 |
| `dtp.Value`, `DateTimePickerFormat.Short` | Gestion des dates, p.16 et p.17 |
| `dgv.DataSource = null;` puis `dgv.DataSource = liste;` | Objet & DataGridView, p.12 |
| `dgv.CurrentRow.Index`, `dgv.Rows[index].Cells[0].Value.ToString()` | Objet & DataGridView, p.16 et p.17 |
| `MessageBox.Show(..., MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2)` et `DialogResult.No` | Objet & DataGridView, p.15 |
| `txt.Clear()`, `txt.Focus()`, `Trim()`, `return;` | Objet & DataGridView, p.10 et p.13 ; chap. 1 |
| `try { } catch (Exception ex) { MessageBox.Show(ex.Message); }` | Mode connecté, p.9 |
| `Convert.ToInt32(...)` | Mode connecté, p.33 |
| `TextBox.ReadOnly` | Chap. 1 (propriétés du TextBox) |

Éléments **imposés par l'énoncé du TP** (pas sur les diapos) :

- requêtes paramétrées `@nomcat, @datedeb, @datefin, @id` → `cmd.Parameters.AddWithValue("@nomcat", a.NomCat);`
- `throw new ArgumentException("...")` dans la BLL ;
- événement `CellClick`, `SelectionMode = FullRowSelect`, `MultiSelect = false` ;
- le code de mise en forme du DataGridView (`HeaderText`, `Width`, `AutoSizeMode`, `DefaultCellStyle.Format`), recopié de l'énoncé.

## Vérification

Le projet a été compilé avec le SDK .NET 10 (0 erreur), et les couches DAL + BLL ont été testées sur une vraie base
PostgreSQL 16 remplie avec `dbact.sql` : lecture, ajout, modification, suppression, recherche, et refus des règles 1 à 4 et du doublon.
L'interface graphique elle-même n'a pas pu être lancée (Windows nécessaire) : à tester dans Visual Studio.
