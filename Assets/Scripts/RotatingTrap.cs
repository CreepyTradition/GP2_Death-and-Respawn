using UnityEngine;

public class RotateTrap : MonoBehaviour
{
    public Vector3 rotationSpeed = new Vector3(0f, 100f, 0f);

    void FixedUpdate()
    {
        transform.Rotate(rotationSpeed * Time.fixedDeltaTime);
    }
}