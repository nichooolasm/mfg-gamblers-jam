using System;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;

public class Boss : MonoBehaviour
{    
    
    [SerializeField] private float health;

    [SerializeField] private Rigidbody2D player;
    [SerializeField] private Rigidbody2D body;
    [SerializeField] private GameObject bullet;
    [SerializeField] private GameObject blob;
    [SerializeField] private float cooldown;
    [SerializeField] private float blobCooldown;
    [SerializeField] private float bulletSpeed;
    private float timeShot;
    private float timeBlob;
    private float rotate = 0;
    private float start;
    private float angle = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        start = Time.time;
    }

    // Update is called once per frame
    void Update()
    {
        float secs = Time.time - start;
        if (secs < 10)
        {
            Shoot();
        } else if (secs < 15)
        {
            Shoot();
            Blobs();
        } else if (secs >= 15)
        {
            start = Time.time;
        }
    }

    private void Shoot()
    {
        if (Time.time - timeShot >= cooldown) {
            float i = rotate;
            for (; i < 360 + rotate; i += 15) {
                GameObject clone = Instantiate(bullet, body.transform.position, Quaternion.Euler(0, 0, i));
                clone.GetComponent<Rigidbody2D>().AddForce(clone.transform.up * bulletSpeed, ForceMode2D.Impulse);
            }
            timeShot = Time.time;
            rotate += 4;
        }
        if (rotate == 60)
        {
            rotate = 0;
        }
    }

    private void Blobs()
    {
        if (Time.time - timeBlob >= blobCooldown)
        {
            bool blobFail = false;
            Vector2 polarPos = calcBlobPos();
            for(int i = 0; Physics2D.OverlapCircle(polarPos, 1); i++)
            {
                polarPos = calcBlobPos();
                if (i > 10)
                {
                    blobFail = true;
                    break;
                }
            }
            if (!blobFail) {
                Vector3 blobPos = polarPos;
                Instantiate(blob, blobPos, blob.transform.rotation);
            }
            timeBlob = Time.time;
        }
    }

    private Vector2 calcBlobPos()
    {
        double radius = Math.Pow(UnityEngine.Random.Range(43, 100) / 100.0, 2) * 14.0;
            double jitter = UnityEngine.Random.Range(-15, 15);
            angle += 137.5f;
            if (angle >= 360)
            {
                angle -= 360;
            }
            double radians = math.radians(angle + jitter);
            return new Vector2((float) (math.cos(radians) * radius), (float) (math.sin(radians) * radius));
    }

    public void damage(int damage)
    {
        this.health -= damage;
    }
}
