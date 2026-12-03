
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using System.Collections;

public class LanguageSelector : MonoBehaviour
{
    public string[] Idiomas = { "Español", "English" };
    public string[] CodigosIdioma = { "es", "en" };

    public Text Valores;
    public int Indice = 0;

    IEnumerator Start()
    {
        yield return LocalizationSettings.InitializationOperation;

        // Detectar el idioma actual
        string codigoActual = LocalizationSettings.SelectedLocale.Identifier.Code;

        for (int i = 0; i < CodigosIdioma.Length; i++)
        {
            if (CodigosIdioma[i] == codigoActual)
            {
                Indice = i;
                break;
            }
        }

        ActualizarIdioma();
    }

    public void sumarvalor()
    {
        if (Indice + 1 < Idiomas.Length)
        {
            Indice++;
            ActualizarIdioma();
        }
    }

    public void restarvalor()
    {
        if (Indice > 0)
        {
            Indice--;
            ActualizarIdioma();
        }
    }

    void ActualizarIdioma()
    {
        Valores.text = Idiomas[Indice];

        string codigo = CodigosIdioma[Indice];

        foreach (Locale locale in LocalizationSettings.AvailableLocales.Locales)
        {
            if (locale.Identifier.Code == codigo)
            {
                LocalizationSettings.SelectedLocale = locale;
                break;
            }
        }
    }
}
