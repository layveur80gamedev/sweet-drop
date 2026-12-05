# Tests automatisés — Sweet Drop

Six cas de test NUnit en Play Mode, ajoutés à la version de consultation refactorisée avec assistance IA. Non exécutés à ce jour.

## Exécution (copie de travail uniquement)

1. Créer une copie Unity 2022.3.45f1 avec TextMeshPro, Cinemachine (2.x), Unity UI et Unity Test Framework (`com.unity.test-framework`). Ne pas utiliser le projet original.
2. Placer les 15 scripts sous `Assets/SweetDrop/Scripts/` et `SweetDrop.Runtime.asmdef` à la racine de ce dossier. Vérifier les références d'assemblage selon les packages installés.
3. Placer `SweetDropGameplayTests.cs` et `SweetDrop.PlayModeTests.asmdef` dans `Assets/SweetDrop/Tests/PlayMode/` (hors du dossier Scripts).
4. Ouvrir Window > General > Test Runner, onglet PlayMode, Run All, depuis une scène vide sans managers du jeu.

Les tests créent leurs propres objets et restaurent la clé PlayerPrefs BestScore après chaque cas. Utiliser un environnement de test dédié. Aucun asset graphique ou prefab n'est requis pour ces cas. Les tests vérifient l'accumulation, la conservation et la mise à jour du record, ainsi que trois valeurs de la formule de score de fusion (index + 5). Ils ne simulent pas une collision, ne vérifient pas le disque après redémarrage et ne couvrent pas la physique ni l'audio. Aucun résultat de réussite n'est revendiqué.
