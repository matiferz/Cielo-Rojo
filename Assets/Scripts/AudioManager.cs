using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [SerializeField] private AudioSource musica;
    [SerializeField] private AudioSource efectos;

    [SerializeField] private AudioClip clipDisparo;
    [SerializeField] private AudioClip clipDanio;
    [SerializeField] private AudioClip clipMusica;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        musica.clip = clipMusica;
        musica.loop = true;
        musica.Play();
    }

    public void ReproducirDisparo()
    {
        efectos.PlayOneShot(clipDisparo);
    }

    public void ReproducirDanio()
    {
        efectos.PlayOneShot(clipDanio);
    }
}