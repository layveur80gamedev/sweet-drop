using UnityEngine;

public class FruitPushEffect : MonoBehaviour
{
    [Header("Réglages du push")]
    [SerializeField] private float pushRadius = 1.5f;
    [SerializeField] private float pushForce = 5f;

    public void TriggerPush()
    {
        Collider2D[] nearbyFruits = Physics2D.OverlapCircleAll(transform.position, pushRadius);

        foreach (Collider2D fruitCollider in nearbyFruits)
        {
            if (fruitCollider.gameObject == gameObject ||
                !fruitCollider.TryGetComponent(out Rigidbody2D fruitBody))
            {
                continue;
            }

            Vector2 direction = (fruitCollider.transform.position - transform.position).normalized;
            fruitBody.AddForce(direction * pushForce, ForceMode2D.Impulse);
        }
    }

#if UNITY_EDITOR
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(1f, 0.5f, 0f, 0.4f);
        Gizmos.DrawWireSphere(transform.position, pushRadius);
    }
#endif
}
