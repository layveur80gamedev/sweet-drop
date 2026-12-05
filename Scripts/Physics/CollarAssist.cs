using UnityEngine;

public class CollarAssist : MonoBehaviour
{
    [SerializeField] private float assistForce = 2f;
    [SerializeField] private Vector2 assistDirection = new Vector2(0f, -1f);
    [SerializeField] private LayerMask fruitLayer;

    private void OnTriggerStay2D(Collider2D collision)
    {
        int collisionLayer = 1 << collision.gameObject.layer;

        if ((fruitLayer.value & collisionLayer) == 0)
            return;

        if (!collision.TryGetComponent(out Rigidbody2D fruitBody))
            return;

        fruitBody.AddForce(assistDirection.normalized * assistForce, ForceMode2D.Force);
    }
}
