# AGENTS.md

Ce depot est un template de base pour une application SaaS B2B de gestion des demandes d'acces, validations et audit.

## Objectif du depot

Fournir un socle propre avant toute implementation backend ou frontend, avec:
- une architecture cible simple
- des regles de qualite explicites
- une documentation vivante
- un workflow Git strict
- une base CI reutilisable

## Regles de travail

- Respecter l'architecture `Domain -> Application -> Infrastructure -> API`.
- Toute configuration passe par des variables d'environnement.
- Ne jamais versionner de secrets.
- Ne jamais committer de fichier `.env*`, sauf `.env.example`.
- Aucun commit direct sur `main`.
- Toute livraison passe par Pull Request.
- Garder les fichiers courts et les fonctions simples.
- Supprimer le code mort et eviter toute duplication.
- Ne pas committer de `console.log`.

## Branching model

- `main`: production
- `develop`: integration / preproduction
- `feature/*`: nouvelles fonctionnalites
- `fix/*`: corrections non urgentes
- `hotfix/*`: corrections urgentes de production

## Definition of done

Une contribution est consideree prete si:
- la documentation impactee est mise a jour
- `make lint` passe
- `make typecheck` passe
- `make test` passe
- `make ci` passe localement si possible

## Documentation vivante

Mettre a jour les documents suivants quand le depot evolue:
- `README.md`
- `docs/architecture.md`
- `docs/operations.md`
- `docs/production-readiness.md`
- `docs/release-flow.md`

## Convention d'implementation

- Favoriser des composants simples et lisibles.
- Rester explicite sur les responsabilites de chaque couche.
- Isoler les details techniques dans `Infrastructure`.
- Exposer les points d'entree dans `API`.
- Conserver les regles metier dans `Domain`.
- Orchestrer les cas d'usage dans `Application`.
