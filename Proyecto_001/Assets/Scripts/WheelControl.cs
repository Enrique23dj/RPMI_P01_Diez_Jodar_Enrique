using UnityEngine;

public class WheelControl : MonoBehaviour
{
    public float wheelSpeed;
    public Transform car;
    

    
    void Update()

    {
        if (Input.GetKey(KeyCode.W))
        {
            transform.Rotate(wheelSpeed, 0, 0);
        }

        if (Input.GetKey(KeyCode.S))
        {
            transform.Rotate(-wheelSpeed, 0, 0);
        }
    }
}
