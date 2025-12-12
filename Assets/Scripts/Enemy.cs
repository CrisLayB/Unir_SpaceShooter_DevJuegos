using System.Collections;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] protected float speed = 1f;

    [Header("Shooting")]
    protected ShootingSystem shooter;

    [Header("Sounds")]
    [SerializeField] private AudioSource shootAudioSource;

    [Header("Explosion")]
    [SerializeField] private GameObject explosionPrefab;

    protected Vector3 moveDirection;
    protected Vector2 screenMin;
    protected Vector2 screenMax;
    protected float destroyOffset = 2f;
    protected bool initialized = false;
    private bool isRegistered = false;

    protected virtual void Start()
    {
        shooter = GetComponent<ShootingSystem>();

        if (shooter == null)
        {
            Debug.LogWarning($"{gameObject.name}: ShootingSystem component not found");
        }

        StartCoroutine(ShootingRoutine());
    }

    public virtual void Initialize(EnemySpawner.SpawnDirection direction, Vector2 screenMin, Vector2 screenMax)
    {
        this.screenMin = screenMin;
        this.screenMax = screenMax;
        this.initialized = true;

        if (GameManager.Instance != null && !isRegistered)
        {
            GameManager.Instance.RegisterEnemySpawned();
            isRegistered = true;
        }

        switch (direction)
        {
            case EnemySpawner.SpawnDirection.Right:
                moveDirection = Vector3.left;
                break;
            case EnemySpawner.SpawnDirection.Left:
                moveDirection = Vector3.right;
                break;
            case EnemySpawner.SpawnDirection.Down:
                moveDirection = Vector3.down;
                break;
        }
    }

    protected virtual void Update()
    {
        if (!initialized) return;

        Move();
        CheckOutOfBounds();
    }

    protected virtual void Move()
    {
        transform.Translate(moveDirection * speed * Time.deltaTime);
    }

    protected virtual void CheckOutOfBounds()
    {
        if (transform.position.x < screenMin.x - destroyOffset ||
            transform.position.x > screenMax.x + destroyOffset ||
            transform.position.y < screenMin.y - destroyOffset ||
            transform.position.y > screenMax.y + destroyOffset)
        {
            DestroyEnemyWithoutDefeat();
        }
    }

    protected virtual IEnumerator ShootingRoutine()
    {
        while (true)
        {
            float waitTime = Random.Range(1.5f, 3.0f);
            if (shooter != null)
            {
                shooter.Shoot(ShotType.Normal);
                shootAudioSource?.Play();
            }
            yield return new WaitForSeconds(waitTime);
        }
    }

    protected virtual void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("PlayerShot"))
        {
            DestroyEnemyByPlayer();
        }
    }

    // Destruido por el jugador - CUENTA como derrota
    private void DestroyEnemyByPlayer()
    {
        if (GameManager.Instance != null && isRegistered)
        {
            GameManager.Instance.UnregisterEnemyActive();
            GameManager.Instance.RegisterEnemyDefeated();
            isRegistered = false;
        }

        Instantiate(explosionPrefab, transform.position, Quaternion.identity);
        Destroy(gameObject);
    }

    // Destruido por salir de pantalla u otros - NO cuenta como derrota
    private void DestroyEnemyWithoutDefeat()
    {
        if (GameManager.Instance != null && isRegistered)
        {
            GameManager.Instance.UnregisterEnemyActive();
            isRegistered = false;
        }

        Destroy(gameObject);
    }

    private void OnDestroy()
    {
        if (GameManager.Instance != null && isRegistered)
        {
            GameManager.Instance.UnregisterEnemyActive();
            isRegistered = false;
        }
    }
}