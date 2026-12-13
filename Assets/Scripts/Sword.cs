using System;
using System.Collections;
using UnityEngine;

public class Sword : MonoBehaviour
{

    private Vector3 center;
    private float radius;
    private float startAngle;
    private float elapsedTime;
    private bool initialShoot = true;
    private float targetAngle;
    [SerializeField] private float targetRadius;
    [SerializeField] private float expandSpeed;
    [SerializeField] private float bulletSpeed;
    [SerializeField] private float rotateDuration;
    [SerializeField] private ParticleSystem blood;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        center = this.transform.position;
        startAngle = transform.eulerAngles.z;
    }

    public void PointToPlayer(Vector3 playerPosition)
    {
        Vector3 position = this.transform.position + Quaternion.Euler(0, 0, startAngle) * -transform.up * targetRadius;
        Vector2 direction = (playerPosition - position).normalized;
        targetAngle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg + 90f;
        targetAngle += UnityEngine.Random.Range(-10f, 10f);
    }

    // Update is called once per frame
    void Update()
    {
        if (Boss.getBossNum() != 2)
        {
            Destroy(gameObject);
        }
        if(radius < targetRadius)
        {
            elapsedTime += Time.deltaTime;
            float time = Mathf.Clamp01(elapsedTime / rotateDuration);
            float angle = Mathf.LerpAngle(startAngle, targetAngle, time);
            transform.rotation = Quaternion.Euler(0, 0, angle);
            radius += expandSpeed * Time.deltaTime;
            radius = Mathf.Min(radius, targetRadius);
            Vector3 offset = Quaternion.Euler(0, 0, startAngle) * -Vector3.up * radius;
            transform.position = center + offset;
        } else
        {
            if(initialShoot) {
                this.GetComponent<Rigidbody2D>().AddForce(-transform.up * bulletSpeed, ForceMode2D.Impulse);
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
