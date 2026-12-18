using UnityEngine;

public class ModoManual : MonoBehaviour
{
    public ModoAuto auto;   // arrastra aquí el objeto con ModoAuto

    // Botón "Modo Manual"
    public void ActivarManual()
    {
        auto.DetenerAutomatico();
    }

    // Botón "Cambiar luz"
    public void CambiarLuzManual()
    {
        if (auto.EstaEnAutomatico()) return;   // en automático no hace nada
        if (auto.EstaEnAutomatico()) return;   // en automático no hace nada

        int siguiente = (auto.indice + 1) % 3;
        if (siguiente == 0) auto.CambiarRojo();
        else if (siguiente == 1) auto.CambiarAmarillo();
        else auto.CambiarVerde();
    }
}