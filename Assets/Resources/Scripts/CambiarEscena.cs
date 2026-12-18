using UnityEngine;
using UnityEngine.SceneManagement;

public class CambiarEscena : MonoBehaviour
{
    //Función para ir a la escena de gameplay
    public void IrGameplay()
    {
        SceneManager.LoadScene("Gameplay");
    }
    public void VolverAlMenu()
    {
        SceneManager.LoadScene("Menu");
    }

    public void ReiniciarEscena()
    {



        SceneManager.LoadScene("Gameplay");
    }
}    
