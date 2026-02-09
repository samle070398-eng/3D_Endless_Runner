using UnityEngine;

public class CollectableRotate : MonoBehaviour
{
    [SerializeField] private float rotationSpeed = 1f;
    void Update()
    {
        transform.Rotate( 0, 0, rotationSpeed);
    }
}
