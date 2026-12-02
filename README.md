# TP1 : ASP.NET Core MVC et systèmes de routage

Projet : `AspCoreFirstApp` (.NET 8, ASP.NET Core MVC).

## Prérequis et lancement
- .NET 8 SDK

```
dotnet run
```
L'application écoute sur `http://localhost:5245` (le port peut varier, voir le terminal). Les données sont des listes statiques dans le contrôleur : il n'y a pas encore de base de données (elle arrive au TP2).

## Structure
- `Models/` : `Movie`, `Customer`, `MovieCustomerViewModel`
- `Controllers/MovieController.cs` : toutes les actions, avec routage par attributs
- `Views/Movie/` : `Index`, `Details`, `WithCustomers`
- `Program.cs` : route conventionnelle `default` pour `HomeController`

## URLs disponibles

| URL | Résultat |
|---|---|
| `/Movie` ou `/Movie/Index` | Liste des films (tableau) |
| `/Movie/Details/1` | Détails du film |
| `/Movie/Edit/1` | Texte « Test Id 1 » |
| `/Movie/released/2020/03` | « Released: 2020/03 » |
| `/Movie/released/2020` | « Released: 2020 (all months) » |
| `/Movie/WithCustomers` | Film et liste de ses clients (ViewModel) |
| `/Movie/CustomerDetails/1` | Nom du client, ou « Client introuvable » |

## Réponses aux exercices

### 1. Routage : action `ByRelease`

Version conventionnelle (dans `Program.cs`, placée **avant** la route `default`, car la première route qui correspond est utilisée) :
```csharp
app.MapControllerRoute(
    name: "moviesByRelease",
    pattern: "Movie/released/{year}/{month}",
    defaults: new { controller = "Movie", action = "ByRelease" });
```
Version par attributs (version finale du projet) :
```csharp
[Route("Movie/released/{year:int:length(4)}/{month:int:range(1,12)?}")]
public IActionResult ByRelease(int year, int? month) => ...
```
Les paramètres de l'action sont liés par leur **nom**, pas par leur position.

### 2. Mois manquant
`/Movie/released/2020` donne une **erreur 404** : la route exige quatre segments et l'URL n'en contient que trois. La route `default` ne convient pas non plus : elle lit `released` comme une action et `2020` comme un `id`, or l'action `released` n'existe pas.

Pour rendre `month` optionnel, on ajoute `?` dans le motif (`{month?}`) et on rend le paramètre nullable (`int? month`). Un segment optionnel doit être le **dernier** du motif. Avec un simple `int`, une valeur absente deviendrait `0`, ce qui empêche de distinguer « pas de mois » d'un vrai mois.

### 3. Contraintes
`{year:int:length(4)}` impose un entier de 4 chiffres et `{month:int:range(1,12)?}` un entier entre 1 et 12 (le `?` vient en dernier, après les contraintes). Les contraintes sont vérifiées pendant la mise en correspondance de l'URL : `/Movie/released/2020/13`, `/Movie/released/20/05` et `/Movie/released/abcd/05` donnent un **404**, et l'action n'est jamais appelée avec une valeur invalide.

### 4. Routage par attributs

Les attributs `[Route(...)]` sont placés directement au-dessus des actions `Index`, `Edit` et `ByRelease`. Une action qui possède une route par attribut n'est plus accessible par la route conventionnelle.

**`MapControllers()` est-il nécessaire ?** Non. J'ai gardé uniquement `app.MapControllerRoute(...)` et les routes par attributs fonctionnent : `MapControllerRoute` enregistre les contrôleurs, donc aussi les actions à attributs.
- `MapControllerRoute()` définit un motif d'URL global (la convention) pour les actions sans attribut, et active aussi les routes par attributs.
- `MapControllers()` active **uniquement** les routes par attributs, sans motif global.

**Test réalisé :** en remplaçant la route `default` par `app.MapControllers()` seul, `/Movie/Edit/1` fonctionne toujours (grâce à son `[Route]`), mais `/` renvoie une **404**, car `HomeController` n'a aucun attribut et aucun motif global n'existe plus. J'ai ensuite remis la route `default`.

**Comparaison :**

| Critère | Par attributs | Conventionnel |
|---|---|---|
| Lisibilité | L'URL est écrite juste au-dessus de l'action. Mais les routes sont dispersées dans plusieurs contrôleurs. | Toutes les routes sont centralisées dans `Program.cs`. Il faut chercher dans ce fichier pour savoir quelle URL appelle quelle action. |
| Granularité | Contrôle fin : une URL précise par action, plusieurs URL par action, contraintes locales. | Motif uniforme pour tous les contrôleurs. Les URL particulières demandent des routes supplémentaires, dont l'**ordre** compte. |
| Maintenance | Les URL restent stables si on renomme un contrôleur ou une action. Risque de doublons ou de conflits entre routes. | Moins de code répétitif, mais renommer un contrôleur ou une action change l'URL sans prévenir. |
| API ou vues | Adapté aux API REST (`[HttpGet]`, `[HttpPost]`, URL sémantiques). | Adapté aux applications MVC classiques à pages, avec des URL régulières. |

### 5. Contrôleur, modèles et ViewModel
`MovieCustomerViewModel` contient un `Movie` et une `List<Customer>`. La vue `WithCustomers.cshtml` déclare `@model MovieCustomerViewModel` et affiche le nom du film suivi de la liste des clients.

**Pourquoi ne peut-on pas utiliser `@model Movie` et `@model List<Customer>` dans la même vue ?** Une vue Razor n'a qu'**un seul** modèle : la directive `@model` fixe un seul type pour la propriété `Model`, et le contrôleur ne transmet qu'un seul objet via `View(objet)`.

**Quel problème le ViewModel résout-il ?** Il regroupe dans un seul objet les données de plusieurs modèles dont l'écran a besoin, tout en gardant un typage fort (vérification à la compilation, autocomplétion), contrairement à `ViewBag`.

### 6. Récupération d'un client par son Id
```csharp
[Route("Movie/CustomerDetails/{id:int}")]
public IActionResult CustomerDetails(int id)
{
    var customer = Customers.FirstOrDefault(c => c.Id == id);
    return customer is null ? Content("Client introuvable") : Content(customer.Name);
}
```
La liste `Customers` est un champ `static` du contrôleur.

### 7. Interfaces Razor (liste et détails)
- `Views/Movie/Index.cshtml` : tableau centré (`ID`, `Nom`, `Image`) avec lignes alternées. Chaque nom est un lien vers la page de détails, construit avec les Tag Helpers `asp-action` et `asp-route-id`, donc sans URL écrite en dur.
- `Views/Movie/Details.cshtml` : affichage de l'`Id` et du `Nom` dans une carte alignée, à côté d'une zone d'image.
- Le style (HTML et CSS) est dans les vues.
- L'action `Details(int id)` renvoie `NotFound()` si le film n'existe pas.

## Fonctionnement MVC (résumé)
URL, routage, action du contrôleur, `View(model)`, vue Razor (`Views/<Contrôleur>/<Action>.cshtml`), page HTML.
