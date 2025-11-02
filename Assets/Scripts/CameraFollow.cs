using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform ballPosition;

    public void Update()
    {
        transform.position = new Vector3(ballPosition.position.x + 2.5f, ballPosition.position.y + 5f, ballPosition.position.z - 5f);
    }
}
