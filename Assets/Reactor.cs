using UnityEngine;

public class Reactor : MonoBehaviour
{

    [SerializeField] private GameObject explosion;
    [SerializeField] private GameManagerIt3 GM;

    public void Destroy()
    {
        GM.Compleated();
        Instantiate(explosion, transform.position, Quaternion.identity);
        gameObject.SetActive(false);
    }
}
