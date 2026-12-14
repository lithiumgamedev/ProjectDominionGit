using UnityEngine;

public class Spawnmissiles : MonoBehaviour
{
    [SerializeField] private GameObject miss;
    float time;
    [SerializeField] private float period = 2;
    // Update is called once per frame
    void Update()
    {
        time -= Time.deltaTime;
        if(time <= 0)
        {
            time = period;
            Instantiate(miss, transform.position, Quaternion.identity);
        }
    }
}
