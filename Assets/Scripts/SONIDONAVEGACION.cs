
using UnityEngine;
using UnityEngine.EventSystems;
using System.Collections;

public class SONIDONAVEGACION : MonoBehaviour
{
    public AudioSource audioSource;
    public AudioClip hoverSound;

    private GameObject ultimoSeleccionado;
    private bool sonidoActivado = false;

    void Start()
    {
        StartCoroutine(EsperarLogo());
    }

    IEnumerator EsperarLogo()
    {
        yield return new WaitForSeconds(4.59f);
        sonidoActivado = true;

        // Evita que suene al seleccionar el primer botón.
        if (EventSystem.current != null)
        {
            ultimoSeleccionado =
                EventSystem.current.currentSelectedGameObject;
        }
    }

    void Update()
    {
        if (!sonidoActivado || EventSystem.current == null)
            return;

        GameObject seleccionado =
            EventSystem.current.currentSelectedGameObject;

        if (seleccionado != null &&
            seleccionado != ultimoSeleccionado)
        {
            audioSource.PlayOneShot(hoverSound);
        }

        ultimoSeleccionado = seleccionado;
    }
}
