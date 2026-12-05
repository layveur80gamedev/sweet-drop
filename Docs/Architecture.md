# Architecture

Les composants Unity communiquent via les références de scène, les composants des fruits et les gestionnaires accessibles par instance statique.

```mermaid
flowchart TD
    Start[FruitSpawnerOnClick] --> FruitController
    FruitController --> SpawnManager
    SpawnManager --> Preview[Aperçu du prochain fruit]
    SpawnManager --> Fruit
    Fruit --> ScoreManager
    Fruit --> AudioManager
    Fruit --> FruitPushEffect
    Fruit --> UIPopEffect
    ScoreManager --> PlayerPrefs
    AudioSettingsUI --> AudioManager
    AudioManager --> AudioMixer
```

FruitController gère le placement et la surveillance de la défaite. Fruit traite les collisions et la fusion. SpawnManager choisit le prochain fruit et génère les prefabs. FruitRepulsion et CollarAssist complètent les interactions physiques. ModernUIFloat, UIPressToStartAnimation, CloudController et FloatingObject animent les éléments visuels.

Les tests appellent ScoreManager et la méthode de calcul de score de Fruit directement, sans simuler les collisions.
