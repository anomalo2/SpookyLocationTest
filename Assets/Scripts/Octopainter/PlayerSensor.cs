using UnityEngine;

public class PlayerSensor : MonoBehaviour
{
    [SerializeField] public AudioClip pharse;
    [SerializeField] private OctoPuzzle animatronic;

    private AudioSource audioSource;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        if ((animatronic.start == true) && (audioSource.isPlaying == true)) { audioSource.Stop(); }
    }

    private void OnTriggerEnter(Collider collision)
    {
        if ((collision.gameObject.tag == "Player") && (animatronic.start == false))
        {
            audioSource.PlayOneShot(pharse);
        }
    }
}
