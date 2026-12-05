using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    [SerializeField] private List<GameObject> fruitPrefabs;
    public List<GameObject> fusionOrder;
    public Vector3 spawnPosition = new Vector3(0.28f, 3f, 0f);
    public SpriteRenderer nextFruitPreview;

    private const int RequiredFruitCount = 5;
    private const float SpawnDelay = 0.5f;
    private const float PreviewScale = 3.5f;

    private int nextFruitIndex = -1;
    private int lastFruitIndex = -1;

    private void Start()
    {
        nextFruitIndex = GetRandomFruitIndex();
        UpdateNextFruitPreview();
    }

    public void SpawnFruit()
    {
        StartCoroutine(SpawnFruitWithDelay());
    }

    private IEnumerator SpawnFruitWithDelay()
    {
        yield return new WaitForSeconds(SpawnDelay);

        if (fruitPrefabs == null || fruitPrefabs.Count != RequiredFruitCount)
        {
            Debug.LogWarning($"Expected exactly {RequiredFruitCount} spawnable fruits.", this);
            yield break;
        }

        if (nextFruitIndex < 0 || nextFruitIndex >= fruitPrefabs.Count || fruitPrefabs[nextFruitIndex] == null)
        {
            Debug.LogWarning("The next fruit prefab is missing or invalid.", this);
            yield break;
        }

        GameObject newFruit = Instantiate(fruitPrefabs[nextFruitIndex], spawnPosition, Quaternion.identity);
        newFruit.SetActive(true);

        nextFruitIndex = GetRandomFruitIndex();
        UpdateNextFruitPreview();
    }

    private void UpdateNextFruitPreview()
    {
        if (nextFruitPreview == null || fusionOrder == null ||
            nextFruitIndex < 0 || nextFruitIndex >= fusionOrder.Count)
            return;

        GameObject previewPrefab = fusionOrder[nextFruitIndex];
        if (previewPrefab == null || !previewPrefab.TryGetComponent(out SpriteRenderer renderer))
            return;

        nextFruitPreview.sprite = renderer.sprite;
        nextFruitPreview.transform.localScale = Vector3.one * PreviewScale;
    }

    private int GetRandomFruitIndex()
    {
        int index;

        // Reject consecutive identical draws while retaining the original weights.
        do
        {
            index = DrawWeightedFruitIndex();
        } while (index == lastFruitIndex);

        lastFruitIndex = index;
        return index;
    }

    private static int DrawWeightedFruitIndex()
    {
        float roll = Random.Range(0f, 100f);

        if (roll < 70f)
            return Random.Range(0, 2);
        if (roll < 95f)
            return 2;
        if (roll < 99f)
            return 3;

        return 4;
    }
}
