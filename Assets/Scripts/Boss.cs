using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;

public class Boss : MonoBehaviour
{    
    
    [SerializeField] private float health;
    [SerializeField] private float healthBoss2;
    [SerializeField] private float healthBoss3;
    [SerializeField] private Rigidbody2D player;
    [SerializeField] private Rigidbody2D body;
    [SerializeField] private CircleCollider2D collider;
    [SerializeField] private GameObject bullet;
    [SerializeField] private GameObject blob;
    [SerializeField] private float cooldown;
    [SerializeField] private float blobCooldown;
    [SerializeField] private float eyeCooldown;
    [SerializeField] private float eyeCooldown2;
    [SerializeField] private float beeCooldown;
    [SerializeField] private int eyeNumber;
    [SerializeField] private float featherCooldown;
    [SerializeField] private float meteorCooldown;
    [SerializeField] private float swordCooldown;
    [SerializeField] private float swordNumber;
    [SerializeField] private float bulletSpeed;
    [SerializeField] private float adjust;
    [SerializeField] private GameObject eye;
    [SerializeField] private GameObject bee;
    [SerializeField] private GameObject sword;
    [SerializeField] private GameObject meteor;
    [SerializeField] private GameObject feather;
    [SerializeField] private AudioSource backgroundMusic;
    [SerializeField] private AudioClip blobMusic;
    [SerializeField] private AudioClip butterflyMusic;
    [SerializeField] private AudioClip throneMusic;
    private float timeShot;
    private float timeEye;
    //i love bee time
    private float beeTime;
    private float timeBlob;
    private float rotate = 0;
    private float start;
    private float angle = 0;
    private float change = 0.8f;
    private static float bossNum = 1;
    private float eyeTime;
    private float swordTime;
    private float meteorTime;
    private float featherTime;
    private float eyeConfig = 1;
    private bool vulnerable = true;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        bossNum = 1;
        start = Time.time;
        StartCoroutine(Float());
        PlayLoopingClip(blobMusic);
    }

    private IEnumerator Float() 
    {
        while (true) 
        {
            float yPos = -2 + change;
            body.transform.position = Vector2.Lerp(body.transform.position, new Vector2(body.transform.position.x, yPos), 0.1f);
            if (Mathf.Abs(body.transform.position.y - yPos) < 0.08f)
            {
                Debug.Log("change");
                change = -change;
            }
            yield return new WaitForSeconds(0.2f);
        }
    }


    // Update is called once per frame
    void Update()
    {
        if (health <= 0)
        {
            player.gameObject.GetComponent<Player>().Heal();
            gameObject.GetComponent<Transition>().disable();
            Debug.Log("boss ded");
            bossNum++;
            if(bossNum == 3)
            {
                collider.radius = 3;
                collider.offset = new Vector2(0, -1);
                PlayLoopingClip(throneMusic);
                health = healthBoss3;
            } else if (bossNum == 2)
            {
                PlayLoopingClip(butterflyMusic);
                rotate = 0;
                health = healthBoss2;
                timeEye = Time.time;
            }
        }
        if(bossNum == 1) {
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
        } else if(bossNum == 3)
        {
            if(Time.time >= eyeTime)
            {
                Eyes();
                if(eyeConfig == 1)
                {
                    eyeConfig = 2;
                } else
                {
                    eyeConfig = 1;
                }
                eyeTime = Time.time + eyeCooldown;
            }
            if(health < 400)
            {
                if(Time.time >= swordTime)
                {
                    Swords();
                    swordTime = Time.time + swordCooldown;
                }
            }
            if(health < 300)
            {
                if(Time.time >= meteorTime)
                {
                    Meteor();
                    meteorTime = Time.time + meteorCooldown;
                }
            }
            if(health < 200)
            {
                if(Time.time >= featherTime)
                {
                    Feathers();
                    featherTime = Time.time + featherCooldown;
                }
            }
        } else if (bossNum == 2)
        {
            Eyes();
            Bees();
        }
    }

    private void Shoot()
    {
        if (Time.time - timeShot >= cooldown) {
            float i = rotate;
            for (; i < 360 + rotate; i += 15) {
                Vector2 posAdjust = new Vector2(body.transform.position.x, body.transform.position.y + adjust);
                GameObject clone = Instantiate(bullet, posAdjust, Quaternion.Euler(0, 0, i));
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
            Vector2 polarPos = CalcBlobPos();
            for(int i = 0; Physics2D.OverlapCircle(polarPos, 1); i++)
            {
                polarPos = CalcBlobPos();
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

    private void Eyes()
    {
        if (bossNum == 3) {
            Vector3 startPosition = this.transform.position;
            int startingDegrees = 0;
            if(eyeConfig == 2)
            {
                startingDegrees = 45;
            }
            for(int circles = 0; circles < 4; circles++)
            {
                for(int eyes = 0; eyes < eyeNumber; eyes++)
                {
                    Vector3 eyePosition = startPosition + Quaternion.Euler(0, 0, startingDegrees) * Vector2.right;
                    GameObject clone = Instantiate(eye, eyePosition, Quaternion.Euler(0, 0, 360 / eyeNumber * eyes));
                }
                startingDegrees += 90;
            }
        } else if (bossNum == 2)
        {
            if (Time.time - timeEye >= eyeCooldown2) {
            float i = rotate;
            for (; i < 360 + rotate; i += 45) {
                GameObject clone = Instantiate(eye, new Vector2(body.transform.position.x, body.transform.position.y), Quaternion.Euler(0, 0, i));
                clone.GetComponent<Rigidbody2D>().AddForce(clone.transform.up * bulletSpeed, ForceMode2D.Impulse);
            }
            timeEye = Time.time;
            rotate += 15;
        }
        if (rotate == 60)
        {
            rotate = 0;
        }
        }
    }

    private void Bees()
    {
        if (Time.time - beeTime >= beeCooldown) {
            GameObject clone = Instantiate(bee, new Vector2(body.transform.position.x, body.transform.position.y), Quaternion.Euler(0, 0, 0));
            clone.GetComponent<Bee>().AddPlayer(player);
            beeTime = Time.time;
        }
    }

    private void Swords()
    {
        for(int swords = 0; swords < swordNumber; swords++)
        {
            GameObject clone = Instantiate(sword, this.transform.position, Quaternion.Euler(0, 0, 360 / swordNumber * swords));
            clone.GetComponent<Sword>().PointToPlayer(player.gameObject.transform.position);
        }
    }

    void Meteor()
    {
        GameObject clone = Instantiate(meteor, this.transform.position, Quaternion.Euler(0, 0, UnityEngine.Random.Range(0f, 360f)));
    }

    void Feathers()
    {
         GameObject clone = Instantiate(feather, new Vector3(UnityEngine.Random.Range(-15f, 15f), 15, 0), Quaternion.Euler(0, 0, 0));
    }

    private Vector2 CalcBlobPos()
    {
        double radius = Math.Pow(UnityEngine.Random.Range(40, 100) / 100.0, 2) * 14.0;
            double jitter = UnityEngine.Random.Range(-15, 15);
            angle += 137.5f;
            if (angle >= 360)
            {
                angle -= 360;
            }
            double radians = math.radians(angle + jitter);
            return new Vector2((float) (math.cos(radians) * radius), (float) (math.sin(radians) * radius));
    }

    public void Damage(float damage)
    {
        if (vulnerable)
        {
            this.health -= damage;
        }
        
    }

    public static float getBossNum()
    {
        return bossNum;
    }

    void PlayLoopingClip(AudioClip clip)
    {
        backgroundMusic.Stop();
        backgroundMusic.clip = clip;
        backgroundMusic.loop = true;
        backgroundMusic.Play();
    }

    public void setVulnerable(bool vulnerable)
    {
        this.vulnerable = vulnerable;
    }

}
