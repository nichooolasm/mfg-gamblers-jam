using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Transition : MonoBehaviour
{
    [SerializeField] private Sprite boss1;
    [SerializeField] private Sprite boss2;
    [SerializeField] private Sprite boss3;
    [SerializeField] private GameObject phase1Child;
    [SerializeField] private GameObject phase1Child2;
    [SerializeField] private GameObject phase2Child;
    [SerializeField] private GameObject phase2Child2;
    [SerializeField] private GameObject phase3Child;
    [SerializeField] private GameObject phase3Child2;

    public void disable()
    {
        gameObject.GetComponent<Boss>().setVulnerable(false);
        gameObject.GetComponent<Boss>().enabled = false;
        StartCoroutine(Fade());
    }

    IEnumerator Fade()
    {
        SpriteRenderer[] allSprites = gameObject.GetComponentsInChildren<SpriteRenderer>();
        Color current = gameObject.GetComponent<SpriteRenderer>().color;
        float t = 0;
        while (t < 1)
        {
            t += Time.deltaTime;
            foreach (SpriteRenderer sr in allSprites)
            {
                sr.color = Color.Lerp(current, new Color(current.r, current.g, current.b, 0), t);
            }
            yield return null;
        }
        if (gameObject.GetComponent<SpriteRenderer>().sprite == boss1)
        {
            gameObject.GetComponent<SpriteRenderer>().sprite = boss2;
            phase1Child.SetActive(false);
            phase1Child2.SetActive(false);
            phase2Child.SetActive(true);
            phase2Child2.SetActive(true);
        } 
        else if (gameObject.GetComponent<SpriteRenderer>().sprite == boss2)
        {
            gameObject.GetComponent<SpriteRenderer>().sprite = boss3;
            phase2Child.SetActive(false);
            phase2Child2.SetActive(false);
            phase3Child.SetActive(true);
            phase3Child2.SetActive(true);
        } 
        else
        {
            SceneManager.LoadScene("Win");
        }
        allSprites = gameObject.GetComponentsInChildren<SpriteRenderer>();
        t = 0;
        while (t < 1)
        {
            t += Time.deltaTime;
            foreach (SpriteRenderer sr in allSprites)
            {
                sr.color = Color.Lerp(new Color(current.r, current.g, current.b, 0), current, t);
            }
            yield return null;
        }
        gameObject.GetComponent<Boss>().enabled = true;
        gameObject.GetComponent<Boss>().setVulnerable(true);
    }
}