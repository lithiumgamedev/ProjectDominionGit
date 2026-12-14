using UnityEngine;
using System.Collections;
using NUnit.Framework;
using Unity.Mathematics;

public class explosionbasic : MonoBehaviour
{
    [SerializeField] private float speed = 5;
    [SerializeField]float maxScale = 20;
    [SerializeField]float ExTime = 2;
    float scale;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(Destroyafter());
    }

    // Update is called once per frame
    void Update()
    {
        
        scale = Mathf.MoveTowards(scale, maxScale, Time.deltaTime * speed);
        transform.localScale = new Vector3(scale, scale, scale);
    }

    IEnumerator Destroyafter()
    {
        yield return new WaitForSeconds(ExTime);
        Destroy(gameObject);
    }
}
