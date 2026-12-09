using UnityEngine;

public class Hitbox : MonoBehaviour
{

    [SerializeField] private Player player;

    void OnTriggerEnter2D(Collider2D collision)
    {
        
        if(collision.gameObject.CompareTag("Enemy"))
        {
            player.TakeDamage(1);
        }
    }
}
