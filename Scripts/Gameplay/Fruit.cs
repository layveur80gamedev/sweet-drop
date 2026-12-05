using System.Collections;
using UnityEngine;

public class Fruit : MonoBehaviour
{
    public int fruitIndex;
    public static Fruit instance;
    public GameObject GameObject;

    private const float MergeCleanupDelay = 0.05f;
    private const int BaseMergePoints = 5;

    private bool isMerged;
    private SpawnManager spawnManager;
    private FruitPushEffect pushEffect;

    private void Awake()
    {
        instance = this;
        pushEffect = GetComponent<FruitPushEffect>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (isMerged || !collision.gameObject.TryGetComponent(out Fruit otherFruit))
            return;

        if (otherFruit == this || otherFruit.isMerged || otherFruit.fruitIndex != fruitIndex)
            return;

        if (spawnManager == null)
            spawnManager = FindFirstObjectByType<SpawnManager>();

        if (spawnManager == null || spawnManager.fusionOrder == null ||
            fruitIndex < 0 || fruitIndex >= spawnManager.fusionOrder.Count ||
            (fruitIndex + 1 < spawnManager.fusionOrder.Count &&
             spawnManager.fusionOrder[fruitIndex + 1] == null))
        {
            Debug.LogError("Cannot merge fruits: invalid fusion configuration.", this);
            return;
        }

        // Lock both fruits before triggering effects or creating the next fruit.
        isMerged = true;
        otherFruit.isMerged = true;

        AddPointsOnFusion(fruitIndex);

        if (pushEffect != null)
            pushEffect.TriggerPush();

        if (AudioManager.instance != null)
            AudioManager.instance.PlayGoutteSound();

        StartCoroutine(FusionCoroutine(otherFruit));
    }

    private IEnumerator FusionCoroutine(Fruit otherFruit)
    {
        int nextIndex = fruitIndex + 1;

        // At the final level, both fruits disappear without creating another fruit.
        if (nextIndex < spawnManager.fusionOrder.Count)
        {
            Vector3 mergePosition = (transform.position + otherFruit.transform.position) / 2f;
            GameObject nextPrefab = spawnManager.fusionOrder[nextIndex];
            GameObject newFruit = Instantiate(nextPrefab, mergePosition, Quaternion.identity);
            newFruit.SetActive(true);

            // A merged fruit must not follow the player's pointer.
            if (newFruit.TryGetComponent(out FruitController controller))
                controller.enabled = false;
        }

        yield return new WaitForSeconds(MergeCleanupDelay);

        Destroy(otherFruit.gameObject);
        Destroy(gameObject);
    }

    public void AddPointsOnFusion(float newFruitIndex)
    {
        float points = newFruitIndex + BaseMergePoints;

        if (UIPopEffect.instance != null)
            UIPopEffect.instance.Pop();

        if (ScoreManager.instance != null)
            ScoreManager.instance.AddScore(points);
    }
}
