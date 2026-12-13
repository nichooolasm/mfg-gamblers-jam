using Unity.Mathematics;
using UnityEngine;

public class Bee : MonoBehaviour
{
    private Rigidbody2D player;
    [SerializeField] private Rigidbody2D body;
    [SerializeField] private ParticleSystem blood;
    [SerializeField] private float beeSpeed;
    [SerializeField] private float fuse;
    private float spawn;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        spawn = Time.time;
    }

    void Update()
    {
        if (Boss.getBossNum() != 2)
        {
            Destroy(gameObject);
        }
    }

    public void AddPlayer(Rigidbody2D player)
    {
        this.player = player;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (Time.time - spawn >= fuse)
        {
            Explode();
        }
        body.AddForce((player.ClosestPoint(body.transform.position) - body.position) * beeSpeed);   
        body.MoveRotation(math.degrees(math.atan2((player.ClosestPoint(body.transform.position) - body.position).y, (player.ClosestPoint(body.transform.position) - body.position).x)) + 90);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.collider.gameObject.CompareTag("Wall"))
        {
            Explode();
            return;
        }
        player.gameObject.GetComponent<Player>().Damage(5);
        Explode();
    }

    private void Explode()
    {
        ParticleSystem clone = Instantiate(blood, body.transform.position, body.transform.rotation);
        Destroy(clone, 0.1f);
        Destroy(gameObject);
    }
}
