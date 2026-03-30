# Architecture

## Vue d'ensemble

AccessFlow reste organise en `Domain -> Application -> Infrastructure -> API`.

```text
Vue SPA -> ASP.NET Core API -> Application -> Domain
                             -> Infrastructure -> SQL Server via EF Core

Docker Compose production -> Caddy edge -> Vue frontend + ASP.NET Core API
```

Le frontend consomme uniquement l'API versionnee en `/api/v1`.

## Domain

Le domaine porte:
- `UserAccount`
- `Resource`
- `AccessRequest`
- `AccessRequestHistoryEntry`
- `AuditLogEntry`
- les enums `UserRole` et `AccessRequestStatus`

Regles metier actuellement portees par `Domain`:
- validation stricte des champs obligatoires
- transitions controlees `Draft -> Submitted -> Approved|Rejected`
- `Cancelled` autorise uniquement depuis `Draft` ou `Submitted`
- un demandeur ne peut pas approuver sa propre demande
- seuls `Manager` et `Admin` peuvent approuver ou rejeter
- l'historique des actions est distinct de l'etat courant

## Application

Les cas d'usage sont orchestres par:
- `AuthService`
- `ResourceService`
- `AccessRequestService`
- `AuditService`

`Application` expose:
- DTOs de lecture
- commandes de mutation
- pagination via `PageQuery` et `PagedResult`
- cache applicatif sur le catalogue de ressources
- interfaces de repository et de hashage de mot de passe

## Infrastructure

Le MVP s'appuie sur:
- `AccessFlowDbContext` sur SQL Server
- des repositories EF Core pour users, ressources, demandes, historique et audit
- un seed optionnel de comptes demo et de ressources initiales
- un hashage SHA-256 simple pour les credentials demo
- un cache distribue optionnel pour la liste paginee des ressources
- une sequence applicative persistee pour les numeros de demandes

Cette couche isole le detail technique. SQL Server est maintenant le stockage principal sans remonter dans `Domain` ou `API`.

## API

L'API ASP.NET Core expose:
- login JWT
- endpoints proteges par authentification et roles selon les routes
- validation HTTP via data annotations et contraintes de pagination
- limitation de taux sur `POST /api/v1/auth/login`
- headers HTTP de securite
- controle d'autorisation par role dans les services
- pagination sur les listes
- logs structures des requetes et des erreurs
- mapping centralise des erreurs metier en reponses HTTP JSON sans fuite technique
- health checks `GET /health`, `GET /health/live`, `GET /health/ready`
- support des reverse proxies via `X-Forwarded-*`

## Frontend

Le frontend Vue est structure autour de:
- `router/` pour les routes et guards
- `stores/` pour la session utilisateur
- `lib/api.ts` pour le client HTTP
- `layouts/` pour la navigation
- `views/` pour login, dashboard, demandes et panneau admin
- `components/ui/` pour les briques reutilisables

## Configuration

Le backend lit sa configuration via:
- `ASPNETCORE_ENVIRONMENT`
- `Jwt__Issuer`
- `Jwt__Audience`
- `Jwt__SigningKey`
- `RateLimiting__Login__PermitLimit`
- `RateLimiting__Login__WindowSeconds`
- `RateLimiting__Login__QueueLimit`
- `Infrastructure__SeedDemoData`
- `API_CORS_ORIGINS`
- `ConnectionStrings__SqlServer`
- `ConnectionStrings__Redis`

Le frontend lit:
- `VITE_API_BASE_URL`

Le deploiement compose de production ajoute:
- `ACCESSFLOW_DOMAIN`
- `CADDY_EMAIL`

## Limites actuelles

Le MVP est fonctionnel mais non finalise production:
- migrations appliquees au demarrage, mais sans pipeline de revision de schema encore formalise
- pas de refresh token
- pas d'export d'audit
