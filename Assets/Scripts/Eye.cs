using System;
using System.Collections;
using UnityEngine;

public class Eye : MonoBehaviour
{

    private Vector3 center;
    private float angle;
    private float radius;
    private bool initialShoot = true;
    [SerializeField] private float targetRadius;
    [SerializeField] private float rotateSpeed;
    [SerializeField] private float expandSpeed;
    [SerializeField] private float bulletSpeed;
    [SerializeField] private ParticleSystem blood;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        center = this.transform.position;
        angle = this.transform.rotation.eulerAngles.z;
        rotateSpeed *= UnityEngine.Random.Range(0.9f, 1.1f);
    }

    // Update is called once per frame
    void Update()
    {
        if(radius < targetRadius)
        {
            angle += rotateSpeed * Time.deltaTime;
            radius += expandSpeed * Time.deltaTime;
            radius = Mathf.Min(radius, targetRadius);
            Vector3 offset = Quaternion.Euler(0, 0, angle) * Vector3.right * radius;
            transform.position = center + offset;
        } else
        {
            if(initialShoot) {
                this.GetComponent<Rigidbody2D>().AddForce(transform.right * bulletSpeed, ForceMode2D.Impulse);
                initialShoot = false;
            }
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
