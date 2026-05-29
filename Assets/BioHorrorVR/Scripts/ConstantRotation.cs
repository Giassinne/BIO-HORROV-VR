using UnityEngine;

public class ConstantRotation : MonoBehaviour
{
    public Vector3 rotationSpeed = new Vector3(0, 0, 100f);

    void Update()
    {
        transform.Rotate(rotationSpeed * Time.deltaTime);
    }
}
