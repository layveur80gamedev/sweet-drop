using UnityEngine;

public class UIPressToStartAnimation : MonoBehaviour
{
    [SerializeField] private float scaleMultiplier = 1.1f;
    [SerializeField] private float speed = 1f;

    private Vector3 originalScale;
    private float elapsedPhase;

    private void Start()
    {
        originalScale = transform.localScale;
    }

    private void Update()
    {
        elapsedPhase += Time.deltaTime * speed;
        float scale = 1f + Mathf.Sin(elapsedPhase) * (scaleMultiplier - 1f);
        transform.localScale = originalScale * scale;
    }
}
