using UnityEngine;

public class BlobScript : MonoBehaviour
{
    [SerializeField] private float wait;
    private float start;
    private Vector2 pos;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        pos = gameObject.transform.position;
        gameObject.transform.position = new Vector2(-500, 0);
        start = Time.time;
    }

    // Update is called once per frame
    void Update()
    {
        if (Time.time - start >= wait)
        {
            gameObject.transform.position = pos;
        }
    }
}
