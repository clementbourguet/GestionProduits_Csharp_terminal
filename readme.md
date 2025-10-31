# GestionProduits

> Application console simple de gestion de produits (Back-Office)

---

## 🎯 Description

**GestionProduits** est une petite application console en C# permettant de gérer un inventaire de produits : création, lecture, modification, suppression, recherche et statistiques basiques. Elle sert d'exemple pédagogique pour illustrer une architecture simple `Model` / `Service` / `UI (Console)`.

Le code proposé contient :
- `Models/Produits.cs` — modèle représentant un produit.
- `Services/ProduitsServices.cs` — service contenant la logique CRUD et quelques filtres/statistiques.
- `Program.cs` — interface console (menu interactif) pour manipuler les produits.


## ✨ Fonctionnalités principales

- Ajouter / Modifier / Supprimer un produit
- Lister tous les produits
- Rechercher par nom (recherche partielle, insensible à la casse)
- Filtrer par gamme de prix
- Lister les produits en rupture de stock
- Afficher des statistiques (nombre de produits, valeur totale du stock, prix moyen…)
- Données de démonstration chargées au démarrage


## 📁 Structure du projet

```
GestionProduits/
├─ Models/
│  └─ Produits.cs
├─ Services/
│  └─ ProduitsServices.cs
├─ Program.cs
└─ README.md
```


## 🚀 Prérequis

- .NET SDK (version 6.0 ou plus recommandée)
- Git (optionnel)


## ⚙️ Installation & exécution

1. Clone le dépôt (ou place les fichiers dans un dossier) :

```bash
git clone <url-du-repo>
cd GestionProduits
```

2. Construis et exécute l'application avec le CLI dotnet :

```bash
dotnet build
dotnet run --project GestionProduits.csproj
```

> Remarque : si le projet est contenu dans une solution (`.sln`), tu peux simplement utiliser `dotnet run` depuis le dossier racine du projet adéquat.


## 🧭 Utilisation (exemples)

Au démarrage, un menu interactif s'affiche :

```
1. Lister tous les produits
2. Ajouter un produit
3. Modifier un produit
4. Supprimer un produit
5. Rechercher par nom
6. Produits en rupture
7. Filtrer par prix
8. Afficher les statistiques
0. Quitter
```

- Pour ajouter un produit, choisis `2`, entre le nom, la description, le prix et le stock.
- Pour modifier, choisis `3` et saisis l'ID du produit.
- Les prix sont formatés en `fr-FR` pour l'affichage.


## 💡 Améliorations suggérées

Voici des pistes pour rendre le projet plus robuste et plus complet :

- **Validation des entrées** : remplacer les `Parse()` par `TryParse()` pour éviter les exceptions lors de saisies invalides.
- **Persistance** : sauvegarder/charger la liste des produits dans un fichier JSON (`System.Text.Json`) pour conserver les données entre exécutions.
- **Renommer la classe** : `Produits` → `Produit` (singulier) pour respecter la convention (une instance représente un produit).
- **Séparer la responsabilité** : extraire la logique de génération de rapports/statistiques dans un service dédié.
- **Tests unitaires** : ajouter un projet de tests (xUnit/NUnit) pour couvrir le service CRUD.
- **Internationalisation** : rendre la culture configurable plutôt que de la forcer en `fr-FR`.


## 🛠️ Style de code & conventions

- Le code utilise LINQ pour les opérations sur la collection en mémoire.
- Les messages de la console utilisent des symboles et des encadrés pour améliorer l'expérience UX côté terminal.
- Culture `fr-FR` et encodage UTF-8 sont configurés dans `Program.cs` pour l’affichage des devises et caractères accentués.


## ✉️ Contact

Pour toute question ou suggestion : ouvre une issue sur GitHub ou contacte l'auteur du dépôt.


---

Clément bourguet

