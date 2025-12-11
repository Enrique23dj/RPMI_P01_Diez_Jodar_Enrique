using UnityEngine;

public class ConeController : MonoBehaviour
{
    private void OnCollisionEnter(Collision collision)
    {
        print("Choque");
        if (collision.gameObject.CompareTag("Player")) 
        {
            Destroy(gameObject);
        }
    }
}
