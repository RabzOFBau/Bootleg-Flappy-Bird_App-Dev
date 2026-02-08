using UnityEngine;

public class BirdPlayer : MonoBehaviour
{
    [Header("Movement")]
    public float strength = 5f;
    public float gravity = -6f;

    [Header("Rotation")]
    [SerializeField] private float rotationSpeed = 10f;
    [SerializeField] private float maxUpRotation = 35f;
    [SerializeField] private float maxDownRotation = -90f;

    [Header("Animation")]
    public Sprite[] sprites;
    private int spriteIndex;

    private SpriteRenderer spriteRenderer;
    private Vector3 direction;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Start()
    {
        InvokeRepeating(nameof(AnimateSprite), 0.15f, 0.15f);
    }

    private void OnEnable()
    {
        Vector3 position = transform.position;
        position.y = 0f;
        transform.position = position;

        direction = Vector3.zero;
        transform.rotation = Quaternion.identity;
    }

    private void Update()
    {
        // INPUT (Keyboard, Mouse, Touch)
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0))
        {
            Flap();
        }

        if (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began)
        {
            Flap();
        }

        // GRAVITY
        direction.y += gravity * Time.deltaTime;
        transform.position += direction * Time.deltaTime;

        // ROTATION (Flappy-style)
        float targetAngle = Mathf.Clamp(
            direction.y * rotationSpeed,
            maxDownRotation,
            maxUpRotation
        );

        Quaternion targetRotation = Quaternion.Euler(0, 0, targetAngle);
        transform.rotation = Quaternion.Lerp(
            transform.rotation,
            targetRotation,
            Time.deltaTime * 10f
        );
    }

    private void Flap()
    {
        direction.y = strength;
    }

    private void AnimateSprite()
    {
        spriteIndex++;

        if (spriteIndex >= sprites.Length)
            spriteIndex = 0;

        spriteRenderer.sprite = sprites[spriteIndex];
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Obstacle"))
        {
            FindObjectOfType<GameManager>().GameOver();
        }
        else if (other.CompareTag("Scoring"))
        {
            FindObjectOfType<GameManager>().IncreaseScore();
        }
    }
}
