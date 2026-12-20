# Maktabti

Librairie en ligne développée avec **ASP.NET Core MVC (.NET 8)**, **Entity Framework Core**, **SQL Server** et **ASP.NET Identity**.
L'interface du site est en anglais.

## Fonctionnalités

**Client**
- Parcourir les livres, chercher par titre ou auteur, filtrer par genre
- Voir la page de détails d’un livre (résumé, stock, livres du même genre)
- Créer un compte et se connecter
- Gérer son panier, passer une commande (à la livraison ou en ligne)
- Payer en ligne (simulation) et suivre ses commandes

**Administrateur**
- Tableau de bord : commandes, revenu payé, commandes non payées, stock faible
- Gérer les livres (avec photo), les genres et le stock
- Changer le statut et le paiement des commandes
- Voir les livres les plus vendus sur une période
- Gérer les utilisateurs : ajout, rôle, mot de passe, blocage, suppression

## Installation

Il faut le [SDK .NET 8 ou plus récent](https://dotnet.microsoft.com/download) (avec le runtime ASP.NET Core 8) et **SQL Server LocalDB** (fourni avec Visual Studio).
La chaîne de connexion se trouve dans `appsettings.json`.

**1. Récupérer le projet**

```powershell
git clone https://github.com/hadirbejaoui/Maktabti.git
cd Maktabti
```

**2. Créer la base de données**

```powershell
dotnet tool install --global dotnet-ef --version 8.*
dotnet restore
dotnet ef database update
```

**3. Ajouter les statuts de commande** (obligatoire)

```powershell
sqlcmd -S "(localdb)\MSSQLLocalDB" -d BookShoppingCartMvc -I -Q "INSERT INTO OrderStatus(StatusId,StatusName) VALUES (1,'Pending'),(2,'Confirmed'),(3,'Shipped'),(4,'Delivered'),(5,'Cancelled')"
```

**4. Créer les rôles et le compte administrateur**

Dans `Program.cs`, retirez les `//` devant le bloc `DbSeeder.SeedDefaultData`, lancez le site une fois, puis remettez-les.
L'e-mail et le mot de passe de l'administrateur sont définis dans `Data/DbSeeder.cs`. Changez-les avant toute mise en ligne.

**5. Ajouter des livres de démonstration** (facultatif)

```powershell
sqlcmd -S "(localdb)\MSSQLLocalDB" -d BookShoppingCartMvc -I -f 65001 -i Data/seed_test.sql
```

**6. Lancer le site**

```powershell
dotnet run --launch-profile https
```

Ouvrez https://localhost:7158. Si le navigateur signale un certificat non sécurisé : `dotnet dev-certs https --trust`.

## Organisation du code

| Dossier | Rôle |
|---|---|
| `Controllers/` | Reçoivent les requêtes et choisissent la vue |
| `Repositories/` | Accès aux données et règles métier |
| `Models/` | Entités de la base ; `Models/DTOs/` pour les formulaires et l'affichage |
| `Views/` | Pages Razor |
| `Areas/Identity/` | Inscription, connexion et gestion du compte |
| `Data/` | Contexte Entity Framework et données initiales |
| `Migrations/` | Structure de la base de données |
| `Constants/` | Rôles, modes de paiement, statuts de commande, cartes de test |
| `wwwroot/` | Styles et images |

Un contrôleur appelle un **repository** (injecté dans `Program.cs`), qui lit ou écrit dans la base avec Entity Framework, puis le contrôleur affiche la vue.

## Règles métier

| Statut actuel | Peut devenir |
|---|---|
| Pending | Confirmed, Cancelled |
| Confirmed | Shipped, Cancelled |
| Shipped | Delivered, Cancelled |
| Delivered, Cancelled | définitif |

- Le stock diminue à la commande et revient si la commande est annulée.
- On ne peut pas commander plus que le stock disponible.
- Une commande annulée ne peut pas être payée et ne compte pas dans les statistiques.
- On ne peut pas supprimer un livre déjà commandé, ni un genre qui contient des livres.
- Le prix d'une ligne est celui du moment de l'ajout au panier.

## Paiement de test

Le paiement est **simulé** : aucun argent ne circule et aucune carte n'est enregistrée. N'entrez jamais une vraie carte.

| Numéro | Résultat |
|---|---|
| `4242 4242 4242 4242` | accepté |
| `4000 0000 0000 0002` | refusé |

Utilisez une date future (`MM/AA`) et 3 chiffres pour le CVV.

## Limites connues

- Aucun envoi d'e-mail : les comptes ne sont pas confirmés et le mot de passe oublié n'est pas disponible.
- Pas de prestataire de paiement réel.
- Les couvertures de livres appartiennent à leurs éditeurs et servent uniquement à la démonstration.
