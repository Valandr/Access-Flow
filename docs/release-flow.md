# Release Flow

## Branches

- `main`: production
- `develop`: integration / preproduction
- `feature/*`: nouvelles fonctionnalites
- `fix/*`: corrections hors urgence production
- `hotfix/*`: corrections urgentes de production

## Regles

- aucun commit direct sur `main`
- Pull Request obligatoire
- revue obligatoire avant merge
- CI verte obligatoire avant merge

## Flux standard

1. Creer une branche `feature/*` depuis `develop`.
2. Developper la fonctionnalite.
3. Executer `make ci`.
4. Ouvrir une Pull Request vers `develop`.
5. Valider la revue et la CI.
6. Merger vers `develop`.
7. Valider en `PreProduction`.
8. Ouvrir une Pull Request de `develop` vers `main`.
9. Merger vers `main` apres validation finale.
10. Deployer `main` vers `Production` avec les variables `Production`.

## Flux de correction

### Fix

1. Creer une branche `fix/*` depuis `develop`.
2. Corriger le probleme.
3. Executer `make ci`.
4. Ouvrir une Pull Request vers `develop`.

### Hotfix

1. Creer une branche `hotfix/*` depuis `main`.
2. Corriger le probleme critique.
3. Executer `make ci`.
4. Ouvrir une Pull Request vers `main`.
5. Reporter ensuite la correction vers `develop`.

## Exigences de merge

Avant tout merge:
- CI verte
- documentation impactee mise a jour
- `make update-docs` execute si l'inventaire backend change
- absence de secret ou de configuration locale committe
- checks qualite valides
- verification des variables d'environnement ciblees
- verification du plan de rollback si la release touche le runtime ou le deploiement

## Protection de branches

La plateforme Git doit appliquer au minimum:
- protection de `main`
- protection de `develop`
- interdiction du push direct sur `main`
- obligation d'au moins une revue
- obligation des checks CI requis

## Particularites du socle technique

Avant tout merge impactant la stack:
- verifier la coherence entre backend, frontend et `docker-compose.yml`
- verifier la coherence avec `docker-compose.prod.yml`
- verifier `.env.example`
- verifier les hooks Husky et les controles repository
