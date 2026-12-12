using UnityEngine;
using UnityEngine.UI;

public class Hitbox : MonoBehaviour
{

    [SerializeField] private Player player;
    [SerializeField] private Image image;

    public void Damage(float damage)
    {
            player.Damage(damage);
            image.gameObject.GetComponent<Damage>().ShowDamage();
    }
}
