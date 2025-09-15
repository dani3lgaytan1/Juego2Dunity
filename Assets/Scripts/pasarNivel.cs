using UnityEngine;
using UnityEngine.SceneManagement;


public class pasarNivel : MonoBehaviour
{
   
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player")) {
           // print("jjufado");
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);

        }

    }

    
}
