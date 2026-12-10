
using UnityEngine;
using UnityEngine.SceneManagement;

public class MusicaMenu : MonoBehaviour
{
    private static MusicaMenu instancia;
    private AudioSource audioSource;

    private void Awake()
    {
        if (instancia != null && instancia != this)
        {
            Destroy(gameObject);
            return;
        }

        instancia = this;

        DontDestroyOnLoad(gameObject);

        audioSource = GetComponent<AudioSource>();

        SceneManager.sceneLoaded += CambiarMusica;
    }

    private void CambiarMusica(Scene escena, LoadSceneMode modo)
    {
        if (escena.name == "Instrucciones" ||
            escena.name == "NivelPrincipal")
        {
            Destroy(gameObject);
            return;
        }

        if (!audioSource.isPlaying)
            audioSource.Play();
    }

    private void OnDestroy()
    {
        if (instancia == this)
        {
            SceneManager.sceneLoaded -= CambiarMusica;
            instancia = null;
        }
    }
}
