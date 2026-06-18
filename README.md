# 🔐 FQ26L008 — Demo Security : API sécurisée avec ASP.NET Core (.NET 10)

> **Démo pédagogique** — Le but de ce projet n'est *pas* de faire « marcher une API »,
> mais de **comprendre pourquoi** chaque brique de sécurité existe.
> Lis les encadrés 🎓 **Note du formateur** : c'est là que se trouve l'essentiel.

Ce dépôt est une mini-API de gestion d'utilisateurs (inscription / connexion / profil)
qui sert de support de cours pour illustrer, de bout en bout, comment on sécurise une
API web moderne :

- 🔑 **Authentification** par **JWT** (JSON Web Token)
- 🛡️ **Autorisation** par **rôles** *et* par **policies** (`[Authorize(Roles = ...)]`, `[Authorize(Policy = ...)]`)
- 🤫 **Gestion des secrets** avec les **User Secrets** (jamais de mot de passe dans le code !)
- 🧂 **Hachage de mot de passe** (côté client *et* côté base, avec sel)
- ✅ **Validation des entrées** par DataAnnotations, dont une **validation personnalisée** d'e-mail
- 📝 **Journalisation structurée** avec **Serilog** (fichiers glissants + console)
- 🗄️ Accès aux données via **procédures stockées** SQL Server
- 🧩 Séparation **Command / Query (CQS)**
- 📖 Documentation interactive de l'API avec **Scalar** + **OpenAPI** (avec filtrage par *tag*)

---

## 🗺️ Table des matières

