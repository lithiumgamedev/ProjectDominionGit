using UnityEngine;
using TMPro;
using NUnit.Framework;
using Unity.VisualScripting;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;
using System;

public class HomingMissile : MonoBehaviour
{
    [SerializeField] private Rigidbody rb;
    [SerializeField] private float speed;
    [SerializeField] private float rotSpeed;
    [SerializeField] private float maxDistPred;
    [SerializeField] private float minDistPred;
    [SerializeField] private float maxTimePred;
    private Vector3 sPred;
    private Vector3 dPred;
    [SerializeField] private float devAm;
    [SerializeField] private float devSp;
    [SerializeField] private PlayerRadar target;
    [SerializeField] private RadarGameManager RGM;
    [SerializeField] private GameObject rend;
    [SerializeField] private Transform lounchpoint;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (RGM.pr.freezeMissile)
        {
            rb.isKinematic = true;
        }
        else
        {
            rb.isKinematic = false;
        }
        if (RGM.pr.disableMissile)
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
        }
    }

    void FixedUpdate()
    {
        if (RGM.pr.lounched == false) return;
        rb.linearVelocity = transform.forward * speed;
        var leadTimePercentage = Mathf.InverseLerp(minDistPred, maxDistPred, Vector3.Distance(transform.position, target.trans.position));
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
        //hitlogic
    }
}
