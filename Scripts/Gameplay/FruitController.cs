using System.Collections;
using Cinemachine;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Rigidbody2D), typeof(SpriteRenderer))]
public class FruitController : MonoBehaviour
{
    // Existing public fields retained for compatibility with the original project.
    public static FruitController instance;
    public bool CanDie;
    public bool isInDropZone;
    public SpriteRenderer BorduBocal;
    public SpriteRenderer BorduBocalRouge;
    public CinemachineImpulseSource impulseSource;

    [SerializeField] private float fixedY;
    [SerializeField] private float moveSpeed;
    [SerializeField] private float maxFallSpeed;

    private const float TopScreenFraction = 0.2f;
    private const float DeathGracePeriod = 1f;
    private const float DeathZoneDelay = 3.5f;
    private const float BlinkDuration = 3f;
    private const float BlinkInterval = 0.2f;

    private Rigidbody2D rb;
    private SpawnManager spawner;
    private Camera mainCamera;
    private SpriteRenderer fruitSprite;
    private Color originalColor;
    private Coroutine gameOverRoutine;
    private bool isDragging = true;
    private bool isTouchingDeathZone;
    private bool isTouchBlocked;

    private void Awake()
    {
        instance = this;
        rb = GetComponent<Rigidbody2D>();
        fruitSprite = GetComponent<SpriteRenderer>();
        originalColor = fruitSprite.color;
    }

    private void Start()
    {
        rb.gravityScale = 0f;
        transform.position = new Vector2(0.28f, 3.25f);
        mainCamera = Camera.main;
        spawner = FindFirstObjectByType<SpawnManager>();

        if (impulseSource == null)
            impulseSource = FindFirstObjectByType<CinemachineImpulseSource>();
    }

    private void Update()
    {
        if (isDragging && !isTouchBlocked && mainCamera != null)
        {
            MoveWithPointer();

            if (Input.GetMouseButtonUp(0) && CanReleaseAtPointer())
                ReleaseFruit();
        }

        if (!isDragging)
            LimitFallSpeed();

        if (CanDie && isTouchingDeathZone && gameOverRoutine == null)
            gameOverRoutine = StartCoroutine(GameOverSequence());
    }

    private bool CanReleaseAtPointer()
    {
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            return false;

        Vector2 worldPoint = mainCamera.ScreenToWorldPoint(Input.mousePosition);
        RaycastHit2D hit = Physics2D.Raycast(worldPoint, Vector2.zero);
        return hit.collider != null && hit.collider.CompareTag("TagDropZone");
    }

    private void MoveWithPointer()
    {
        Vector3 pointer = Input.mousePosition;
        if (pointer.y >= Screen.height * (1f - TopScreenFraction))
            return;

        Vector3 worldPosition = mainCamera.ScreenToWorldPoint(pointer);
        Vector3 target = new Vector3(worldPosition.x, fixedY, 0f);
        transform.position = Vector3.Lerp(transform.position, target, moveSpeed * Time.deltaTime);
    }

    private void ReleaseFruit()
    {
        isDragging = false;
        rb.gravityScale = 1f;

        if (AudioManager.instance != null)
            AudioManager.instance.PlayPopSound();

        StartCoroutine(EnableDeathDetection());

        if (spawner != null)
            spawner.SpawnFruit();
    }

    private void LimitFallSpeed()
    {
        if (rb.velocity.y < maxFallSpeed)
            rb.velocity = new Vector2(rb.velocity.x, maxFallSpeed);
    }

    private IEnumerator EnableDeathDetection()
    {
        yield return new WaitForSeconds(DeathGracePeriod);
        CanDie = true;
    }

    private IEnumerator GameOverSequence()
    {
        yield return new WaitForSeconds(DeathZoneDelay);

        float elapsed = 0f;
        while (elapsed < BlinkDuration)
        {
            fruitSprite.color = Color.red;
            yield return new WaitForSeconds(BlinkInterval);
            fruitSprite.color = originalColor;
            yield return new WaitForSeconds(BlinkInterval);
            elapsed += BlinkInterval * 2f;
        }

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("TagDeathZone"))
            isTouchingDeathZone = true;
        else if (collision.CompareTag("TagDropZone"))
            isInDropZone = true;
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("TagDeathZone"))
        {
            isTouchingDeathZone = false;
            CancelGameOver();
        }
        else if (collision.CompareTag("TagDropZone"))
        {
            isInDropZone = false;
        }
    }

    private void CancelGameOver()
    {
        if (gameOverRoutine == null)
            return;

        StopCoroutine(gameOverRoutine);
        gameOverRoutine = null;
        fruitSprite.color = originalColor;
    }

    public void SetTouchBlocked(bool value)
    {
        isTouchBlocked = value;
    }
}
