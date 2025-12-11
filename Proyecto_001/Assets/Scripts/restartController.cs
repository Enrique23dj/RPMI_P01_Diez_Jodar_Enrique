using UnityEngine;
using UnityEngine.SceneManagement;

public class restartController : MonoBehaviour
{
   

  
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            SceneManager.LoadScene("0");
        }
    }
}
