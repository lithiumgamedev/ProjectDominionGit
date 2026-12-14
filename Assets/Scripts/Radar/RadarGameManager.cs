
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using System.Collections;

public class RadarGameManager : MonoBehaviour
{
    [Header("References")]
    public GameObject screen;
    public PlayerRadar pr;
    public TextMeshProUGUI timer;
    public MeshRenderer rend;
    public Transform lounchpoint;
    public GameObject player;
    public Firstiteration FI;
    public TextType type;
    public TextMeshProUGUI text;
    public onColFlag OCF;

    [Header("Game Settings")]
    public float time;
    public float timeLimit;
    public int completionCount;
    public int metaCompletionCount;

    public bool revertMissiles;
    public bool gameStart;

    [Header("Targets")]
    public GameObject targets;

    public GameObject target1;
    public GameObject target2;
    public GameObject target3;

    public GameObject target4;
    public GameObject target5;
    public GameObject target6;

    public GameObject target7;
    public GameObject target8;
    public GameObject target9;

    [Header("Level Objects")]
    public GameObject g1;
    public GameObject g2;
    public GameObject g3;

    public GameObject obstacles;

    public GameObject setup1;
    public GameObject setup2;
    public GameObject setup3;

    public bool failureTriggered;

    void Start()
    {
        gameStart = false;
        time = timeLimit;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        if (!gameStart || failureTriggered) return;

        time -= Time.deltaTime;
        timer.text = time.ToString("F1");

        if (time <= 0)
        {
            failureTriggered = true;
            StartCoroutine(pr.OnDetonation());
        }
    }

    public void Compleated()
    {
        completionCount++;

        if (completionCount == 3 || completionCount == 6)
            metaCompletionCount++;

        switch (metaCompletionCount)
        {
            case 0:
                Load1();
                break;

            case 1:
                Load2();
                break;
        }
    }

    public void Failed()
    {
        switch (metaCompletionCount)
        {
            case 0:
                //completionCount = 0;
                Load1();
                break;

            case 1:
                //completionCount = 3;
                Load2();
                break;

        }
    }

    void PrepareLevel()
    {
        gameStart = false;
        failureTriggered = false;
        time = timeLimit;

        pr.lounched = false;
        pr.pressed = false;

        pr.rb.isKinematic = false;
        pr.rb.linearVelocity = Vector3.zero;
        pr.rb.angularVelocity = Vector3.zero;

        player.transform.position = lounchpoint.position;
        player.transform.rotation = lounchpoint.rotation;

        OCF.alreadyHit = false;
        pr.canstart = true;
    }

    void SetOnlyTarget(
        GameObject first,
        GameObject second,
        GameObject third,
        int selected)
    {
        first.SetActive(selected == 0);
        second.SetActive(selected == 1);
        third.SetActive(selected == 2);
    }


    void Load1()
    {
        PrepareLevel();

        g1.SetActive(true);
        g2.SetActive(false);
        g3.SetActive(false);

        targets.SetActive(true);

        SetOnlyTarget(target1, target2, target3, completionCount);

        revertMissiles = false;
    }

    void Load2()
    {
        PrepareLevel();

        g1.SetActive(false);
        g2.SetActive(false);
        g3.SetActive(true);

        targets.SetActive(true);

        SetOnlyTarget(
            setup1, setup2, setup3,
            completionCount - 3
        );

        SetOnlyTarget(
            target7, target8, target9,
            completionCount - 3
        );

        revertMissiles = true;
    }
}
