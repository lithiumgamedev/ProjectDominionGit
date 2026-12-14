using UnityEngine;

public class Basic3dGameManager : MonoBehaviour
{
    public GameObject Player;
    public BasicRocket BR;
    public float siloNumber;
    public Transform silo1;
    public Transform silo2;
    public Transform silo3;
    public Transform silo4;
    public Transform silo5;
    public Transform silo6;
    public bool disableMissile;
    public int targetAmount;
    public GameObject[] targets;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        targetAmount = 5;
        siloNumber = 1;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Lounch()
    {
        Player.transform.position = silo().position;
        Player.transform.rotation = silo().rotation;
        BR.rb.isKinematic = false;
        BR.rend.SetActive(true);
        BR.speed = BR.speedNumber;
        BR.maxSpeed = BR.maxSpeedNumber;
        BR.canStart = true;
    }

    public void Restart()
    {
        Lounch();
    }

    public Transform silo()
    {
        Transform silo = transform;
        if(siloNumber == 1f)
        {
            silo = silo1;
        }
        if(siloNumber == 2f)
        {
            silo = silo2;
        }
        if(siloNumber == 3f)
        {
            silo = silo3;
        }
        if(siloNumber == 4f)
        {
            silo = silo4;
        }
        if(siloNumber == 5f)
        {
            silo = silo5;
        }
        if(siloNumber == 6f)
        {
            silo = silo6;
        }

        return silo;
    }
}
