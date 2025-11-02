using UnityEngine;

public class Player : MonoBehaviour
{
    public Rigidbody rb;
    public Transform cameraPosition;
    public void Update()
    {
        if(Input.GetKey(KeyCode.UpArrow) || Input.GetKey(KeyCode.W)) rb.AddForce(cameraPosition.forward * 2f);
        if(Input.GetKey(KeyCode.DownArrow) || Input.GetKey(KeyCode.S)) rb.AddForce(-cameraPosition.forward * 2f);
        if(Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A)) rb.AddForce(-cameraPosition.right * 2f);
        if(Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D)) rb.AddForce(cameraPosition.right * 2f);
    }
}
