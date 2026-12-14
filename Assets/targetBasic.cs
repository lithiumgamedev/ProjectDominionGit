using UnityEngine;
using TMPro;
using NUnit.Framework;
using Unity.VisualScripting;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;
using System;
using Unity.Mathematics;
using System.Collections;

public class targetBasic : MonoBehaviour
{
    [SerializeField] private GameObject explosion;
    [SerializeField] private Transform spawnPos;
    [SerializeField] private GameObject missile;
    [SerializeField] private Basic3dGameManager BGM;
    bool fired;
    public void Update()
    {
        
    }
    public void Destroy()
    {
        BGM.targetAmount -= 1;
        Instantiate(explosion, transform.position, quaternion.identity);
        gameObject.SetActive(false);
    }
    void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Player"))
        {
            Debug.Log("ontriggerPlayer");
            StartCoroutine(lounchInterceptor());
        }
    }

    IEnumerator lounchInterceptor()
    {
        if(fired) yield break;
        fired = true;
        Instantiate(missile, spawnPos.position, quaternion.identity);
        yield return new WaitForSeconds(3);
        fired = false;
    }

}
