using UnityEngine;
using UnityEngine.UI;

public class Hitbox : MonoBehaviour
{

    [SerializeField] private Player player;

    public void Damage(float damage)
    {
            player.Damage(damage);
    }
}
