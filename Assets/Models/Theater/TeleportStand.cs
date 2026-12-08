using UnityEngine;

public class TeleportStand : MonoBehaviour
{

    public Material touching;
    private Material starting;
    private Renderer render;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        render = GetComponent<Renderer>();
        starting = render.material;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            render.material = touching;
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            render.material = starting;
        }
    }
}
