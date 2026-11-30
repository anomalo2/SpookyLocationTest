using UnityEngine;

public enum pieceTag
{
    Lobby,
    Aquarium,
    Greenhouse
}

public class BoardPieceHandler : MonoBehaviour
{
    [SerializeField] public GameObject BoardPiecePrefab;
    [SerializeField] private pieceTag selectedTag;

    //void Start() {}
    //void Awake() {}
    //void Update(){}

    private void OnTriggerEnter(Collider collision)
    {
        if (collision.gameObject.tag == selectedTag.ToString())
        {
            Destroy(collision.gameObject);
            Instantiate(BoardPiecePrefab, transform.position, transform.rotation);
        }
    }
}
