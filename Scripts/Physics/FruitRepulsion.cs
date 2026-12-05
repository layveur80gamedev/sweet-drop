using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class FruitRepulsion : MonoBehaviour
{
    public float repulsionForce = 8f;

    private Rigidbody2D fruitBody;

    private void Awake()
    {
        fruitBody = GetComponent<Rigidbody2D>();
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (!collision.gameObject.CompareTag("Fruit"))
            return;

        Vector2 direction = (transform.position - collision.transform.position).normalized;
        fruitBody.AddForce(direction * repulsionForce, ForceMode2D.Force);
    }
}
