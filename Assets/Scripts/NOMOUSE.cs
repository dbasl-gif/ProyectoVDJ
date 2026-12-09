
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class NOMOUSE : MonoBehaviour
{
    [Header("Botones del menú")]
    public Button primerBoton;

    [Header("Confirmación de salida")]
    public Button botonConfirmacion;

    [Header("Ranuras de guardado")]
    public Button primeraRanura;

    void Start()
    {
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        StartCoroutine(SeleccionarMenuAlTerminarLogo());
    }

    IEnumerator SeleccionarMenuAlTerminarLogo()
    {
        yield return new WaitForSeconds(4.59f);
        SeleccionarBoton(primerBoton);
    }

    public void SeleccionarBoton(Button boton)
    {
        if (boton == null || EventSystem.current == null)
            return;

        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(boton.gameObject);
    }

    public void SeleccionarPrimerBoton()
    {
        SeleccionarBoton(primerBoton);
    }

    public void SeleccionarConfirmacion()
    {
        StopAllCoroutines();
        StartCoroutine(SeleccionarDespues(botonConfirmacion));
    }

    public void SeleccionarPrimeraRanura()
    {
        StopAllCoroutines();
        StartCoroutine(SeleccionarDespues(primeraRanura));
    }

    IEnumerator SeleccionarDespues(Button boton)
    {
        yield return null;
        yield return new WaitForEndOfFrame();

        SeleccionarBoton(boton);
    }
}
