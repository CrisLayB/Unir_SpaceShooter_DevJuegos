using System.Collections;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public enum SpawnMode
    {
        Line,
        Points,
    }

    public enum SpawnDirection
    {
        Right,
        Left,
        Down
    }

    [Header("Spawn Settings")]
    [SerializeField] private SpawnMode spawnMode;
    [SerializeField] private SpawnDirection spawnDirection;
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private float spawnInterval = 0.5f;
    [SerializeField] private bool continuousSpawn = true; // Spawn continuo hasta completar el nivel

    [Header("Line Spawn Settings")]
    [SerializeField] private Transform spawnLineTop;
    [SerializeField] private Transform spawnLineBottom;
    
    [Header("Points Spawn Settings")]
    [SerializeField] private Transform[] spawnPoints;

    [Header("Screen Limits (Camera-based)")]
    [SerializeField] private Camera mainCamera;
    private Vector2 screenMin;
    private Vector2 screenMax;
    
    private bool isSpawning = false;
        
    void Start()
    {
        if (mainCamera == null)
            mainCamera = Camera.main;

        CalculateScreenBounds();
        StartSpawning();
    }

    private void CalculateScreenBounds()
    {
        screenMin = mainCamera.ViewportToWorldPoint(new Vector3(0, 0, 0));
        screenMax = mainCamera.ViewportToWorldPoint(new Vector3(1, 1, 0));
    }

    public void StartSpawning()
    {
        if (isSpawning) return;
        
        isSpawning = true;
        
        switch (spawnMode)
        {
            case SpawnMode.Line:
                StartCoroutine(ContinuousLineSpawning());
                break;
            case SpawnMode.Points:
                StartCoroutine(ContinuousPointsSpawning());
                break;
        }
    }

    public void StopSpawning()
    {
        isSpawning = false;
        StopAllCoroutines();
    }

    private IEnumerator ContinuousLineSpawning()
    {
        Vector3 lineTop = spawnLineTop.position;
        Vector3 lineBottom = spawnLineBottom.position;

        while (isSpawning)
        {
            if (GameManager.Instance != null)
            {
                // Solo parar si completamos el nivel (todos derrotados)
                if (GameManager.Instance.LevelComplete)
                {
                    Debug.Log("Level complete! Stopping spawner.");
                    isSpawning = false;
                    break;
                }

                // Si no podemos spawnear (limite activo alcanzado), esperamos
                if (!GameManager.Instance.CanSpawnEnemy)
                {
                    yield return new WaitForSeconds(0.1f);
                    continue;
                }
            }

            float t = Random.Range(0f, 1f);
            Vector3 startPosition = Vector3.Lerp(lineTop, lineBottom, t);

            SpawnEnemy(startPosition);
            yield return new WaitForSeconds(spawnInterval);
        }
    }

    private IEnumerator ContinuousPointsSpawning()
    {
        while (isSpawning)
        {
            if (GameManager.Instance != null)
            {
                // Solo parar si completamos el nivel (todos derrotados)
                if (GameManager.Instance.LevelComplete)
                {
                    Debug.Log("Level complete! Stopping spawner.");
                    isSpawning = false;
                    break;
                }

                // Si no podemos spawnear (limite activo alcanzado), esperamos
                if (!GameManager.Instance.CanSpawnEnemy)
                {
                    yield return new WaitForSeconds(0.1f);
                    continue;
                }
            }

            int j = Random.Range(0, spawnPoints.Length);
            SpawnEnemy(spawnPoints[j].position);
            yield return new WaitForSeconds(spawnInterval);
        }
    }

    private void SpawnEnemy(Vector3 position)
    {
        GameObject enemy = Instantiate(enemyPrefab, position, Quaternion.identity);
        Enemy enemyScript = enemy.GetComponent<Enemy>();
        
        if (enemyScript != null)
        {
            enemyScript.Initialize(spawnDirection, screenMin, screenMax);
        }
        else
        {
            Debug.LogError("Enemy prefab doesn't have Enemy component!");
        }
    }
}