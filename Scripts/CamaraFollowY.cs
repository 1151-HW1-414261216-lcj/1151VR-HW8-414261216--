using UnityEngine;

public class CameraFollowY : MonoBehaviour
{
    public Transform target;

    void LateUpdate()
    {
        if (target == null) return;
        transform.position = new Vector3(transform.position.x, target.position.y, transform.position.z);
    }
}