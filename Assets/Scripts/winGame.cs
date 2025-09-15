
using UnityEngine.SceneManagement;
using UnityEngine;

public class winGame : MonoBehaviour
{

    public GameObject menuJuegoGanado;

    private bool jugadorGano = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
  

    // Update is called once per frame
    void Update()
    {
        
    }

    public void JuegoGanado() // Nuevo método para cuando el jugador gana
    {
        jugadorGano = true;
        menuJuegoGanado.SetActive(true);
        Time.timeScale = 0; // Detiene el tiempo cuando el jugador gana
    }
}
