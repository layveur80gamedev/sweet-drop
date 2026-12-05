using UnityEngine;

[RequireComponent(typeof(RectTransform))]
public class ModernUIFloat : MonoBehaviour
{
    public float floatSpeed = 1.5f;
    public float floatHeight = 15f;
    public float rotationSpeed = 0f;

    private RectTransform rectTransform;
    private Vector2 startPosition;

    private void Start()
    {
        rectTransform = GetComponent<RectTransform>();
        startPosition = rectTransform.anchoredPosition;
    }

    private void Update()
    {
        float wave = Mathf.Sin(Time.time * floatSpeed);
        rectTransform.anchoredPosition = startPosition + Vector2.up * (wave * floatHeight);

        if (rotationSpeed != 0f)
            rectTransform.localRotation = Quaternion.Euler(0f, 0f, wave * rotationSpeed);
    }
}
