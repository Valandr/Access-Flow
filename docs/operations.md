# Operations

## Environnements

Environnements cibles:
- `Development`
- `PreProduction`
- `Production`

Le backend utilise maintenant SQL Server comme stockage principal.
Le chemin de deploiement cible en ligne repose sur Docker Compose en production, ou sur Azure App Service avec les memes variables.

## Prerequis

- SDK .NET 10
- Node.js 24
- npm

## Demarrage local

1. Installer les dependances:

```bash
npm install
npm --prefix src/frontend install
```

2. Lancer l'API:

```bash
dotnet run --project src/backend/AccessFlow.API
```

3. Lancer le frontend:

```bash
npm --prefix src/frontend run dev
```

4. Ouvrir le frontend et se connecter avec un compte demo.

## Demarrage local Docker

1. Copier `.env.example` vers `.env`.
2. Ajuster les variables de dev si besoin.
3. Appliquer les migrations:

```bash
make docker-migrate
```

4. Executer:

```bash
docker compose up --build
```

5. Verifier:
- frontend `http://localhost:5173`
- API `http://localhost:8080`
- health `http://localhost:8080/health`

## Comptes demo

- `employee@accessflow.local` / `Employee123!`
- `manager@accessflow.local` / `Manager123!`
- `admin@accessflow.local` / `Admin123!`

## Configuration

Variables attendues:
- `APP_ENV`
- `JWT_ISSUER`
- `JWT_AUDIENCE`
- `JWT_SIGNING_KEY`
- `RATE_LIMIT_LOGIN_PERMIT_LIMIT`
- `RATE_LIMIT_LOGIN_WINDOW_SECONDS`
- `RATE_LIMIT_LOGIN_QUEUE_LIMIT`
- `Infrastructure__SeedDemoData`
- `Infrastructure__ApplyMigrationsOnStartup`
- `API_CORS_ORIGINS`
- `ConnectionStrings__SqlServer`
- `ConnectionStrings__Redis`
- `VITE_API_BASE_URL`
- `ACCESSFLOW_DOMAIN`
- `CADDY_EMAIL`

Mapping runtime:
- le compose mappe `JWT_*` vers `Jwt__*`
- le compose mappe `RATE_LIMIT_*` vers `RateLimiting__Login__*`
- `PreProduction` et `Production` sont supportes par `appsettings.PreProduction.json` et `appsettings.Production.json`
- `Infrastructure__SeedDemoData=false` est recommande en production
- `Infrastructure__ApplyMigrationsOnStartup=false` est recommande hors developpement

## Migrations SQL

En `Development`, l'application peut appliquer les migrations au demarrage.
En `PreProduction` et `Production`, il faut les piloter explicitement avant de lancer le service:

```bash
make backend-migrate
```

Le mode `backend-migrate` execute l'API avec `--migrate-only`, applique les migrations EF Core, initialise la sequence des demandes puis s'arrete sans exposer le service HTTP.

En flux tout-Docker, utiliser:

```bash
make docker-migrate
```

La commande demarre `sqlserver` et `redis`, puis execute le service Compose `migrate` dans le meme reseau Docker que l'API.

## Journalisation

Le backend s'appuie sur la journalisation standard ASP.NET Core, ajoute un log structure des requetes HTTP et produit aussi un journal metier consultable via l'endpoint d'audit.

Regles:
- ne jamais logguer de secret
- garder les messages explicites et courts
- ne pas utiliser `console.log` dans le code committe
- centraliser les logs applicatifs via la plateforme cible ou un agregateur

## Monitoring et health checks

Endpoints:
- `GET /health`
- `GET /health/live`
- `GET /health/ready`
- `GET /healthz` sur l'edge Caddy

Surveillance minimale recommandee:
- sonde HTTP externe sur `/healthz`
- collecte des logs conteneurs
- alerte sur echec des health checks
- alerte sur taux de `429`, `5xx` et saturation CPU / memoire

## Sauvegardes

Sauvegardes minimales a mettre en place avant production:
- dump SQL Server quotidien avec retention
- sauvegarde des volumes Docker `caddy-data` et `caddy-config`
- export regulier des secrets depuis le gestionnaire de secrets de la plateforme
- test de restauration au moins une fois par sprint

La procedure de backup ci-dessus est obligatoire, car les donnees metier sont maintenant stockees dans SQL Server.

## Verification locale

Avant toute PR:

```bash
make lint
make typecheck
make test
make ci
make update-docs
```

`make test` execute les runners `AccessFlow.Domain.Tests` et `AccessFlow.Application.Tests`.
`make update-docs` regenere `docs/generated/backend-inventory.md`.

## Incidents

- une erreur renvoie une reponse JSON standardisee avec `title`, `detail` et `traceId`
- une correction non urgente passe par `fix/*`
- une correction urgente passe par `hotfix/*`

## Rollback

Rollback deploiement compose:
1. conserver le tag de la release precedente pour les images backend et frontend
2. remettre les tags precedents dans le manifest ou relancer le build de la release precedente
3. executer `docker compose -f docker-compose.prod.yml up -d`
4. verifier `/healthz`, `/health/live` et le login
5. documenter l'incident et ouvrir une branche `hotfix/*` si necessaire

Rollback Azure App Service:
1. redeployer l'image precedente ou utiliser un deployment slot
2. rebasculer le slot vers la version stable
3. verifier les health checks et la connexion utilisateur

## HTTPS et exposition

- sur Azure App Service, utiliser les certificats geres par Azure
- sur OVH VPS, le compose production utilise Caddy pour emettre et renouveler les certificats
- ne jamais exposer directement l'API sur internet sans reverse proxy TLS

## Evolution

Avant toute evolution du schema SQL, documenter:
- la strategie de migration du schema
- les seeds initiaux
- la sauvegarde/restauration
- la retention des logs et audits
