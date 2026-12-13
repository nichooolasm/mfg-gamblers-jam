using System;
using System.Collections;
using UnityEngine;

public class Star : MonoBehaviour
{
    [SerializeField] private ParticleSystem blood;
    [SerializeField] private float bulletSpeed;

    void Start()
    {
        this.GetComponent<Rigidbody2D>().AddForce(transform.right * bulletSpeed, ForceMode2D.Impulse);
    }

    void Update()
    {
        if (Boss.getBossNum() != 2)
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
        } else if(collision.gameObject.layer == LayerMask.NameToLayer("Wall"))
        {
            Destroy(gameObject);
        }
    }
}
