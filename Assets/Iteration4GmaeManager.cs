using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using System.Linq;
using UnityEngine.UI;
using System;

public class Iteration4GmaeManager : MonoBehaviour
{
    public Plane plane;
    public Plane Rocket;
    [SerializeField] private Image image1;
    [SerializeField] private Image image2;
    [SerializeField] private Image image3;
    [SerializeField] private Image image4;
    [SerializeField] private int maxLifes;
    [SerializeField] private float currentLifes;
    [SerializeField] private GameObject[] targets;
    [SerializeField] Material skybox;
    [SerializeField] Color lowestColor;
    [SerializeField] Color highestColor;
    [SerializeField] float MaxHeight;
    [SerializeField] float MinHeight;
    [SerializeField] float minTopHeight;
    [SerializeField] float maxTopHeight;
    [SerializeField] Lieration4DialogueManager LD;
    public bool defence;
    bool progress;
    float height;
    //reactor
    public void Start()
    {
        //instructions etc
        currentLifes = maxLifes;
    }
    void Update()
    {
        if(progress)
        {
            height = Rocket.Rigidbody.transform.position.y;
        }
        else
        {
            height = plane.Rigidbody.transform.position.y;
        }
        
        float val = Mathf.InverseLerp(MinHeight, MaxHeight, height);
        

        Color col = Color.Lerp(lowestColor, highestColor, val);
        skybox.SetColor("_TopTopColor", col);
        float h = Mathf.Lerp(minTopHeight, maxTopHeight, val);
        skybox.SetFloat("_topHeight", h);
    }
    public void Died()
    {
        currentLifes -= 1;
        Image image = image1;
        switch (currentLifes)
        {
            case 4:
                image = image1;
            break;
            case 3:
                image = image2;
            break;
            case 2:
                image = image3;
            break;
            case 1:
                image = image4;
            break;
            case 0:
                Progress();
            break;
        }
        var c = image.color;
        c.a = 0f;
        image.color = c;
        plane.Respawn();
    }
    public void Failed()
    {
        //failed text
        currentLifes = maxLifes;
        Image image = image1;
        var c = image.color;
        c.a = 0.4f;
        image.color = c;
        image1.color = c;
        image2.color = c;
        image3.color = c;
        image4.color = c;
        foreach (GameObject obj in targets)
        {
            obj.SetActive(true); 
        }
        plane.Respawn();
    }
    public void DefenceOn()
    {
        defence = true;
    }
    public void Progress()
    {
        progress = true;
        
        LD.StartCoroutine(LD.RocketStart());
    }

    
}
