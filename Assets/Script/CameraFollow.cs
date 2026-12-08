using UnityEngine;

// Камера за яйцом: плавно (Lerp) едет к точке target + offset и смотрит на яйцо.
// LateUpdate - после того, как яйцо уже сдвинулось в этом кадре, поэтому камера не дрожит.
// Неделя 13: тряска (CameraShake.Offset) прибавляется ПОСЛЕ LookAt, иначе её не видно.
public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public Vector3 offset = new Vector3(0f, 5f, -7f);
    public float smooth = 8f;

    Vector3 basePos;   // НОВОЕ (13): позиция без тряски, за ней плавно едем

    void Start()
    {
        basePos = transform.position;
    }

    void LateUpdate()
    {
        Vector3 want = target.position + offset;
        basePos = Vector3.Lerp(basePos, want, smooth * Time.deltaTime);
        transform.position = basePos;
        transform.LookAt(target.position + Vector3.up);
        transform.position += CameraShake.Offset;   // НОВОЕ (13): тряска после LookAt, иначе её не видно
    }
}
