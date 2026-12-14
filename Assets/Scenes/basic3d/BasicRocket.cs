using System.Collections;
using NUnit.Framework;
using Unity.Mathematics;
using UnityEngine;
using TMPro;
public class BasicRocket : MonoBehaviour
{
    public Rigidbody rb;
    public float speed;
    public float rotSpeed;
    public float maxSpeed;
    public float minDistPred;
    public float maxTimePred;
    private Vector3 sPred;
    private Vector3 dPred;
    public float devAm;
    public float devSp;
    public PlayerRadar target;
    public GameObject rend;
    public Transform lounchpoint;
    public float h;
    public float v;
    public Vector2 tilt;
    public Transform camPos;
    public bool spaceHolding;
    public float speedNumber;
    public float maxSpeedNumber;
    public bool isDetonating;
    public Basic3dGameManager BGM;
    public GameObject explosionObj;
    public float maxBoosterTime;
    public float boosterTime;
    public bool canStart;
    public bool started;
    public GameDilogueManager2 GDM;
    public bool anyendingStarted;
    public TextMeshProUGUI bosterdisp;

    void Start()
    {
        speedNumber = speed;
        maxSpeedNumber = maxSpeed;
        boosterTime = maxBoosterTime;
        canStart = false;
        started = false;
        anyendingStarted = false;
    }
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) && started == false && canStart)
        {
            started = true;
        }
        h = Input.GetAxis("Horizontal");
        v = Input.GetAxis("Vertical");
        tilt = new Vector2(h, v);
        tilt = Vector2.ClampMagnitude(tilt, 1f);
        if(Input.GetKey(KeyCode.Space) && started)
        {
            spaceHolding = true;
            boosterTime -= Time.deltaTime;
            
        }
        else
        {
            spaceHolding = false;
        }
        if(boosterTime <= 0)
        {
            spaceHolding = false;
        }
        bosterdisp.text = boosterTime.ToString("0.00") + "s left";
    }
    void FixedUpdate()
    {
        if(started == false) return;
        float currentSpeed = Vector3.Dot(rb.linearVelocity, transform.up);
        if(spaceHolding)
        {
            speed = speedNumber * 4;
            maxSpeed = maxSpeedNumber * 2;
        }
        else
        {
            speed = speedNumber;
            maxSpeed = maxSpeedNumber;
        }
        currentSpeed = Mathf.MoveTowards(currentSpeed, maxSpeed, speed * Time.fixedDeltaTime);
        rb.linearVelocity = transform.up * currentSpeed; 

        float pitchStep = -tilt.y * rotSpeed * Time.fixedDeltaTime;
        float steeringStep = tilt.x * rotSpeed * Time.fixedDeltaTime;

        Quaternion pitch = Quaternion.AngleAxis(pitchStep, Vector3.right);
        Quaternion steering = Quaternion.AngleAxis(steeringStep, Vector3.forward);

        Quaternion targetRot = rb.rotation * steering * pitch;

        rb.MoveRotation(targetRot);    
    }

    void OnCollisionEnter(Collision collision)
    {
        StartCoroutine(OnDetonation());
    }

    public IEnumerator OnDetonation()
    {
        if (isDetonating) yield break;
        started = false;
        canStart = false;
        isDetonating = true;
        Debug.Log("detonation");
        rb.isKinematic = true;
        Instantiate(explosionObj, transform.position, quaternion.identity);
        //compleated = false;
        Collider[] colliders = Physics.OverlapSphere(transform.position, 20, Physics.AllLayers, QueryTriggerInteraction.Ignore);

        foreach (Collider col in colliders)
        {
            if(col.CompareTag("Target"))
            {
                col.GetComponent<targetBasic>().Destroy();
            }
        }

        //canstart = false;

        yield return new WaitForSeconds(1);
        BGM.disableMissile = true;
        rend.SetActive(false);

        yield return new WaitForSeconds(1);
        BGM.siloNumber += 1;
        if(BGM.siloNumber > 6)
        {
            //end of rockets
            if(BGM.targetAmount <= 0 && !anyendingStarted)
            {
                
                StartCoroutine(GDM.WinnerSequence());
                anyendingStarted = true;
            }
            else if (!anyendingStarted)
            {
                StartCoroutine(GDM.CompleationSequence());
                anyendingStarted = true;
            }
        }
        else
        {
            if(BGM.targetAmount <= 0 && !anyendingStarted)
            {
                
                StartCoroutine(GDM.WinnerSequence());
                anyendingStarted = true;
            }
            else
            {
                BGM.Restart();
            }
        }
        BGM.disableMissile = false;
        boosterTime = maxBoosterTime;
        isDetonating = false;
    }
}