1. [Vue d'ensemble & schéma](#-vue-densemble)
2. [Prérequis](#-prérequis)
3. [🚀 Quick Start](#-quick-start-5-minutes)
4. [Configuration des secrets](#-configuration-des-secrets-le-cœur-du-cours)
5. [Tester l'API](#-tester-lapi)
6. [Les concepts, expliqués](#-les-concepts-expliqués)
7. [⚠️ Failles volontaires & points d'apprentissage](#-failles-volontaires--points-dapprentissage)
8. [📚 Ressources pour aller plus loin](#-ressources-pour-aller-plus-loin)

---

## 🌍 Vue d'ensemble

Le flux complet d'une requête authentifiée :

```
  ┌─────────┐   1. POST /api/auth/register (Nom, Prénom, Email, MotDePasse)
  │ Client  │ ─────────────────────────────────────────────────────────────►┐
  │ (Scalar │                                                                 │
  │  / curl)│   2. POST /api/auth/login  ───►  vérifie le hash, renvoie le JWT │
  └─────────┘ ◄──────────────────────────── { "token": "eyJhbGciOi..." }     │
       │                                                                      ▼
       │ 3. GET /Test  +  En-tête: Authorization: Bearer eyJ...        ┌──────────────┐
       └──────────────────────────────────────────────────────────►  │  API .NET 10 │
                                                                       │  - valide le │
                                                                       │    JWT       │
                                                                       │  - vérifie   │
                                                                       │    le rôle   │
                                                                       └──────┬───────┘
                                                                              │ procédures
                                                                              ▼ stockées
                                                                       ┌──────────────┐
                                                                       │  SQL Server  │
                                                                       │  (DemoSecu)  │
                                                                       └──────────────┘
```

**Structure du projet :**

```
FQ26L008_DemoSecurity/
├── Program.cs                     # Composition root : auth JWT, OpenAPI, DI
├── Controllers/
│   ├── AuthController.cs          # /register et /login (publics)
│   └── TestController.cs          # /Test (protégés par [Authorize])
├── Dto/                           # Objets reçus du client (+ validation)
│   ├── RegisterDto.cs
│   └── LoginDto.cs
├── Validation/                    # Validation d'entrées personnalisée (DataAnnotations)
│   ├── EmailAttribute.cs             # Attribut [Email] dédié (hérite de ValidationAttribute)
│   └── EmailValidator.cs             # Méthode statique pour [CustomValidation(...)]
├── Domains/
│   ├── Commands/RegisterCommand.cs   # Écriture (CQS = Command)
│   ├── Queries/LoginQuery.cs         # Lecture  (CQS = Query)
│   ├── Queries/ProfileQuery.cs
│   ├── Entities/                     # Utilisateur, DbConfig
│   ├── Security/JwtSettings.cs       # Mappe la section "Jwt" de la config
│   └── Mappers/Mappers.cs            # IDataRecord -> Utilisateur
├── Tools/
│   ├── JwtHelper.cs                  # Génère le token signé (claims Role, AppKey, ...)
│   ├── StringExtensions.cs           # Hash() du mot de passe côté client
│   └── BearerSecuritySchemeTransformer.cs  # Ajoute "Bearer" dans Scalar
├── logs/                          # Fichiers de log Serilog (générés à l'exécution)
│   ├── application.log               # niveau Information et +
│   └── Fatal-application.log         # niveau Fatal uniquement
└── appsettings.json               # Configuration NON sensible (gabarit vide)

SampleDb/                          # Projet base de données (SQL Server)
├── Tables/Utilisateur.sql
├── Functions/CSF_HashPasswd.sql   # Hash SHA2-512 + sel (côté serveur)
└── Procedures/CSP_Login.sql, CSP_Register.sql
```

---

## ✅ Prérequis

| Outil | Version | Pourquoi |
|---|---|---|
| [.NET SDK](https://dotnet.microsoft.com/download/dotnet/10.0) | **10.0** | Le projet cible `net10.0` |
| SQL Server | 2019+ / Express / LocalDB | Stocke les utilisateurs |
| Visual Studio 2022+ **ou** VS Code | récent | IDE |
| (Optionnel) Azure Data Studio / SSMS | — | Déployer la base `SampleDb` |

> 🎓 **Note du formateur** : on vise **net10.0**. Vérifie ta version avec
> `dotnet --version`. Si tu as plusieurs SDK installés, c'est normal — .NET choisit
> le bon grâce au `<TargetFramework>` du `.csproj`.

---

## 🚀 Quick Start (5 minutes)

```bash
# 1. Cloner le dépôt
git clone <url-du-dépôt>
cd FQ26L008_DemoSecurity-main

# 2. Restaurer les dépendances NuGet
dotnet restore

# 3. Déployer la base de données SampleDb sur ton SQL Server
#    (via Visual Studio : clic droit sur le projet SampleDb -> Publier,
#     ou via le .dacpac généré dans SampleDb/bin/Debug/)

# 4. Configurer les secrets (voir la section dédiée juste en dessous) 👇
cd FQ26L008_DemoSecurity
dotnet user-secrets init        # crée l'espace de secrets (UserSecretsId)
dotnet user-secrets set "Jwt:SecretKey" "une-clé-d-au-moins-32-caractères-bien-aléatoire"
dotnet user-secrets set "Jwt:Issuer"    "FQ26L008.Demo"
dotnet user-secrets set "Jwt:Audience"  "FQ26L008.Students"
dotnet user-secrets set "DbConfig:DataSource" "localhost"
dotnet user-secrets set "DbConfig:Database"   "DemoSecu"
dotnet user-secrets set "DbConfig:UserId"     "SampleDbLogin"
dotnet user-secrets set "DbConfig:Passwd"     "le-mot-de-passe-du-login-sql"
dotnet user-secrets set "ConnectionStrings:Default" "Data Source=localhost;Initial Catalog=DemoSecu;User ID=SampleDbLogin;Password=le-mot-de-passe;Encrypt=True;Trust Server Certificate=True"

# 5. Lancer l'API
dotnet run

# 6. Ouvrir la doc interactive Scalar dans le navigateur
#    => https://localhost:7207/scalar
```

> 🎓 **Note du formateur** : l'URL de lancement (`https://localhost:7207/scalar`) est
> définie dans `Properties/launchSettings.json`. Le port peut varier selon ta machine —
> regarde la sortie de `dotnet run`.

---

## 🤫 Configuration des secrets (le cœur du cours)

C'est **le** point central de cette démo. Regarde `appsettings.json` : les valeurs
sensibles sont **vides**.

```jsonc
// appsettings.json — versionné dans Git, donc AUCUN secret ici !
{
  "Jwt":      { "Issuer": "", "Audience": "", "SecretKey": "" },
  "DbConfig": { "DataSource": "", "Database": "", "UserId": "", "Passwd": "" }
}
```

Les vraies valeurs vivent dans les **User Secrets**, stockés **hors du dépôt**, dans
ton profil utilisateur :

- Windows : `%APPDATA%\Microsoft\UserSecrets\<UserSecretsId>\secrets.json`
- Linux/macOS : `~/.microsoft/usersecrets/<UserSecretsId>/secrets.json`

Le `<UserSecretsId>` est déclaré dans le `.csproj` :

```xml
<UserSecretsId>e90284ef-d368-45c0-a958-b6c55f2ab0b1</UserSecretsId>
```

**Comment ça se branche dans le code ?** ASP.NET Core empile plusieurs sources de
configuration. En `Development`, les User Secrets sont chargés *par-dessus*
`appsettings.json`. Donc `builder.Configuration["Jwt:SecretKey"]` renvoie la valeur
secrète, sans qu'elle n'apparaisse jamais dans un fichier versionné.

```
Ordre de priorité (la dernière source gagne) :
appsettings.json  ->  appsettings.Development.json  ->  User Secrets  ->  Variables d'env.
```

> 🎓 **Note du formateur** : les User Secrets ne sont **PAS chiffrés** — c'est juste un
> fichier JSON à côté de ton profil, à l'écart du code. C'est parfait pour le
> **développement**, mais **interdit en production**. En production, on utilise un coffre :
> **Azure Key Vault**, AWS Secrets Manager, HashiCorp Vault, ou a minima des variables
> d'environnement injectées par la plateforme. La règle d'or :
> **jamais de secret dans le code source ni dans Git.**

Commandes utiles :

```bash
dotnet user-secrets list        # voir les secrets définis
dotnet user-secrets remove "Jwt:SecretKey"
dotnet user-secrets clear       # tout effacer
```

---

## 🧪 Tester l'API

### Avec Scalar (recommandé)

1. Lance `dotnet run`, ouvre `https://localhost:7207/scalar`.
2. Appelle **POST `/api/auth/register`** avec un corps JSON :
   ```json
   { "nom": "Doe", "prenom": "Jane", "email": "jane@demo.be", "passwd": "MotDePasse123" }
   ```
3. Appelle **POST `/api/auth/login`** avec `email` + `passwd` → tu reçois un `token`.
4. En haut à droite de Scalar, ouvre le panneau **Authentication**, choisis **Bearer**
   et colle le token.
5. Appelle **GET `/Test`** : sans token → `401`. Avec un token valide (rôle `Guest`) → `200 "Ça marche!"`.

> 🎓 **Note du formateur** : le bouton « Bearer » de Scalar n'apparaît pas par magie.
> C'est le `BearerSecuritySchemeTransformer.cs` qui déclare le schéma de sécurité dans
> le document OpenAPI et l'applique à toutes les opérations. Ouvre ce fichier : c'est un
> bel exemple de la façon dont on étend OpenAPI dans .NET 10.

### Avec curl

```bash
# Inscription
curl -k -X POST https://localhost:7207/api/auth/register \
  -H "Content-Type: application/json" \
  -d '{"nom":"Doe","prenom":"Jane","email":"jane@demo.be","passwd":"MotDePasse123"}'

# Connexion -> récupère le token
curl -k -X POST https://localhost:7207/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{"email":"jane@demo.be","passwd":"MotDePasse123"}'

# Appel protégé
curl -k https://localhost:7207/Test \
  -H "Authorization: Bearer <colle-le-token-ici>"
```

---

## 🧠 Les concepts, expliqués

### 1. JWT — JSON Web Token (`JwtHelper.cs`, `Program.cs`)

Un JWT est un jeton **signé** composé de 3 parties : `header.payload.signature`. Le
serveur ne stocke pas de session : il **signe** le token avec sa `SecretKey`, puis
**vérifie cette signature** à chaque requête. Si quelqu'un modifie le contenu, la
signature ne correspond plus → rejeté.

Dans `Program.cs`, on configure ce qui est validé : `ValidateIssuer`,
`ValidateAudience`, `ValidateIssuerSigningKey` et `ValidateLifetime` (expiration).
Dans `JwtHelper.GenerateJwtToken`, on remplit les *claims* (email, rôle, identifiant
unique `Jti`) et on fixe l'expiration à 1 h.

> 🎓 **Note du formateur** : un JWT est **signé**, pas **chiffré**. N'importe qui peut
> lire son contenu (teste sur [jwt.io](https://jwt.io/)). Donc **jamais** d'info sensible
> dans le payload. La signature garantit l'*intégrité*, pas la *confidentialité*.

### 2. Autorisation par rôles (`TestController.cs`)

`[Authorize]` exige un token valide. `[Authorize(Roles = "Guest, Admin")]` exige en
plus un *claim* de rôle correspondant. L'action `GetProfile` va plus loin : elle compare
l'email demandé avec le claim email du token pour empêcher un utilisateur de lire le
profil d'un autre.

**Un ou plusieurs rôles** — deux sémantiques à connaître :

```csharp
// OU logique : Guest OU Admin suffit
[Authorize(Roles = "Guest,Admin")]

// ET logique : on empile les attributs -> Admin ET SuperUser requis
[Authorize(Roles = "Admin")]
[Authorize(Roles = "SuperUser")]
```

> 🎓 **Note du formateur** : pour que ces filtres fonctionnent, le rôle doit être émis
> dans le **bon claim** (`ClaimTypes.Role`) — c'est bien le cas dans `JwtHelper.cs`.

### 2 bis. Autorisation par *policies* (`Program.cs` + `TestController.cs`)

Au-delà des rôles, on déclare des **policies** nommées dans `Program.cs` :

```csharp
builder.Services.AddAuthorization(o =>
{
    o.AddPolicy("HasRolePolicy", p => p.RequireRole("Guest", "Admin"));
    o.AddPolicy("RequireAppKey", p => p.RequireClaim("AppKey"));
});
```

Puis on les applique sur les actions de `TestController` :

```csharp
[Authorize(Roles = "Guest, Admin", Policy = "RequireAppKey")]  // rôle ET claim AppKey
public IActionResult Get() => ...

[Authorize(Policy = "HasRolePolicy")]                          // policy seule
public IActionResult GetProfile(string email) => ...
```

> 🎓 **Note du formateur** : combiner `Roles` **et** `Policy` sur le même `[Authorize]`
> impose les **deux** conditions (ET logique). Ici `Get()` exige un rôle Guest/Admin **et**
> la présence du claim `AppKey` — émis dans `JwtHelper.cs`. Les policies sont préférables
> aux rôles dès que la règle se complexifie : elles sont **centralisées**, **nommées**,
> **testables** et réutilisables. C'est l'évolution naturelle de l'autorisation par rôles.

### 7. Validation des entrées — DataAnnotations (`Validation/`)

Avant d'atteindre la logique métier, les DTO sont validés par les **DataAnnotations**
(`[Required]`, `[EmailAddress]`, `[StringLength]`…). Le projet illustre **deux façons**
d'écrire une validation *personnalisée* d'e-mail :

- **`EmailAttribute.cs`** — un attribut dédié qui hérite de `ValidationAttribute` et
  redéfinit `IsValid`. Réutilisable et lisible : `[Email] public string Email { get; set; }`.
- **`EmailValidator.cs`** — une **méthode statique** branchée via l'attribut intégré
  `[CustomValidation(typeof(EmailValidator), nameof(EmailValidator.ValidateEmail))]`.

> 🎓 **Note du formateur** : les deux approches sont volontairement présentées côte à
> côte. `[CustomValidation]` est rapide pour une règle ponctuelle ; l'attribut dédié
> `[Email]` est réutilisable sur plusieurs DTO. Dans les deux cas, on renvoie
> `ValidationResult.Success` quand la valeur est vide : c'est `[Required]` qui gère
> l'obligation. **Une responsabilité par validateur.** Et rappel : valider un e-mail à
> 100 % par regex est illusoire — en production, on confirme par un e-mail d'activation.

### 8. Document OpenAPI : filtrer par *tag* (`BearerSecuritySchemeTransformer.cs`)

Le transformer parcourt les opérations du document OpenAPI pour appliquer l'exigence
**Bearer**. On peut vouloir l'appliquer **sauf** aux opérations publiques (tag `Auth`,
c'est-à-dire `/login` et `/register`). La comparaison doit se faire sur le **nom** du tag,
jamais sur une nouvelle instance (égalité par référence !) :

```csharp
.Where(o => o.Value.Tags is null
         || !o.Value.Tags.Any(t => t.Name == "Auth"))   // ✅ compare le Name
```

> 🎓 **Note du formateur** : `Tags.Contains(new OpenApiTagReference("Auth"))` ne marche
> **pas** : `Contains` utilise l'égalité par référence et la nouvelle instance n'est jamais
> égale à celle du document. C'est le piège « valeur vs référence ». Note aussi le garde
> `Tags is null` : certaines opérations n'ont pas de tag, et `null.Any()` lèverait une
> exception.

### 9. Journalisation structurée avec Serilog (`Program.cs`)

Le logger par défaut d'ASP.NET Core est remplacé par **Serilog** (`builder.Host.UseSerilog()`).
La configuration définit des **niveaux minimums** (Information global, Error pour les
namespaces `Microsoft`/`System` afin de réduire le bruit), des **enrichissements**
(`Application`, `AppEnv`) et plusieurs **sinks** (destinations) :

- `logs/application.log` — tout à partir de `Information`, fichier **glissant par jour**
  (`RollingInterval.Day`), 10 fichiers conservés, 40 Mo max.
- `logs/Fatal-application.log` — uniquement les événements `Fatal`, pour isoler les
  incidents critiques.
- **Console** avec un thème colorisé (`AnsiConsoleTheme.Code`), pratique en dev.

Côté contrôleurs, on logue avec les bons niveaux : `LogInformation` (login),
`LogWarning` (échec métier), `LogCritical` (modèle invalide), et `Log.Information(...)`
au démarrage de l'application.

```csharp
// AuthController.Register — on valide d'abord le modèle, puis on logue
if (!ModelState.IsValid)
{
    _logger.LogCritical("Le modèle n'est pas valide c'est une cata");
    return new BadRequestObjectResult(ModelState);
}
```

> 🎓 **Note du formateur** : le « logging structuré » n'écrit pas qu'une phrase — il
> attache des **propriétés** (Application, environnement, niveau, timestamp) exploitables
> ensuite par un agrégateur (Seq, Elastic, Application Insights…). Deux réflexes pro :
> choisir le **bon niveau** (un échec de login attendu est un `Warning`, pas un `Error`),
> et **ne jamais loguer de secret** — mot de passe, token, hash complet. Le `logs/` doit
> être dans le `.gitignore` (les logs ne se versionnent pas).

### 3. Hachage du mot de passe (`StringExtensions.cs` + `CSF_HashPasswd.sql`)

Le mot de passe est haché **deux fois** :
- **Côté client/API** (`StringExtensions.Hash()`) en `SHA3-512` avant l'envoi à la base.
- **Côté SQL** (`CSF_HashPasswd`) où l'on ajoute un **pré-sel** et un **post-sel** puis
  un `HASHBYTES('SHA2_512', ...)`. Le résultat (`BINARY(64)`) est ce qui est stocké.

Ainsi, la base ne voit jamais le mot de passe en clair, et même un dump de la table ne
révèle pas les mots de passe.

### 4. Options pattern (`JwtSettings.cs`)

`builder.Services.Configure<JwtSettings>(...)` mappe la section `Jwt` de la config sur
une classe fortement typée, injectée via `IOptions<JwtSettings>`. Plus de « magic
strings » disséminées partout.

### 5. CQS — Command/Query Separation (`Domains/`)

On sépare les **écritures** (`RegisterCommand`) des **lectures** (`LoginQuery`,
`ProfileQuery`). Chaque opération a son *handler*. Un `IDispatcher` route la demande vers
le bon handler. Ça garde les contrôleurs minces et la logique métier testable.

### 6. Procédures stockées (`SampleDb/`)

`CSP_Register` et `CSP_Login` encapsulent les accès données côté SQL. Le login SQL
`SampleDbLogin` ne reçoit que `GRANT EXECUTE` sur le schéma `AppUser` — il ne peut pas
faire de `SELECT *` arbitraire sur les tables. C'est le **principe du moindre privilège**.

---

## ⚠️ Failles volontaires & points d'apprentissage

> Cette section est **délibérée** : ces points sont d'excellents sujets de discussion
> en cours. Le code « marche », mais un œil de sécurité doit tiquer. Saurez-vous les
> repérer et les corriger ?

### 🔴 1. Injection SQL dans `ProfileQuery.cs`

```csharp
// ProfileQueryHandler.Execute — DANGER
_dbConnection.ExecuteReader<Utilisateur>(
    $"Select Nom, Prenom, email FROM Utilisateur where email = '{command.Email}'", ...);
```

L'email est **concaténé directement** dans la requête SQL. Un attaquant pourrait envoyer
`x' OR '1'='1` et contourner le filtre. **À corriger** : utiliser une **requête
paramétrée** ou une procédure stockée (comme `CSP_Login`), jamais d'interpolation de
chaîne. C'est l'illustration parfaite de la différence entre le « bon » chemin
(`LoginQuery` via procédure stockée) et le « mauvais » (`ProfileQuery`).

### ✅ 2. Vérification `null` sur `SecretKey` — *corrigé*

Le code applique maintenant un *fail fast* :

```csharp
Encoding.UTF8.GetBytes(builder.Configuration["Jwt:SecretKey"]
    ?? throw new Exception("Configuration Error"))
```

L'application refuse de démarrer si le secret manque, au lieu de planter à la première
requête. **Pour aller plus loin** : lever une exception plus explicite
(`InvalidOperationException` avec un message clair) et vérifier aussi la **longueur**
de la clé (≥ 32 octets pour HMAC SHA-256).

### 🟠 3. `Trust Server Certificate=True`

La chaîne de connexion désactive la validation du certificat TLS du serveur SQL.
Pratique en local, **à proscrire en production** : on s'expose à une attaque de type
*man-in-the-middle*.

### 🟡 4. Hash sans sel *par utilisateur*

Le sel (`@PreSalt` / `@PostSalt`) est **global et codé en dur** dans la fonction SQL.
Deux utilisateurs avec le même mot de passe auront donc le **même** hash, ce qui
facilite les attaques par table arc-en-ciel. **Meilleure pratique** : un sel **unique
par utilisateur**, et surtout un algorithme conçu pour les mots de passe — **bcrypt,
scrypt ou Argon2** — plutôt qu'un SHA rapide.

### 🟡 5. Secret de login SQL en clair dans `Script.PostDeployment.sql`

Le mot de passe de `SampleDbLogin` est écrit en clair dans un script versionné. Acceptable
pour une **démo jetable**, mais en vrai ce secret devrait venir d'un coffre / paramètre
de déploiement.

### ✅ 6. Rôle émis dans le bon claim — *corrigé*

`JwtHelper.cs` émet désormais le rôle dans `ClaimTypes.Role` (et non plus `ClaimTypes.Name`) :

```csharp
new Claim(ClaimTypes.Role, role),                 // ✅ lu par [Authorize(Roles=...)]
new Claim("AppKey", "5184d8e4d6qd8z4d38ez4dez4d3z4d"),  // ✅ requis par RequireAppKey
```

`[Authorize(Roles = ...)]` et `RequireRole(...)` lisent bien `ClaimTypes.Role` : l'endpoint
`/Test` n'est plus en 403 « fantôme ». ⚠️ **Nouveau point d'attention** : la valeur du
claim `AppKey` est **codée en dur** dans `JwtHelper.cs`. Pour une démo c'est acceptable,
mais une vraie clé d'application devrait venir de la configuration / d'un coffre, jamais
du code source. À observer en direct sur [jwt.io](https://jwt.io/).

> 🎓 **Note du formateur** : exercice restant — corrige le point #1 (injection SQL) en
> transformant `ProfileQuery` en procédure stockée paramétrée, et sors le claim `AppKey`
> du code vers la configuration. C'est désormais la correction à plus fort impact.

---

## 📚 Ressources pour aller plus loin

### Gestion des secrets & configuration
- [Stockage sécurisé des secrets en développement (User Secrets) — Microsoft Learn](https://learn.microsoft.com/en-us/aspnet/core/security/app-secrets?view=aspnetcore-10.0)
- [Configuration dans ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/configuration/?view=aspnetcore-10.0)
- [Options pattern en .NET](https://learn.microsoft.com/en-us/dotnet/core/extensions/options)
- [Azure Key Vault dans la configuration ASP.NET Core (production)](https://learn.microsoft.com/en-us/aspnet/core/security/key-vault-configuration?view=aspnetcore-10.0)

### Authentification & autorisation
- [Authentification JWT Bearer — Microsoft Learn](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/configure-jwt-bearer-authentication?view=aspnetcore-10.0)
- [Autorisation par rôles](https://learn.microsoft.com/en-us/aspnet/core/security/authorization/roles?view=aspnetcore-10.0)
- [Autorisation par policies](https://learn.microsoft.com/en-us/aspnet/core/security/authorization/policies?view=aspnetcore-10.0)
- [Introduction à l'autorisation dans ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/security/authorization/introduction?view=aspnetcore-10.0)
- [Décoder/inspecter un JWT — jwt.io](https://jwt.io/)
- [RFC 7519 — JSON Web Token](https://datatracker.ietf.org/doc/html/rfc7519)

### Validation des entrées
- [Validation de modèle dans ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/mvc/models/validation?view=aspnetcore-10.0)
- [ValidationAttribute — référence API](https://learn.microsoft.com/en-us/dotnet/api/system.componentmodel.dataannotations.validationattribute)
- [CustomValidationAttribute — référence API](https://learn.microsoft.com/en-us/dotnet/api/system.componentmodel.dataannotations.customvalidationattribute)

### Hachage de mots de passe & bonnes pratiques
- [OWASP — Password Storage Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Password_Storage_Cheat_Sheet.html)
- [OWASP — SQL Injection Prevention Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/SQL_Injection_Prevention_Cheat_Sheet.html)
- [OWASP Top 10](https://owasp.org/www-project-top-ten/)

### Documentation d'API (OpenAPI / Scalar)
- [Support OpenAPI intégré dans ASP.NET Core (.NET 10)](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/openapi/aspnetcore-openapi?view=aspnetcore-10.0)
- [Scalar pour ASP.NET Core — guide d'intégration (GitHub)](https://github.com/scalar/scalar/blob/main/documentation/integrations/aspnetcore/integration.md)
- [Scalar — site officiel](https://scalar.com/)

### Journalisation (logging)
- [Serilog — documentation officielle](https://serilog.net/)
- [Serilog.AspNetCore (GitHub)](https://github.com/serilog/serilog-aspnetcore)
- [Journalisation dans .NET / ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/logging/?view=aspnetcore-10.0)

### Accès aux données & architecture
- [Procédures stockées SQL Server](https://learn.microsoft.com/en-us/sql/relational-databases/stored-procedures/stored-procedures-database-engine)
- [Requêtes paramétrées & prévention de l'injection SQL (Microsoft.Data.SqlClient)](https://learn.microsoft.com/en-us/sql/connect/ado-net/sql/sql-injection)
- [Pattern CQRS — Azure Architecture Center](https://learn.microsoft.com/en-us/azure/architecture/patterns/cqrs)
- [Injection de dépendances dans .NET](https://learn.microsoft.com/en-us/dotnet/core/extensions/dependency-injection)

---

## 📝 Licence

Voir [`LICENSE.txt`](LICENSE.txt).

---

*Projet support du cours FQ26L008 — Sécurité des API .NET. Bon apprentissage ! 🎓*
