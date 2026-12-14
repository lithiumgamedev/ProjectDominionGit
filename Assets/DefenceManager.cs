using UnityEngine;

public class DefenceManager : MonoBehaviour
{
    [SerializeField] private Iteration4GmaeManager GM;

    void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Player"))
        {
            GM.DefenceOn();
        }
    }
}
