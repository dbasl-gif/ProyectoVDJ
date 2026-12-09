using UnityEngine;
using System.Collections;

public class MusicaMenu : MonoBehaviour
{
    public AudioSource audioSource;
    public float tiempoEspera = 4.59f;

    void Start()
    {
        StartCoroutine(EsperarYReproducir());
    }

    IEnumerator EsperarYReproducir()
    {
        yield return new WaitForSeconds(tiempoEspera);

        if (audioSource != null)
        {
            audioSource.Play();
        }
    }
}