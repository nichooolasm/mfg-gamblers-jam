using System;
using System.Collections;
using System.Reflection.Metadata;
using UnityEngine;

public class BlobScript : MonoBehaviour
{
    [SerializeField] private float wait;
    [SerializeField] private CircleCollider2D player;
    private float start;
    private Vector2 pos;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        pos = gameObject.transform.position;
        gameObject.transform.position = new Vector2(-500, 0);
        start = Time.time;
    }

    // Update is called once per frame
    void Update()
    {
        if (Time.time - start >= wait)
        {
            gameObject.transform.position = pos;
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider == player) {
            try {
                player.gameObject.GetComponent<Hitbox>().Damage(1);
            } catch (NullReferenceException) {}
        }
    }
}
