using System.Collections;
using NUnit.Framework;
using UnityEngine;

public class PlayerRadar : MonoBehaviour
{
    public Rigidbody rb;
    public MeshRenderer rend;
    public GameObject target;
    public float maxSpeed;
    public float maxTurnSpeed;
    public GameObject player;
    public RadarGameManager RGM;
    public bool lounched;
    public bool pressed;
    public bool compleated;
    public bool canstart;
    public bool isDetonating;
    public Transform trans;
    public bool freezeMissile;
    public bool disableMissile;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rend.enabled = false;
    }

    // Update is called once per frame
    void Update()
    {
        if(canstart == false) return;
        if (Input.GetKeyDown(KeyCode.Space) && lounched == true && pressed == false)
        {
            StartCoroutine(OnDetonation());
            pressed = true;
        }
        if (Input.GetKeyDown(KeyCode.Space) && lounched == false)
        {
            RGM.gameStart = true;
            lounched = true;
            RGM.revertMissiles = false;
            rend.enabled = true;
        }
    }

    void FixedUpdate()
    {
        if (lounched == true)
        {
            rb.AddForce(player.transform.up, ForceMode.Acceleration);
            if(Input.GetKey(KeyCode.D))
            {
                rb.AddTorque(-player.transform.forward/10, ForceMode.Force);
            }
            if(Input.GetKey(KeyCode.A))
            {
                rb.AddTorque(player.transform.forward/10, ForceMode.Force);
            }
            if(rb.linearVelocity.magnitude > maxSpeed)
            {
                rb.linearVelocity = Vector3.ClampMagnitude(rb.linearVelocity, maxSpeed);
            }
            if(rb.angularVelocity.magnitude > maxTurnSpeed)
            {
                rb.angularVelocity = Vector3.ClampMagnitude(rb.angularVelocity, maxTurnSpeed);
            }
        }
    }

    public IEnumerator OnDetonation()
    {
        if (isDetonating) yield break;
        Debug.Log("detonation");
        rb.isKinematic = true;
        freezeMissile = true;
        compleated = false;
        Collider[] colliders = Physics.OverlapSphere(player.transform.position, 2);

        foreach (Collider col in colliders)
        {
            if(col.CompareTag("Target"))
            {
                compleated = true;
            }
        }

        canstart = false;
        RGM.gameStart = false;

        yield return new WaitForSeconds(1);
        disableMissile = true;
        freezeMissile = false;
        rend.enabled = false;
        if (compleated)
        {
            target.SetActive(false);
        }

        yield return new WaitForSeconds(1);
        if(compleated)
        {
            RGM.Compleated();
        }
        else
        {
            RGM.Failed();
        }
        disableMissile = false;

        isDetonating = false;
    }

    
}
