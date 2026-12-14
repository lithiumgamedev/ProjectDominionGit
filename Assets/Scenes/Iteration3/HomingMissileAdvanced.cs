using UnityEngine;
using TMPro;
using NUnit.Framework;
using Unity.VisualScripting;
using UnityEngine.UI;
using UnityEngine.UIElements;
using System;
using Unity.Mathematics;
using System.Collections;

public class HomingMissileAdvanced : MonoBehaviour
{
    [SerializeField] private Rigidbody rb;
    [SerializeField] private float maxHealth = 30f;
    [SerializeField] private float health;
    [SerializeField] private float fuelTime;
    [SerializeField] private float maxDamage;
    [SerializeField] private float damageDist;
    [SerializeField] private float speed;
    [SerializeField] private float rotSpeed;
    [SerializeField] private float maxDistPred;
    [SerializeField] private float minDistPred;
    [SerializeField] private float maxTimePred;
    [SerializeField] GameObject particlSystem;
    [SerializeField] bool is4 = false;
    private Vector3 sPred;
    private Vector3 dPred;
    [SerializeField] private float devAm;
    [SerializeField] private float devSp;
    [SerializeField] private Plane target;
    [SerializeField] private GameObject explosion;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        target = FindFirstObjectByType<Plane>();
        health = maxHealth;
        StartCoroutine(BlowUpAfter());
    }

    // Update is called once per frame
    void Update()
    {
        /*if (RGM.pr.disableMissile)
        {
            rend.SetActive(false);
        }
        else
        {
            rend.SetActive(true);
        }
        if (RGM.revertMissiles == true)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            transform.position = lounchpoint.position;
            transform.rotation = lounchpoint.rotation;
        }*/
    }

    void FixedUpdate()
    {
        rb.linearVelocity = transform.forward * speed;
        var leadTimePercentage = Mathf.InverseLerp(minDistPred, maxDistPred, Vector3.Distance(transform.position, target.transform.position));
        Predict(leadTimePercentage);
        AddDev(leadTimePercentage);
        Rotate();
        target.lockedOn = true;
    }

    void Predict(float leadTimePercentage)
    {
        var predTime = Mathf.Lerp(0, maxTimePred, leadTimePercentage);
        sPred = target.Rigidbody.position + target.Rigidbody.linearVelocity * predTime; 
    }

    void AddDev(float leadTimePercentage)
    {
        var dev = new Vector3(Mathf.Cos(Time.time * devSp), 0, 0);
        var predOff = transform.TransformDirection(dev) * devAm * leadTimePercentage;
        dPred = sPred + predOff;
    }

    void Rotate()
    {
        var head = dPred - transform.position;
        var rot = Quaternion.LookRotation(head);
        rb.MoveRotation(Quaternion.RotateTowards(transform.rotation, rot, rotSpeed * Time.deltaTime));
    }

    private void OnCollisionEnter(Collision collision)
    {
        BlowUp();
    }

    public void ApplyDamage(float amount)
    {
        health -= amount;
        if (health <= 0) BlowUp();
    }

    private void BlowUp()
    {
        if(is4)
        {
            particlSystem.transform.SetParent(null);
            particlSystem.transform.rotation = Quaternion.identity;
            particlSystem.transform.localScale = new Vector3(1, 1, 1);
            particlSystem.GetComponent<ParticleSystem>().Stop(true);
            particlSystem.GetComponent<DestroyAfter>().StartCoroutine(particlSystem.GetComponent<DestroyAfter>().DestroyAfterDelay(fuelTime*4));
        } 
        Instantiate(explosion, transform.position, quaternion.identity);
        Collider[] colliders = Physics.OverlapSphere(transform.position, damageDist, Physics.AllLayers, QueryTriggerInteraction.Ignore);

        foreach (Collider col in colliders)
        {
            if(col.CompareTag("Player"))
            {
                Plane p = col.gameObject.GetComponent<Plane>();
                var dis = Vector3.Distance(transform.position, p.Rigidbody.position);
                float damage = maxDamage * (1f - Mathf.Clamp01(dis / damageDist));
                col.GetComponent<Plane>().ApplyDamage(damage);
            }
            if(col.CompareTag("miss"))
            {
                col.GetComponent<HomingMissileAdvanced>().BlowUp();
            }
        }
        Destroy(gameObject);
        
    }

    IEnumerator BlowUpAfter()
    {
        yield return new WaitForSeconds(fuelTime);
        BlowUp();
    }
}
