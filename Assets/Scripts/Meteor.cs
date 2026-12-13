using UnityEngine;

public class Meteor : MonoBehaviour
{

    [SerializeField] private float bulletSpeed;
    [SerializeField] private ParticleSystem blood;
    [SerializeField] private GameObject star;
    [SerializeField] private int starNumber;
    [SerializeField] private int health;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        this.GetComponent<Rigidbody2D>().AddForce(-transform.up * bulletSpeed, ForceMode2D.Impulse);
    }

    void Update()
    {
        if (Boss.getBossNum() != 3)
        {
            Destroy(gameObject);
        }
    }

    public void Damage(int damage)
    {
        health -= damage;
        if(health <= 0)
        {
            for(int stars = 0; stars < starNumber; stars++)
            {
                GameObject clone = Instantiate(star, this.transform.position, Quaternion.Euler(0, 0, 360 / starNumber * stars));
            }
            Destroy(gameObject);
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.collider.gameObject.CompareTag("Player"))
        {
            collision.collider.gameObject.GetComponent<Hitbox>().Damage(1);
            ParticleSystem clone = Instantiate(blood, collision.GetContact(0).point, new Quaternion(0, 0, -gameObject.transform.rotation.z, gameObject.transform.rotation.w));
            Destroy(clone.gameObject, 0.1f);
            Destroy(gameObject);
        }
    }
}
