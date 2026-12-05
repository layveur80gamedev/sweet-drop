# Sweet Drop

Jeu de fusion de fruits développé en C# avec Unity 2022.3.45f1.

**[Jouer sur itch.io](https://layveur80.itch.io/sweetdrop)**

## Gameplay
Le joueur fait tomber des fruits dans un bocal. Deux fruits identiques peuvent fusionner pour former un fruit de niveau supérieur et rapporter des points. Le prochain fruit est affiché et le meilleur score est conservé localement.

<p align="center">
<img src="Media/menu.png" width="300" alt="Menu principal">
<img src="Media/gameplay.png" width="300" alt="Partie en cours">
</p>

## Technologies
Unity 2D, C#, Rigidbody2D, coroutines, TextMeshPro, Cinemachine, AudioMixer, PlayerPrefs et Unity Test Framework (NUnit).

## Organisation
- `Scripts/` : 15 composants répartis par responsabilité (gameplay, managers, physique, interface, environnement).
- `Tests/` : six cas de test Play Mode proposés pour le score et le record.
- `Docs/` : architecture et choix techniques.

## Tests et état du projet
Voir [le guide des tests](Tests/README.md). Les tests et les scripts refactorisés n'ont pas été compilés ni exécutés dans Unity. Aucun résultat de réussite n'est revendiqué.

Ce dépôt présente une copie du code retravaillée. La version jouable sur itch.io est la version originale. Les scènes, prefabs, assets et réglages Unity ne sont pas inclus : ce dépôt ne constitue pas un projet Unity complet exécutable. Les versions exactes des packages restent à vérifier.

## Documentation
- [Architecture](Docs/Architecture.md)
- [Choix techniques et limites](Docs/TechnicalChoices.md)
