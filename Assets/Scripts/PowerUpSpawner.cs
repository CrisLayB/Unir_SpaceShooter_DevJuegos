using System.Collections;
using UnityEngine;

public class PowerUpSpawner : MonoBehaviour
{
    [Header("Spawn Settings")]
    [SerializeField] private GameObject powerUpPrefab;
    [SerializeField] private float spawnInterval = 10f;
    [SerializeField] private int maxPowerUpsInScene = 2;

    [Header("Spawn Area")]
    [SerializeField] private Camera mainCamera;
    [SerializeField] private float spawnMarginX = 0.1f;
    
    private Vector2 screenMin;
    private Vector2 screenMax;
    private int currentPowerUpCount = 0;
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
        StartCoroutine(SpawnRoutine());
    }

    public void StopSpawning()
    {
        isSpawning = false;
        StopAllCoroutines();
    }

    private IEnumerator SpawnRoutine()
    {
        while (isSpawning)
        {
            yield return new WaitForSeconds(spawnInterval);

            if (currentPowerUpCount < maxPowerUpsInScene)
            {
                SpawnPowerUp();
            }
        }
    }

    private void SpawnPowerUp()
    {
        float minX = screenMin.x + (screenMax.x - screenMin.x) * spawnMarginX;
        float maxX = screenMax.x - (screenMax.x - screenMin.x) * spawnMarginX;
        float randomX = Random.Range(minX, maxX);

        Vector3 spawnPosition = new Vector3(randomX, screenMax.y + 1f, 0);

        GameObject powerUp = Instantiate(powerUpPrefab, spawnPosition, Quaternion.identity);
        
        PowerUp powerUpScript = powerUp.GetComponent<PowerUp>();
        if (powerUpScript != null)
        {
            powerUpScript.RegisterSpawner(this);
            currentPowerUpCount++;
            Debug.Log($"PowerUp spawned. Active: {currentPowerUpCount}/{maxPowerUpsInScene}");
        }
    }

    public void UnregisterPowerUp()
    {
        currentPowerUpCount--;
        if (currentPowerUpCount < 0) currentPowerUpCount = 0;
        Debug.Log($"PowerUp destroyed. Active: {currentPowerUpCount}/{maxPowerUpsInScene}");
    }
}