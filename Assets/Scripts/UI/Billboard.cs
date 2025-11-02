using UnityEngine;

public class Billboard : MonoBehaviour
{
    public Transform target;   // 플레이어
    public Vector3 offset = new Vector3(0, 1.5f, 0);

    void LateUpdate()
    {
        if (target == null) return;

        // 위치만 따라가고 회전은 항상 0으로 고정
        transform.position = target.position + offset;
        transform.rotation = Quaternion.identity;
    }
}
