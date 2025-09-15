using UnityEngine;
using UnityEngine.UI;
public class barraVida : MonoBehaviour
{

    public Image rellenoBarraVida; 
    private MarkMovement playerController;
    private float vidaMaxima;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerController = GameObject.Find("Player").GetComponent<MarkMovement>();
        vidaMaxima = playerController.Health; 
    }

    // Update is called once per frame
    void Update()
    {

        rellenoBarraVida.fillAmount = playerController.Health / vidaMaxima;
        
    }
}
