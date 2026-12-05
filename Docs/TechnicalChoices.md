# Choix techniques et limites

- Génération pondérée : 35 %, 35 %, 25 %, 4 %, 1 % avant rejet des répétitions consécutives.
- Fusion : verrouillage des deux fruits, création au milieu des positions, nettoyage différé de 0,05 seconde. Au dernier niveau, les deux fruits disparaissent.
- Score : index du fruit + 5, formule historique conservée. Record entier dans PlayerPrefs.
- Refactorisation : méthodes dédiées, constantes, vérifications de références et mise en cache de composants.

## Différences avec la version jouable
La copie inclut des corrections de gestion du mode muet, de sauvegarde audio, de déplacement des nuages, d'annulation de la défaite et de validation de la configuration de fusion. Voir aussi les notes de révision.

## Limites
Le contrôleur des fruits fusionnés reste désactivé ; la détection de défaite mérite une validation en jeu. Les références Inspector, les tags, les prefabs, les versions des packages et le mixer n'ont pas été vérifiés. Les tests ne couvrent ni la physique ni l'audio, et ne vérifient pas la persistance après redémarrage. Compilation et exécution à effectuer sur une copie de travail uniquement.
