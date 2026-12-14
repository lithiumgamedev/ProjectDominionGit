using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DestroyAfter : MonoBehaviour
{
    public IEnumerator DestroyAfterDelay(float time)
    {
        yield return new WaitForSeconds(time);
        Destroy(this.gameObject);
    }
}
