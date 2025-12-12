using UnityEngine;
using TMPro;
using UnityEngine.Events;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Enemy Tracking")]
    [SerializeField] private int maxEnemiesInScene = 10;
    [SerializeField] private int totalEnemiesToDefeat = 50;

    [Header("UI")]
    [SerializeField] private TextMeshProUGUI text;
    [SerializeField] private UnityEvent winEvent;
    
    private int currentEnemyCount = 0;
    private int enemiesDefeated = 0;
    private int enemiesSpawned = 0;

    public int CurrentEnemyCount => currentEnemyCount;
    public int MaxEnemies => maxEnemiesInScene;
    public bool CanSpawnEnemy => currentEnemyCount < maxEnemiesInScene && enemiesDefeated < totalEnemiesToDefeat;
    public bool LevelComplete => enemiesDefeated >= totalEnemiesToDefeat;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        text.text = $"{enemiesDefeated}/{totalEnemiesToDefeat}";
    }

    public void RegisterEnemySpawned()
    {
        enemiesSpawned++;
        currentEnemyCount++;
    }

    public void UnregisterEnemyActive()
    {
        currentEnemyCount--;
        if (currentEnemyCount < 0) currentEnemyCount = 0;
    }

    public void RegisterEnemyDefeated()
    {
        if(enemiesDefeated >= totalEnemiesToDefeat) return;
        
        enemiesDefeated++;
        text.text = $"{enemiesDefeated}/{totalEnemiesToDefeat}";

        if (LevelComplete)
        {
            winEvent.Invoke();
        }
    }
}