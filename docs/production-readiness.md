# Production Readiness

## Etat actuel

Le depot est deployable pour une exposition en ligne simple, avec des limites connues liees au pilotage encore basique des migrations SQL.

## Ce qui est present

- authentification JWT
- validation d'entree stricte sur les commandes API
- rate limiting sur le login
- headers HTTP de securite
- roles `Employee`, `Manager`, `Admin`
- regles de transition de statut testees
- CRUD ressources cote admin
- historique metier separe de l'etat courant
- audit consultable
- cache distribue optionnel pour les listes de ressources
- frontend connecte a l'API
- persistance PostgreSQL durable via EF Core
- health checks `live`, `ready` et global
- logs de requetes standardises
- Dockerfiles backend et frontend
- compose de production avec Caddy et HTTPS automatique
- CI avec lint, tests, build frontend/backend et build Docker
- lint, typecheck et tests locaux

## Gaps avant production

- renforcer la strategie de revision et de rollback du schema SQL
- durcir la gestion des mots de passe et des identites
- ajouter tests d'integration API
- ajouter observabilite technique complete
- definir retention et export du journal d'audit
- ajouter gestion fine des permissions et rotation des cles JWT

## Securite

- aucun secret versionne
- endpoints proteges par JWT
- endpoints critiques proteges par roles au niveau HTTP
- hashage des mots de passe par PBKDF2 avec comparaison en temps constant
- CORS configurable
- validation metier centralisee
- erreurs techniques masquees cote client
- support du reverse proxy et redirection HTTPS
- rate limiting present sur le login
- migrations SQL decouplees du demarrage HTTP en preprod et production

Points a renforcer:
- stockage des mots de passe hors seed demo
- gestion des comptes et lifecycle utilisateur
- rotation et revocation des tokens

## Exploitabilite

- endpoint `GET /health`
- endpoints `GET /health/live` et `GET /health/ready`
- logs applicatifs structures
- audit metier accessible via API
- front et edge avec health checks de conteneur
- documentation rollback et deploiement
- options de deploiement Azure et OVH

Points a renforcer:
- traces distribuees
- metriques
- alerting
- runbooks

## Position sur la reprise de donnees

La bascule vers PostgreSQL est consideree comme une remise a zero assumee.

Consequences:
- aucune migration de donnees SQL Server -> PostgreSQL n'est fournie
- un environnement existant doit etre reprovisionne sur une base PostgreSQL vide
- les donnees seedées de developpement peuvent etre recreees localement, pas les donnees metier existantes
- cette decision reste acceptable tant que le projet ne porte pas encore de donnees critiques a reprendre

## Checklist production

- health checks actifs sur API, frontend et reverse proxy
- monitoring branche sur la plateforme cible
- logs centralises et sans secrets
- sauvegardes planifiees et restaurees en test
- rollback documente
- HTTPS termine au niveau edge
- rate limiting configure en preprod et prod

## Strategie de deploiement recommandee

Option 1:
- Azure App Service pour l'API et le frontend
- certificats et supervision geres par Azure
- secrets via App Settings / Key Vault

Option 2:
- VPS OVH Ubuntu LTS
- Docker Compose production
- Caddy pour HTTPS
- surveillance externe sur `/healthz`

## Decision

Le depot peut servir de base de deploiement preprod et production legere avec stockage durable PostgreSQL.

La production avec donnees critiques doit rester conditionnee a des tests d'integration, une observabilite complete et une strategie explicite de reprise de donnees si une migration inter-base devient necessaire.
