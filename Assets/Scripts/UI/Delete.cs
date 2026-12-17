using System.Collections;
using UnityEngine;

public class Delete : MonoBehaviour
{
    public float secondsToDelete = 5f;

    IEnumerator DestroyIn()
    {
        yield return new WaitForSeconds(secondsToDelete);
        Destroy(gameObject);
    }

    void Start()
    {
        StartCoroutine(DestroyIn());
    }
}
