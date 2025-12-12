using UnityEngine;

public class RotateItem : MonoBehaviour
{
    [SerializeField] private float _speedRotation = -0.5f;

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(0, 0, Mathf.Sin(90) + _speedRotation);
    }
}
