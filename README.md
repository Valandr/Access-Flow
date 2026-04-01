# AccessFlow

Socle SaaS B2B de gestion des demandes d'acces, validations et audit, pret pour un deploiement en ligne simple et coherent.

Le depot fournit maintenant une implementation metier runnable avec:
- authentification JWT et roles `Employee`, `Manager`, `Admin`
- validation d'entree stricte et rate limiting sur le login
- headers HTTP de securite et gestion d'erreurs centralisee sans fuite technique
- hashage des mots de passe par PBKDF2 avec verification compatible des anciens hashes
- catalogue de ressources avec CRUD admin
- demandes d'acces avec statuts controles
- historique metier separe de l'etat courant
- journal d'audit consultable
- cache distribue optionnel des listes de ressources
- frontend Vue branche sur l'API
- conteneurisation backend/frontend et compose de production avec terminaison HTTPS
- persistance PostgreSQL via EF Core avec migrations pilotables explicitement
- tests de logique metier executes via `make test`
- inventaire backend genere via `make update-docs`

## Structure

```text
.
|-- docs/
|-- src/
|   |-- backend/
|   |   |-- AccessFlow.API/
|   |   |-- AccessFlow.Application/
|   |   |-- AccessFlow.Domain/
|   |   |-- AccessFlow.Domain.Tests/
|   |   `-- AccessFlow.Infrastructure/
|   `-- frontend/
`-- Makefile
```

## Environnements

Environnements supportes:
- `Development`
- `PreProduction`
- `Production`

Le backend charge:
- `appsettings.json`
- `appsettings.{Environment}.json`
- les variables d'environnement

Le frontend lit:
- `VITE_API_BASE_URL`

Les variables sont centralisees dans [`.env.example`](/Users/valandriani/Code/Projets/AccessFlow/.env.example).

## MVP backend

Architecture respectee:
- `Domain`: entites, enums, invariants et transitions de statut
- `Application`: services d'auth, ressources, demandes et audit
- `Infrastructure`: repositories memoire, seed demo, hashage de mot de passe
- `API`: endpoints REST, JWT, validation HTTP, rate limiting, mapping des erreurs, health checks

Endpoints principaux:
- `POST /api/v1/auth/login`
- `GET /api/v1/auth/me`
- `GET|POST|PUT|DELETE /api/v1/resources`
- `GET|POST|PUT /api/v1/access-requests`
- `POST /api/v1/access-requests/{id}/submit`
- `POST /api/v1/access-requests/{id}/approve`
- `POST /api/v1/access-requests/{id}/reject`
- `POST /api/v1/access-requests/{id}/cancel`
- `GET /api/v1/audit`
- `GET /api/v1/audit/dashboard`
- `GET /health`

## MVP frontend

Le frontend Vue expose:
- page de login
- dashboard
- liste paginee des demandes
- creation de demande
- detail de demande avec actions contextuelles
- panneau admin pour ressources et audit

## Lancement local sans Docker

Le backend utilise maintenant PostgreSQL comme stockage principal. Avant `dotnet run`, il faut disposer d'une instance PostgreSQL accessible par `ConnectionStrings__Postgres`.

1. Installer les dependances frontend:

```bash
npm ci
npm --prefix src/frontend ci
```

2. Lancer l'API:

```bash
make backend-migrate
dotnet run --project src/backend/AccessFlow.API
```

L'API demarre par defaut sur `http://localhost:8080`.
La cle JWT de developpement integree n'est acceptee qu'en environnement `Development`. En `PreProduction` et `Production`, `JWT_SIGNING_KEY` doit etre surchargee avec un secret unique d'au moins 32 caracteres, sinon l'API refuse de demarrer.

3. Lancer le frontend:

```bash
npm --prefix src/frontend run dev
```

4. Se connecter avec un compte demo seedé localement si `Infrastructure__SeedDemoData=true`:

- `employee@accessflow.local` / `Employee123!`
- `manager@accessflow.local` / `Manager123!`
- `admin@accessflow.local` / `Admin123!`

Ces identifiants sont strictement reserves au developpement local seedé. Ils ne doivent jamais etre repris en preproduction, production, documentation client ou captures partagees.

5. Configurer le frontend si besoin avec:

```bash
VITE_API_BASE_URL=http://localhost:8080/api/v1
```

## Lancement local avec Docker

1. Copier `.env.example` vers `.env` et ajuster les variables de dev.
2. Appliquer les migrations SQL depuis Docker Compose:

```bash
make docker-migrate
```

3. Demarrer la stack:

```bash
docker compose up --build
```

4. Acceder aux services:
- frontend: `http://localhost:5173`
- API: `http://localhost:8080`
- health API: `http://localhost:8080/health`

## Deploiement production avec Docker Compose

Le fichier [docker-compose.prod.yml](/Users/valandriani/Code/Projets/AccessFlow/docker-compose.prod.yml) deploie:
- `api` ASP.NET Core
- `frontend` Vue servi par Nginx
- `edge` Caddy pour HTTPS automatique et routage

