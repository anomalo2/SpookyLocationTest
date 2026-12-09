using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{
    public float ceiling;
    public float floor;
    public float width;
    public float speed;
    public bool up;

    // 0 is up/down, 1 is sidetoside, 2 is forward/back
    public int direction;

    private Vector3 start;
    private float angle;
    private int down;
    private float height;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        start = transform.position;
        down = up ? 1 : -1;

        width += Random.Range(-width / 2, width / 2);

        if (direction == 0)
        {
            float ceil = ceiling - transform.position.y;
            float flo = transform.position.y - floor;

            if (ceil < flo)
            {
                height = Random.Range(ceil / 5, ceil / 2);
            }
            else
            {
                height = Random.Range(flo / 5, flo / 2);
            }
        }
        else if (direction == 1)
        {
            float ceil = ceiling - transform.position.z;
            float flo = transform.position.z - floor;

            if (ceil < flo)
            {
                height = Random.Range(ceil / 5, ceil / 2);
            }
            else
            {
                height = Random.Range(flo / 5, flo / 2);
            }
        }
        else
        {
            float ceil = ceiling - transform.position.x;
            float flo = transform.position.x - floor;

            if (ceil < flo)
            {
                height = Random.Range(ceil / 5, ceil / 2);
            }
            else
            {
                height = Random.Range(flo / 5, flo / 2);
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        angle += speed * Time.deltaTime;

        float x = Mathf.Cos(angle) * width;
        float y = Mathf.Sin(angle) * height;

        Vector3 movement;

        if (direction == 0)
        {
            movement = start + (new Vector3(y, x, 0f) * down);

            Vector3 rotation = movement - transform.position;

            if ((rotation.y / height > 0.6f) || (rotation.y / height < 0.3f))
            {
                transform.up = rotation.normalized;
            }
        }
        else if (direction == 1)
        {
            movement = start + (new Vector3(x, 0f, y) * down);

            Vector3 rotation = movement - transform.position;

            if ((rotation.z / height > 0.6f) || (rotation.z / height < 0.3f))
            {
                transform.forward = rotation.normalized;
            }
        }
        else
        {
            movement = start + (new Vector3(y, 0f, x) * down);

            Vector3 rotation = movement - transform.position;

            if ((rotation.x / height > 0.6f) || (rotation.x / height < 0.3f))
            {
                transform.forward = rotation.normalized;
            }
        }

        transform.position = movement;
    }
}