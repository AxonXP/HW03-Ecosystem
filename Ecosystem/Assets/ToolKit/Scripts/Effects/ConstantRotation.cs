using UnityEngine;

public class ConstantRotation : MonoBehaviour
{
    [SerializeField] Vector3 rotation;

    // Update is called once per frame
    void Update()
    {
        transform.eulerAngles = rotation;
    }
}
