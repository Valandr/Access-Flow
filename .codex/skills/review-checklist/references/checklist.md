# Checklist de Code Review

## 1. Compréhension du besoin

- [ ] Le changement répond bien au besoin métier / produit
- [ ] Le scope de la PR est clair
- [ ] Les cas nominaux sont couverts
- [ ] Les edge cases importants sont pris en compte
- [ ] Le comportement attendu est compréhensible sans explication orale

## 2. Conception / Architecture

- [ ] La solution est simple et proportionnée au besoin
- [ ] Il n’y a pas de sur-engineering inutile
- [ ] Les responsabilités sont bien séparées
- [ ] Le code est cohérent avec l’architecture existante
- [ ] La duplication est évitée ou justifiée
- [ ] Le changement n’introduit pas de dette technique inutile
- [ ] Le choix fait sera maintenable dans le temps

## 3. Lisibilité / Maintenabilité

- [ ] Les noms de variables, fonctions, classes et composants sont clairs
- [ ] Le code est facile à lire et à suivre
- [ ] Les fonctions / composants ne sont pas inutilement gros
- [ ] L’intention métier est visible rapidement
- [ ] Les commentaires sont utiles et non redondants
- [ ] Le code mort / inutile a été supprimé
- [ ] Les abstractions rendent le code plus clair, pas plus confus

## 4. Robustesse / Fiabilité

- [ ] Les erreurs sont gérées correctement
- [ ] Les cas `null`, `undefined` et valeurs invalides sont traités
- [ ] Les comportements inattendus côté client et serveur sont pris en compte
- [ ] Il n’y a pas d’effet de bord surprenant
- [ ] Les retries / timeouts / fallbacks sont gérés si nécessaire
- [ ] Le code évite les comportements fragiles ou implicites
- [ ] Les états de chargement, d’erreur et de vide sont bien gérés

## 5. Sécurité

- [ ] Les entrées utilisateur sont validées
- [ ] Les données sensibles ne sont pas exposées
- [ ] Les permissions / auth / authz sont correctement appliquées
- [ ] Les logs n’exposent pas d’informations sensibles
- [ ] Le code évite les risques classiques (XSS, injection, CSRF, etc.)
- [ ] Les secrets / tokens / credentials ne sont pas dans le code
- [ ] Les accès aux ressources sont correctement contrôlés

## 6. Performance

- [ ] Il n’y a pas de requêtes inutiles
- [ ] Il n’y a pas de calcul coûteux inutile
- [ ] Le rendu UI évite les re-renders excessifs
- [ ] Le chargement des données est raisonnable
- [ ] Le code évite les N+1 ou appels redondants
- [ ] La volumétrie / pagination / lazy loading sont gérés si besoin
- [ ] Aucune optimisation prématurée inutile n’a été ajoutée

## 7. Tests

- [ ] Les tests couvrent les comportements critiques
- [ ] Les cas d’erreur et edge cases utiles sont testés
- [ ] Les tests sont lisibles et maintenables
- [ ] Les tests vérifient le comportement, pas trop l’implémentation
- [ ] Le niveau de test est proportionné au risque du changement
- [ ] Les tests ne donnent pas une fausse impression de sécurité
- [ ] La PR n’introduit pas de régression visible non couverte

## 8. Observabilité / Exploitation

- [ ] Les erreurs seront visibles et diagnosables en production
- [ ] Les logs sont utiles sans être bruyants
- [ ] Les métriques / traces utiles existent si nécessaire
- [ ] Le changement est déployable et rollbackable
- [ ] Les impacts en production sont compréhensibles
- [ ] Les feature flags sont utilisés si le risque le justifie

## 9. Cohérence d’équipe

- [ ] Le code respecte les conventions du projet
- [ ] Le style est cohérent avec le reste de la codebase
- [ ] Le vocabulaire métier est cohérent
- [ ] Les patterns utilisés sont alignés avec ceux de l’équipe
- [ ] Le niveau de complexité est adapté à l’équipe

## 10. Points spécifiques Front-end

- [ ] L’UI gère loading / error / empty states
- [ ] L’accessibilité est prise en compte (clavier, focus, labels, ARIA)
- [ ] Le composant est suffisamment découplé
- [ ] La logique métier n’est pas inutilement mélangée à la vue
- [ ] Les formulaires sont correctement validés
- [ ] Le responsive est correct
- [ ] Les hooks / effets / dépendances sont corrects
- [ ] Il n’y a pas de risque évident de bug d’état ou de race condition

## 11. Points spécifiques Back-end / API

- [ ] Le contrat API est clair et cohérent
- [ ] Les statuts HTTP sont corrects
- [ ] La validation serveur est présente
- [ ] Les erreurs retournées sont utiles
- [ ] Les migrations sont sûres
- [ ] La compatibilité backward est préservée si nécessaire
- [ ] Les transactions / verrous / concurrence sont gérés si besoin
- [ ] L’idempotence est assurée quand nécessaire

## 12. Décision de review

- [ ] Rien de bloquant identifié
- [ ] Les points bloquants sont explicitement signalés
- [ ] Les suggestions non bloquantes sont distinguées du reste
- [ ] Le feedback est clair, actionnable et respectueux

## Format de review

- Bloquants :
- Points importants :
- Suggestions :
- Nits :
- Verdict :
