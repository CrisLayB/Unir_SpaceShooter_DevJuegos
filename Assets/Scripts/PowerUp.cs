using UnityEngine;

public enum PowerUpType
{
    TripleShot,
    Speed,
    Shield
}

[RequireComponent(typeof(SpriteRenderer))]
public class PowerUp : MonoBehaviour
{
    [SerializeField] private float speed = 3.0f;
    [SerializeField] private Sprite[] powerUpSprites;
    private PowerUpType _powerUpType;
    private SpriteRenderer _spriteRenderer;
    private PowerUpSpawner _spawner;
    private bool isRegistered = false;

    [Header("Screen Limits")]
    [SerializeField] private Camera mainCamera;
    private float screenBottomY;

    public PowerUpType PowerUpType => _powerUpType;
    
    void Start()
    {
        if (powerUpSprites.Length == 0)
        {
            Debug.LogError("PowerUp sprites not assigned.");
            return;
        }

        if (powerUpSprites.Length != System.Enum.GetNames(typeof(PowerUpType)).Length)
        {
            Debug.LogError("PowerUp sprites array length does not match PowerUpType enum length.");
            return;
        }

        _spriteRenderer = GetComponent<SpriteRenderer>();

        _powerUpType = (PowerUpType)Random.Range(0, powerUpSprites.Length);
        _spriteRenderer.sprite = powerUpSprites[(int)_powerUpType];

        if (mainCamera == null)
            mainCamera = Camera.main;

        screenBottomY = mainCamera.ViewportToWorldPoint(new Vector3(0, 0, 0)).y;
    }

    void Update()
    {
        transform.Translate(Vector3.down * speed * Time.deltaTime);

        if (transform.position.y < screenBottomY - 1f)
        {
            DestroyPowerUp();
        }
    }

    public void RegisterSpawner(PowerUpSpawner spawner)
    {
        _spawner = spawner;
        isRegistered = true;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            DestroyPowerUp();
        }
    }

    private void DestroyPowerUp()
    {
        if (_spawner != null && isRegistered)
        {
            _spawner.UnregisterPowerUp();
            isRegistered = false;
        }
        Destroy(gameObject);
    }

    private void OnDestroy()
    {
        if (_spawner != null && isRegistered)
        {
            _spawner.UnregisterPowerUp();
            isRegistered = false;
        }
    }
}