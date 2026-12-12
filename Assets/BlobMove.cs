using System.Collections;
using UnityEngine;

public class BlobMove : MonoBehaviour
{
    [SerializeField] private float change;
    [SerializeField] private Rigidbody2D body;
    [SerializeField] private Rigidbody2D boss;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        change = boss.transform.position.y + change;
        StartCoroutine(Float());
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private IEnumerator Float() 
    {
        while (true) 
        {
            body.transform.position = Vector2.Lerp(body.transform.position, new Vector2(body.transform.position.x, change), 0.1f);
            if (Mathf.Abs(body.transform.position.y - change) < 0.12f)
            {
                Debug.Log("change");
                change = -change;
            }
            yield return new WaitForSeconds(0.2f);
        }
    }
}
