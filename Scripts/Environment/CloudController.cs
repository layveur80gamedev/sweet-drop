using UnityEngine;

public class CloudController : MonoBehaviour
{
    [SerializeField] private float speed = 1f;
    [SerializeField] private float resetPositionX = -15f;
    [SerializeField] private float startPositionX = 15f;
    [SerializeField] private float minY = -2f;
    [SerializeField] private float maxY = 5f;

    private void Update()
    {
        transform.Translate(Vector3.left * speed * Time.deltaTime, Space.World);

        if (transform.position.x <= resetPositionX)
            ResetPosition();
    }

    private void ResetPosition()
    {
        float randomY = Random.Range(minY, maxY);
        transform.position = new Vector3(startPositionX, randomY, transform.position.z);
    }
}
