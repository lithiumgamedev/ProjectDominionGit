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

public class TargetOutpost : MonoBehaviour
{
    [SerializeField] private GameObject explosion;
    [SerializeField] private Transform spawnPos;
    [SerializeField] private GameObject missile;
    //[SerializeField] private Basic3dGameManager BGM;
    [SerializeField] private float missileLounchPeriod;
    [SerializeField] bool canBeDamagedByBullets;
    [SerializeField] private float maxHealth;
    [SerializeField] private float health;

    bool fired;
    void Start()
    {
        health = maxHealth;
        fired = false;
    }
    public void ApplyDamage(float amount)
    {
        if(canBeDamagedByBullets != true) return;
        health -= amount;
        if (health <= 0) Destroy();
    }
    public void Destroy()
    {
        //BGM.targetAmount -= 1;
        Instantiate(explosion, transform.position, quaternion.identity);
        health = maxHealth;
        gameObject.SetActive(false);
    }
    
    void OnTriggerStay(Collider other)
    {
        if(other.CompareTag("Player"))
        {
            StartCoroutine(lounchInterceptor());
        }
    }

    IEnumerator lounchInterceptor()
    {
        if(fired) yield break;
        fired = true;
        Instantiate(missile, spawnPos.position, missile.transform.rotation);
        yield return new WaitForSeconds(missileLounchPeriod);
        fired = false;
    }

}
