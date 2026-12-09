using UnityEngine;

public class CoinHandler : MonoBehaviour
{
    [SerializeField] private ColorPuzzle animatronic;

    //void Start(){}
    //void Update(){}

    private void OnTriggerEnter(Collider collision)
    {
        if (collision.gameObject.tag == "Coin")
        {
            animatronic.StartCoroutine(animatronic.Begin());
            Destroy(collision.gameObject);
        }
    }
}