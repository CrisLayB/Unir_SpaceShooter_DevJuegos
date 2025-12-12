using Unity.VisualScripting;
using UnityEngine;

public class ShootingSystem : MonoBehaviour
{
    [Header("Projectile Prefabs")]
    [SerializeField] private GameObject projectileNormalPrefab; 
    [SerializeField] private GameObject projectileTriplePrefab;
    [SerializeField] private GameObject projectileBombPrefab;
    
    [Header("Shooting Parameters")]
    [SerializeField] private float tripleSpreadAngle = 15f;
    
    // Dirección base (arriba para player, abajo para enemy)
    private Vector2 shootDirection;

    void Start()
    {
        shootDirection = gameObject.CompareTag("Player") ? Vector2.up : Vector2.down;

        if(projectileNormalPrefab == null)
        {
            Debug.LogError("ShootingSystem.cs Error: projectileNormalPrefab is not assigned");
        }
    }

    public void Shoot(ShotType type)
    {
        switch (type)
        {
            case ShotType.Normal:
                ShootNormal();
                break;
            case ShotType.Triple:
                ShootTriple();
                break;
            case ShotType.Bomb:
                ShootBomb();
                break;
        }
    }

    private void ShootNormal()
    {
        SpawnProjectile(transform.position, shootDirection, projectileNormalPrefab);
    }

    private void ShootTriple()
    {
        // Centro
        SpawnProjectile(transform.position, shootDirection, projectileTriplePrefab);
        
        // Izquierda
        Vector2 leftDir = Quaternion.Euler(0, 0, tripleSpreadAngle) * shootDirection;
        SpawnProjectile(transform.position, leftDir, projectileTriplePrefab);
        
        // Derecha
        Vector2 rightDir = Quaternion.Euler(0, 0, -tripleSpreadAngle) * shootDirection;
        SpawnProjectile(transform.position, rightDir, projectileTriplePrefab);
    }

    private void ShootBomb()
    {
        // TODO: Pendiente de crear el comportamiento de la bomba a la hora de explotar
        SpawnProjectile(transform.position, shootDirection, projectileBombPrefab);
    }

    private void SpawnProjectile(Vector3 position, Vector2 direction, GameObject projectilePrefab = null)
    {
        GameObject projToShow = projectilePrefab ?? projectileNormalPrefab;
        GameObject proj = Instantiate(projToShow, position, Quaternion.identity);
        
        // Rotar el sprite según la dirección
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90f;
        proj.transform.rotation = Quaternion.Euler(0, 0, angle);
        
        proj.GetComponent<Projectile>().Initialize(direction);
    }
}
