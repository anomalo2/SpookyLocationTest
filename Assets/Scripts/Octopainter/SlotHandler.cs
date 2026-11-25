using UnityEngine;

public class SlotHandler : MonoBehaviour
{
    [SerializeField] private OctoPuzzle animatronic;

    //void Start(){}
    //void Update(){}

    private void OnTriggerEnter(Collider collision)
    {
        if (collision.gameObject.tag == "Coin")
        {
            animatronic.StartCoroutine(animatronic.Begin());
            Destroy(collision);
        }
    }
}
