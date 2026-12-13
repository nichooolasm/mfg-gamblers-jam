using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class Eye : MonoBehaviour
{

    private Vector3 center;
    private float angle;
    private float radius;
    private bool initialShoot = true;
    private float timeEye;
    private float spawnNum;
    [SerializeField] private float targetRadius;
    [SerializeField] private float rotateSpeed;
    [SerializeField] private float expandSpeed;
    [SerializeField] private float bulletSpeed;
    [SerializeField] private float bulletSpeed2;
    [SerializeField] private float splitTime;
    [SerializeField] private ParticleSystem blood;
    [SerializeField] private GameObject eye;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        spawnNum = Boss.getBossNum();
        if (Boss.getBossNum() == 3) {
            center = this.transform.position;
            angle = this.transform.rotation.eulerAngles.z;
            rotateSpeed *= UnityEngine.Random.Range(0.9f, 1.1f);
        } else if (Boss.getBossNum() == 2)
        {
            timeEye = Time.time;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if(Boss.getBossNum() > 3)
        {
            Destroy(gameObject);
            return; 
        }
        if (Boss.getBossNum() == 3) {
            if (spawnNum != 3)
            {
                Debug.Log("destroy");
                Destroy(gameObject);
                return;
            }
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
        } else if (Boss.getBossNum() == 2)
        {
            if (Time.time - timeEye >= splitTime)
            {
                Debug.Log("spawn");
                Vector2 dir = Quaternion.Euler(0, 0, 15) * gameObject.GetComponent<Rigidbody2D>().linearVelocity.normalized;
                GameObject clone = Instantiate(eye, new Vector2(gameObject.transform.position.x, gameObject.transform.position.y), Quaternion.Euler(0, 0, gameObject.transform.eulerAngles.z + 15));
                clone.GetComponent<Rigidbody2D>().AddForce(dir * bulletSpeed2, ForceMode2D.Impulse);
                dir = Quaternion.Euler(0, 0, -15) * gameObject.GetComponent<Rigidbody2D>().linearVelocity.normalized;
                clone = Instantiate(eye, new Vector2(gameObject.transform.position.x, gameObject.transform.position.y), Quaternion.Euler(0, 0, gameObject.transform.eulerAngles.z - 15));
                clone.GetComponent<Rigidbody2D>().AddForce(dir * bulletSpeed2, ForceMode2D.Impulse);
                Destroy(gameObject);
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
