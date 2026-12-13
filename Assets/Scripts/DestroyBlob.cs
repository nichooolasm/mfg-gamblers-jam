using UnityEngine;

public class DestroyBlob : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Boss.getBossNum() != 1)
        {
            Destroy(gameObject);
        }
    }
}
