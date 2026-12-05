using System.Collections;
using UnityEngine;

public class UIPopEffect : MonoBehaviour
{
    public static UIPopEffect instance;

    public float popScale = 1.2f;
    public float popDuration = 0.1f;

    private Vector3 originalScale;
    private bool isPopping;

    private void Awake()
    {
        originalScale = transform.localScale;
        instance = this;
    }

    private void OnDestroy()
    {
        if (instance == this)
            instance = null;
    }

    public void Pop()
    {
        if (isPopping)
            return;

        StartCoroutine(PopCoroutine());
    }

    private IEnumerator PopCoroutine()
    {
        isPopping = true;
        transform.localScale = originalScale * popScale;

        yield return new WaitForSeconds(popDuration);

        transform.localScale = originalScale;
        isPopping = false;
    }
}
