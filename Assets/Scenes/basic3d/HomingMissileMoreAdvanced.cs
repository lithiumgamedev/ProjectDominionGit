using UnityEngine;
using TMPro;
using NUnit.Framework;
using Unity.VisualScripting;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;
using System;
using System.Collections;
using Unity.Mathematics;

public class HomingMissileMoreAdvanced : MonoBehaviour
{
    [SerializeField] private Rigidbody rb;
    [SerializeField] private float speed;
    [SerializeField] private float rotSpeed;
    [SerializeField] private float maxDistPred;
    [SerializeField] private float minDistPred;
    [SerializeField] private float maxTimePred;
        [SerializeField] private float fuelTime;
    private Vector3 sPred;
    private Vector3 dPred;
    [SerializeField] private float devAm;
    [SerializeField] private float devSp;
    [SerializeField] private BasicRocket target;
    [SerializeField] private GameObject explosion;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        target = FindFirstObjectByType<BasicRocket>();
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
    }

    void Predict(float leadTimePercentage)
    {
        var predTime = Mathf.Lerp(0, maxTimePred, leadTimePercentage);
        sPred = target.rb.position + target.rb.linearVelocity * predTime; 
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

    IEnumerator BlowUpAfter()
    {
        yield return new WaitForSeconds(fuelTime);
        BlowUp();
    }
    void BlowUp()
    {
        Instantiate(explosion, transform.position, quaternion.identity);
        Destroy(gameObject);
    }
}
