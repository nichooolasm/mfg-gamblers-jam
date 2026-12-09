using UnityEngine;

public class Boss : MonoBehaviour
{    
    
    [SerializeField] private float health;

    [SerializeField] private Rigidbody2D player;
    [SerializeField] private Rigidbody2D body;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (health <= 0)
        {
            
        }
    }
    public void damage(int damage)
    {
        this.health -= damage;
    }
}
