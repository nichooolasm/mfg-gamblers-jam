using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float speed;
    [SerializeField] private float bulletSpeed;
    [SerializeField] private float recoil;
    [SerializeField] private Rigidbody2D body;
    [SerializeField] private GameObject bullet;
    [SerializeField] private float cooldown;
    Vector2 inputVector;
    float timeSinceShot;
    bool shoot = false;
    private Camera cam;
    private Vector2 mousePos;
    private Vector2 direction;
    private Vector2 dest;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cam = Camera.main;
    }

    public void OnMove(InputValue input)
    {
        inputVector = input.Get<Vector2>().normalized;
    }

    public void FixedUpdate()
    {
        mousePos = cam.ScreenToWorldPoint(Mouse.current.position.ReadValue()) - cam.transform.position;
        direction = mousePos;
        transform.up = direction;
        Vector2 moveVelocity = inputVector * speed;
        dest = body.position + moveVelocity * Time.fixedDeltaTime;
        if (shoot && Time.fixedTime - timeSinceShot >= cooldown)
        {
            GameObject clone = Instantiate(bullet, body.transform.position, body.transform.rotation);
            clone.GetComponent<Rigidbody2D>().AddForce(body.transform.up * bulletSpeed, ForceMode2D.Impulse);
            dest -= (Vector2) (body.transform.up * recoil);
            timeSinceShot = Time.fixedTime;
        }
        Vector2 position = Vector2.Lerp(body.position, dest, 0.5f);
        body.MovePosition(position);
    }

    public void OnShoot()
    {
        Debug.Log("shoot");
        shoot = !shoot;
    }
}