Preparation:
1. Copier `.env.example` vers `.env`.
2. Renseigner au minimum:
- `APP_ENV=Production`
- `ACCESSFLOW_DOMAIN`
- `CADDY_EMAIL`
- `API_CORS_ORIGINS=https://<votre-domaine>`
- `VITE_API_BASE_URL=/api/v1`
- `JWT_SIGNING_KEY`
- `ConnectionStrings__Postgres`
- `ConnectionStrings__Redis`
3. Ouvrir les ports `80` et `443`.

Lancement:

```bash
docker compose -f docker-compose.prod.yml run --rm migrate
docker compose -f docker-compose.prod.yml up -d --build
```

Verification:
- `https://<votre-domaine>/healthz`
- `https://<votre-domaine>/health/live`
- `https://<votre-domaine>/health/ready`

## Configuration

Toute configuration passe par variables d'environnement.

Variables importantes:
- `APP_ENV`
- `Jwt__Issuer` via `JWT_ISSUER` dans le compose
- `Jwt__Audience` via `JWT_AUDIENCE` dans le compose
- `Jwt__SigningKey` via `JWT_SIGNING_KEY` dans le compose
- `RateLimiting__Login__PermitLimit` via `RATE_LIMIT_LOGIN_PERMIT_LIMIT`
- `RateLimiting__Login__WindowSeconds` via `RATE_LIMIT_LOGIN_WINDOW_SECONDS`
- `Infrastructure__SeedDemoData`
- `API_CORS_ORIGINS`
- `ConnectionStrings__Postgres`
- `ConnectionStrings__Redis`
- `VITE_API_BASE_URL`
- `ACCESSFLOW_DOMAIN`
- `CADDY_EMAIL`

Le backend n'utilise plus de persistance memoire pour le runtime applicatif. PostgreSQL est maintenant requis pour conserver utilisateurs, ressources, demandes, historique et audit entre redemarrages.
La valeur par defaut de `Jwt__SigningKey` est strictement reservee au developpement local.

## Transition vers PostgreSQL

Le passage a PostgreSQL est traite comme une rupture assumee.

Regles:
- aucune migration de donnees SQL Server -> PostgreSQL n'est fournie dans ce depot
- les environnements existants doivent etre reprovisionnes sur une base PostgreSQL vide
- seules les donnees de demonstration locales peuvent etre recreees automatiquement via `Infrastructure__SeedDemoData=true`
- `PreProduction` et `Production` doivent etre consideres comme de nouveaux environnements PostgreSQL

## Commandes utiles

```bash
make help
make lint
make typecheck
make test
make frontend-build
make backend-publish
make docker-migrate
make docker-build
make ci
make update-docs
```

## Execution locale des tests backend

La commande de reference reste `make test`, qui s'appuie sur `dotnet test`.

Sur un terminal local classique, elle doit etre executee telle quelle.
Dans certains terminaux sandboxes ou environnements agentiques, le runner .NET peut echouer a ouvrir ses canaux IPC locaux. Dans ce cas:
- autoriser l'execution hors sandbox pour `make test` ou `dotnet test`
- conserver GitHub Actions comme confirmation independante de la quality gate backend

La CI ne remplace pas l'execution locale quand elle est possible, mais elle sert de filet de verification reproductible quand l'environnement interactif impose des restrictions IPC.

## CI/CD

La pipeline GitHub Actions [`.github/workflows/ci.yml`](/Users/valandriani/Code/Projets/AccessFlow/.github/workflows/ci.yml) execute:
- lint
- tests backend
- typecheck frontend
- build frontend
- build et publish backend
- build des images Docker backend et frontend

La job backend publie aussi les resultats de test `TRX` comme artefacts CI pour faciliter le diagnostic si l'execution locale est contrainte par un sandbox.

Promotion recommandee:
1. `feature/*` ou `fix/*` vers `develop`
2. validation en `PreProduction`
3. promotion de `develop` vers `main`
4. deploiement `Production`

## Options de deploiement

### Azure App Service

Option recommandee si vous voulez le moins d'operations:
- App Service Linux pour l'API via image Docker backend
- App Service ou Static Web App pour le frontend
- certificats geres par Azure
- secrets via App Settings / Key Vault
- monitoring via Application Insights

### VPS OVH simple

Option recommandee si vous voulez une pile unique et peu couteuse:
- Ubuntu LTS
- Docker Engine + plugin Compose
- [docker-compose.prod.yml](/Users/valandriani/Code/Projets/AccessFlow/docker-compose.prod.yml)
- Caddy pour HTTPS automatique
- sauvegardes de volumes et export SQL planifies par cron
- monitoring minimal via logs Docker et sonde HTTP externe

## Documentation

- `docs/architecture.md`
- `docs/operations.md`
- `docs/production-readiness.md`
- `docs/release-flow.md`
- `docs/generated/backend-inventory.md`
