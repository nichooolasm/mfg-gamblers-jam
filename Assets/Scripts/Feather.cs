using UnityEngine;

public class Feather : MonoBehaviour
{
    [SerializeField] private float fallSpeed;
    [SerializeField] private ParticleSystem blood;
    [SerializeField] float driftSpeed;
    [SerializeField] float driftRotation;
    [SerializeField] float drift;
    private Vector3 startPosition;
    private float offset;
    private float startTime;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        startPosition = transform.position;
        offset = UnityEngine.Random.Range(0f, 10f);
        startTime = Time.time;
    }

    // Update is called once per frame
    void Update()
    {
        if (Boss.getBossNum() != 2)
        {
            Destroy(gameObject);
        }
        float x = Mathf.Sin((Time.time - startTime + offset) * driftSpeed) * drift;
        float y = (Time.time - startTime) * -fallSpeed;
        transform.position = startPosition + new Vector3(x, y, 0);
        transform.rotation = Quaternion.Euler(0, 0,  Mathf.Sin((Time.time - startTime + offset) * driftSpeed) * driftRotation);
        if(transform.position.y < -20)
        {
            Destroy(gameObject);
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.CompareTag("Player"))
        {
            collision.gameObject.GetComponent<Hitbox>().Damage(1);
            ParticleSystem clone = Instantiate(blood, collision.ClosestPoint(this.transform.position), new Quaternion(0, 0, -gameObject.transform.rotation.z, gameObject.transform.rotation.w));
            Destroy(clone.gameObject, 0.1f);
            Destroy(gameObject);
        }
    }
}
