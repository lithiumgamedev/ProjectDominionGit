using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using System.Linq;
using UnityEngine.UI;

public class GameManagerIt3 : MonoBehaviour
{
    [SerializeField] private Plane plane;
    [SerializeField] private Image image1;
    [SerializeField] private Image image2;
    [SerializeField] private Image image3;
    [SerializeField] private Image image4;
    [SerializeField] private int maxLifes;
    [SerializeField] private float currentLifes;
    [SerializeField] private GameObject[] targets;
    [SerializeField] bool reactorDetonated;
    [SerializeField] private DialogueManager3It DMI;
    //reactor
    public void Start()
    {
        //instructions etc
        currentLifes = maxLifes;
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
            if (reactorDetonated != true)
                {
                    Failed();
                    return;
                }
            break;
        }
        var c = image.color;
        c.a = 0f;
        image.color = c;
        plane.Respawn();
    }
    public void DetonatedReactor()
    {
        reactorDetonated = true;
    }
    public void Failed()
    {
        StartCoroutine(DMI.Fail());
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
    public void Compleated()
    {
        StartCoroutine(DMI.Winner());
    }
}
