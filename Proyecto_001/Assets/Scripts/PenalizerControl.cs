using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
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
