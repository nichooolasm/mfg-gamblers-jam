using System;
using System.Collections;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] private CircleCollider2D target;
    [SerializeField] private BoxCollider2D wall;
    [SerializeField] private ParticleSystem blood;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    void Update()
    {
        if(!target.CompareTag("Enemy")) {
            if (Boss.getBossNum() != 1)
            {
                Destroy(gameObject);
            }
        }
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        gameObject.GetComponent<Rigidbody2D>().AddForce(gameObject.transform.up * 0.1f);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider == target)
        {
            try {
                target.gameObject.GetComponent<Boss>().Damage(1);
            } catch (NullReferenceException) {}
            try {
                target.gameObject.GetComponent<Hitbox>().Damage(1);
            } 
            catch (NullReferenceException) {}
            ParticleSystem clone = Instantiate(blood, collision.GetContact(0).point, new Quaternion(0, 0, -gameObject.transform.rotation.z, gameObject.transform.rotation.w));
            Destroy(clone.gameObject, 0.1f);
            Destroy(gameObject);
        } else
        {
            Destroy(gameObject);
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.CompareTag("Meteor"))
        {
            collision.gameObject.GetComponent<Meteor>().Damage(1);
            Destroy(gameObject);
        }
    }
}
