using UnityEngine;

public class FruitSpawnerOnClick : MonoBehaviour
{
    [SerializeField] private GameObject fruitPrefab;
    [SerializeField] private Vector2 spawnPosition = new Vector2(0, 3);
    [SerializeField] private bool spawnOnlyOnce = false;

    public FruitSpawnerOnClick Scripts;
    public GameObject UIPressToStart;

    private bool hasSpawned;

    private void Update()
    {
        if (!Input.GetMouseButtonDown(0) || (spawnOnlyOnce && hasSpawned))
            return;

        if (fruitPrefab == null)
        {
            Debug.LogWarning("First fruit prefab is missing.", this);
            return;
        }

        SpawnFruit();
        hasSpawned = true;

        if (UIPressToStart != null)
            UIPressToStart.SetActive(false);
    }

    private void SpawnFruit()
    {
        Instantiate(fruitPrefab, spawnPosition, Quaternion.identity);

        if (Scripts != null)
            Scripts.enabled = false;
    }
}
