using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public float followspeed = 2f;
    public Transform target;
    public float yOffset = -4;

    void Update()
    {
        Vector3 newPos = new Vector3(target.position.x, target.position.y + yOffset, -10f);
        transform.position = Vector3.Slerp(transform.position, newPos, followspeed * Time.deltaTime);
    }
}
