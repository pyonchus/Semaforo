using UnityEngine;
using System.Collections;

public class ModoAuto : MonoBehaviour
{
    public GameObject[] BloquesColores;
    private Coroutine rutina;
    public int indice = 0;   // 0 rojo, 1 amarillo, 2 verde

    public bool EstaEnAutomatico()
    {
        return rutina != null;
    }

    private IEnumerator FuncionAutomatico()
    {
        while (true)
        {
            CambiarRojo();
            yield return new WaitForSeconds(2.5f);
            CambiarAmarillo();
            yield return new WaitForSeconds(2.5f);
            CambiarVerde();
            yield return new WaitForSeconds(2.5f);
        }
    }

    public void IniciarAutomatico()
    {
        if (rutina == null)
        {
            rutina = StartCoroutine(FuncionAutomatico());
        }
    }

    public void DetenerAutomatico()
    {
        if (rutina != null)
        {
            StopCoroutine(rutina);
            rutina = null;
        }
    }

    public void CambiarRojo()
    {
        indice = 0;
        BloquesColores[0].SetActive(true);
        BloquesColores[1].SetActive(false);
        BloquesColores[2].SetActive(false);
    }
    public void CambiarAmarillo()
    {
        indice = 1;
        BloquesColores[0].SetActive(false);
        BloquesColores[1].SetActive(true);
        BloquesColores[2].SetActive(false);
    }
    public void CambiarVerde()
    {
        indice = 2;
        BloquesColores[0].SetActive(false);
        BloquesColores[1].SetActive(false);
        BloquesColores[2].SetActive(true);
    }
}
