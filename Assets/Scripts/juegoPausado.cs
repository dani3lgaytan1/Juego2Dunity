using UnityEngine;
using UnityEngine.SceneManagement;
public class juegoPausado : MonoBehaviour
{

    public GameObject menuPausa;
    public GameObject menuGameOver;
    public GameObject menuJuegoGanado;
    public bool juegoPausadov = false;
    private bool jugadorPerdio = false; // Controla si el jugador ha perdido
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Escape)) {

            if(juegoPausadov)
            {
                Reanudar();

            }
            else
            {
                Pausar();
            }
        
    }

    }

    public void IniciarJuego()
    {
        Time.timeScale = 1; // Asegura que el tiempo no esté pausado al iniciar
        SceneManager.LoadScene("SampleScene"); // Cambia por el nombre de tu escena
    }
    public void Reanudar()
    {
        menuPausa.SetActive(false);
        Time.timeScale = 1;
        juegoPausadov = false;
    }

    public void Pausar()
    {
        menuPausa.SetActive(true);
        Time.timeScale = 0;
        juegoPausadov = true;

    }

    public void GameOver()
    {
        jugadorPerdio = true;
        menuGameOver.SetActive(true);
        Time.timeScale = 0; // Detiene el tiempo cuando el jugador pierde
    }

    public void ReiniciarJuego()
    {
        menuGameOver.SetActive(false);
        Time.timeScale = 1f; // Restablece el tiempo antes de reiniciar
        SceneManager.LoadScene(SceneManager.GetActiveScene().name); // Reinicia el nivel actual
    }

    public void VolverAlMenu()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene("MenuPrincipal"); // Carga la escena del menú principal (debes configurarla en el editor)
    }
    public void JuegoGanado() // Nuevo método para cuando el jugador gana
    {
        menuJuegoGanado.SetActive(true);
        Time.timeScale = 0; // Detiene el tiempo cuando el jugador gana
    }


}
