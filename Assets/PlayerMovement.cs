using UnityEngine;
using UnityEngine.InputSystem;
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float speed;
    [SerializeField] private Rigidbody2D body;
    Vector2 inputVector;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnMove(InputValue input)
    {
        Debug.Log("move");
        inputVector = input.Get<Vector2>().normalized;
    }

    public void FixedUpdate()
    {
        Vector2 moveVelocity = inputVector * speed;
        Vector2 position = body.position + moveVelocity * Time.fixedDeltaTime;
        body.MovePosition(position);
    }
}
