using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class PlayerSpaceShip : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float maxSpeed = 100f;
    [SerializeField] private float acceleration = 300f;

    // Shooting
    private ShootingSystem _shooter;
    private ShotType _currentShotType = ShotType.Normal;    

    [Header("Shield")]
    [SerializeField] private GameObject shieldObject;
    const int shieldLifes = 3;
    private int currentShieldLifes = 0;

    [Header("Controls")]
    [SerializeField] private InputActionReference move;
    [SerializeField] private InputActionReference shoot;
    [SerializeField] private InputActionReference pauseAction;

    [Header("Limits/Bounds")]
    [SerializeField] private Transform topLimit;
    [SerializeField] private Transform bottomLimit;
    [SerializeField] private Transform leftLimit;
    [SerializeField] private Transform rightLimit;

    [Header("Player UI")]
    [SerializeField] private Slider lifeSlider;
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private UnityEvent pauseMenuEvent;
    [SerializeField] private UnityEvent gameOverEvent;

    [Header("Sounds")]
    [SerializeField] private AudioSource shootAudioSource;
    [SerializeField] private AudioSource powerUpAudioSource;
    [SerializeField] private AudioSource hitAudioSource;

    [Header("Explosion")]
    [SerializeField] private GameObject explosionPrefab;
    
    private float _life = 100f;

    private void OnEnable()
    {
        move.action.Enable();
        shoot.action.Enable();
        pauseAction.action.Enable();

        move.action.started += OnMove;
        move.action.performed += OnMove;
        move.action.canceled += OnMove;
        
        shoot.action.started += OnShoot;

        pauseAction.action.started += OnStartAction;
    }

    private void Start()
    {
        _shooter = GetComponent<ShootingSystem>();

        if(_shooter == null)
        {
            Debug.LogError("PlayerSpaceShipt.cs Error: ShootingSystem component not found");
        }

        if(shieldObject == null)
        {
            Debug.LogWarning("PlayerSpaceShip.cs Warning: Shield GameObject not assigned");
        }
    }

    Vector2 currentVelocity = Vector2.zero;
    const float rawMoveThresholdForBraking = 0.1f; // Muy de clean code

    void Update()
    {
        PlayerMovement();
    }

    private void PlayerMovement()
    {
        if(rawMove.magnitude < rawMoveThresholdForBraking)
        {
            currentVelocity *= 0.1f * Time.deltaTime;
        }   
        
        currentVelocity += rawMove * acceleration * Time.deltaTime; // m/s2 * 2 = m/s
       
        float linearVelocity = currentVelocity.magnitude;
        linearVelocity = Mathf.Clamp(linearVelocity, 0, maxSpeed);
        currentVelocity = currentVelocity.normalized * linearVelocity;
        
        transform.Translate(currentVelocity * Time.deltaTime);

        // Player Limits
        if(transform.position.y >= topLimit.position.y)
        {
            transform.position = new Vector3(transform.position.x, topLimit.position.y, 0);
        }
        else if(transform.position.y <= bottomLimit.position.y)
        {
            transform.position = new Vector3(transform.position.x, bottomLimit.position.y, 0);
        }

        // Player Bounds
        if(transform.position.x >= rightLimit.position.x)
        {
            transform.position = new Vector3(-rightLimit.position.x, transform.position.y, 0);
        }
        else if(transform.position.x <= leftLimit.position.x)
        {
            transform.position = new Vector3(-leftLimit.position.x, transform.position.y, 0);
        }                
    }

    private Vector2 rawMove;
    private void OnMove(InputAction.CallbackContext obj)
    {
        rawMove = obj.ReadValue<Vector2>();
    }

    private void OnShoot(InputAction.CallbackContext obj)
    {
        _shooter.Shoot(_currentShotType);
        shootAudioSource?.Play();
    }

    private void OnStartAction(InputAction.CallbackContext obj)
    {
        if(!gameOverPanel.activeSelf) // Active Pause Panel if game over panel is hidden
        {
            StartCoroutine(WaitForShowPauseMenu());
        }
    }

    private IEnumerator WaitForShowPauseMenu()
    {
        yield return new WaitForSeconds(0.2f);
        pauseMenuEvent.Invoke();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Enemy") || collision.CompareTag("EnemyShot"))
        {
            if(currentShieldLifes > 0)
            {
                currentShieldLifes--;
                if(currentShieldLifes <= 0)
                {
                    shieldObject?.SetActive(false);
                }
                return;
            }
            
            _life -= 10f;
            if(_life <= 0f)
            {
                // Game Over
                Instantiate(explosionPrefab, transform.position, Quaternion.identity);
                gameOverEvent.Invoke();
                Destroy(gameObject);
            }
            hitAudioSource?.Play();
            lifeSlider.value = _life / 100;
        }

        if(collision.CompareTag("PowerUp"))
        {
            PowerUp powerUp = collision.GetComponent<PowerUp>();
            powerUpAudioSource?.Play();
            if(powerUp != null)
            {
                switch(powerUp.PowerUpType)
                {
                    case PowerUpType.TripleShot:
                        StartCoroutine(TripleShotEffect());
                        break;
                    case PowerUpType.Speed:
                        StartCoroutine(SpeedBoostEffect());
                        break;
                    case PowerUpType.Shield:
                        shieldObject?.SetActive(true);
                        currentShieldLifes = shieldLifes;
                        break;
                }
            }
        }
    }

    private IEnumerator TripleShotEffect()
    {
        _currentShotType = ShotType.Triple;
        yield return new WaitForSeconds(5f);
        _currentShotType = ShotType.Normal;
    }

    private IEnumerator SpeedBoostEffect()
    {
        float originalMaxSpeed = maxSpeed;
        maxSpeed *= 1.3f;
        yield return new WaitForSeconds(5f);
        maxSpeed = originalMaxSpeed;
    }

    private void OnDisable()
    {
        move.action.Disable();
        shoot.action.Disable();
        pauseAction.action.Disable();

        move.action.started -= OnMove;
        move.action.performed -= OnMove;
        move.action.canceled -= OnMove;
        
        shoot.action.started -= OnShoot;

        pauseAction.action.started -= OnStartAction;
    }
}
