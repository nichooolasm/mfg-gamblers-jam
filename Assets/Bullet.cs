using System.Collections;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] private CircleCollider2D boss;
    [SerializeField] private ParticleSystem blood;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision == boss)
        {
            Debug.Log("hit");
            boss.gameObject.GetComponent<Boss>().damage(1);
        }
        Destroy(gameObject);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider == boss)
        {
            Debug.Log("hit");
            boss.gameObject.GetComponent<Boss>().damage(1);
        }
        ParticleSystem clone = Instantiate(blood, collision.GetContact(0).point, new Quaternion(0, 0, -gameObject.transform.rotation.z, gameObject.transform.rotation.w));
        Destroy(clone.gameObject, 0.1f);
        Destroy(gameObject);
    }
}
