using UnityEngine;

public class Projectile : MonoBehaviour
{
    [SerializeField] private float speed = 1.5f;
    private Vector2 direction;

    public void Initialize(Vector2 dir)
    {
        direction = dir.normalized;
    }

    void Update()
    {
        transform.Translate(direction * Time.deltaTime * speed);
    }
}
