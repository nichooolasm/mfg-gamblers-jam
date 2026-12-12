using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class Damage : MonoBehaviour
{
    [SerializeField] private Image vignette;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        vignette.color = new Color(vignette.color.r, vignette.color.g, vignette.color.b, 0);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void ShowDamage()
    {
        StartCoroutine(DamageFade());
    }

    IEnumerator DamageFade()
    {
        for (float i = vignette.color.a; i <= 0.5f; i += 0.01f)
        {
            yield return new WaitForSeconds(0.0005f);
            vignette.color = new Color(vignette.color.r, vignette.color.g, vignette.color.b, i);

        }
        for (float i = vignette.color.a; i >= 0; i -= 0.01f)
        {
            yield return new WaitForSeconds(0.0005f);
            vignette.color = new Color(vignette.color.r, vignette.color.g, vignette.color.b, i);
        }
    }
}
