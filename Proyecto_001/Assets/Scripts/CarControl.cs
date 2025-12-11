//Librerías que se usan en el script.
using UnityEngine;
using TMPro;
public class CarControl : MonoBehaviour
{ //La llave inicial significa el inicio de la clase CarControl.
    public float speed;
    public float backSpeed;
    public float rightSpeed;
    public float leftSpeed;
    public float turbo;
    public bool movement;
    public int score;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI victoryText;
    public TextMeshProUGUI loseText;
    public GameObject ambulance;
    public GameObject car;
    //Función se ejecuta en el primer frame en el que el script está activo.
    //Esta función solo se ejecuta una vez.
    void Start()
    { //Inicio de la función.
        print("Hola");
        score = 0;
        scoreText.enabled = false;//Esto desactiva componentes de un objeto. scoreText.gameObject.SetActive(false); serviría para desactivar objetos enteros accediendo a ellos desde el componente
        movement = true;
        ambulance.SetActive(true);
        car.SetActive(false);
    } 
    //Fin de la función.

    // Update is called once per frame.
    //Función que se ejecutará en todos los frames en el que el script esté activo.
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            ambulance.SetActive(true);
            car.SetActive(false);
            speed = 20;
        }

        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            ambulance.SetActive(false);
            car.SetActive(true);
            speed = 10;
        }
        
            if (movement) 
        {
            
            //If es una función que solo se ejecuta en determinadas circumstancias. En este caso por ejemplo se activa al pulsar la tecla W.
            if (Input.GetKey(KeyCode.W))
            {
                //A los ordenadores les cuesta mucho más dividir que multiplicar asi que ordenarle multiplicaciones es más óptimo.
                transform.Translate(0, 0, speed * Time.deltaTime, Space.World);
                if (Input.GetKey(KeyCode.D))
                {
                    transform.Translate(rightSpeed * Time.deltaTime, 0, speed * Time.deltaTime, Space.World);
                }
                if (Input.GetKey(KeyCode.A))
                {
                    transform.Translate(-leftSpeed * Time.deltaTime, 0, speed * Time.deltaTime, Space.World);
                }
                if (Input.GetKey(KeyCode.Space))
                {
                    transform.Translate(0, 0, speed * turbo * Time.deltaTime, Space.World);
                }
                

                }
            if (Input.GetKey(KeyCode.S))
            {
                transform.Translate(0, 0, -backSpeed * Time.deltaTime, Space.World);
                if (Input.GetKey(KeyCode.D))
                {
                    transform.Translate(rightSpeed * Time.deltaTime, 0, -backSpeed * Time.deltaTime, Space.World);
                }
                if (Input.GetKey(KeyCode.A))
                {
                    transform.Translate(-leftSpeed * Time.deltaTime, 0, -backSpeed * Time.deltaTime, Space.World);
                }
            }
        }
       
        //print("Adiós");

       
        if(Input.GetKeyDown(KeyCode.Escape))
        {
            Application.Quit();
        }    
    }
    private void OnCollisionEnter(Collision collision)
    {
       
        if (collision.gameObject.CompareTag("Cone"))
        {
            print("SI");
            score = score + 10;
            scoreText.text = score.ToString();
            if (score > 0)
            {
                scoreText.enabled = true;
            }
            else //else se vuelve cierto siempre que lo de arriba sea falso
            {
                scoreText.enabled = false;
            }
                print("Now your score is " + score);
        }
        
        if (collision.gameObject.CompareTag("Penalizer"))
        {
            print("NOOO");
            score = score - 10;
            scoreText.text = score.ToString();
            if (score > 0)
            {
                scoreText.enabled = true;
            }
            else
            {
                scoreText.enabled = false;
            }
            print("Now your score is " + score);


        }
        if (collision.gameObject.CompareTag("Killer"))
        {
            movement = false;
            score = score * 0;
            scoreText.text = score.ToString();
            if (score > 0)
            {
                scoreText.enabled = true;
            }
            else
            {
                scoreText.enabled = false;
            }
            loseText.text = "YOU LOSE";
            print("GAME OVER");


        }
        if (collision.gameObject.CompareTag("Win"))
        {
            Destroy(gameObject);
            print("You win, your final score is " + score);
            victoryText.text = "YOU WIN";

        }
    }
}