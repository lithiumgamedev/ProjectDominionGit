using UnityEngine;

public class onColFlag : MonoBehaviour
{
    public PlayerRadar pr;
    public bool alreadyHit;

    private void FixedUpdate()
    {
        pr.trans = transform;
    }
    public void OnCollisionEnter(Collision collision)
    {
        Debug.Log("Hit");
        if (pr.canstart == false) return;
        if (pr.lounched == false) return;
        if(alreadyHit == false)
        {
            alreadyHit = true;
            StartCoroutine(pr.OnDetonation());
        }
        
    }
}
