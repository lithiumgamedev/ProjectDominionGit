using System.Collections;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class DialogueManager3It : MonoBehaviour
{
    public TextMeshProUGUI text;
    public TextType type;
    public TextMeshProUGUI intText;
    public TextType intType;
    public GameObject balckout;

    public AudioClip clip5;
    public AudioClip clip6;

    public GameObject thrustImag;
    public GameObject camImag;
    public GameObject shootImag;
    public GameObject mapImag;
    public GameObject defeImag;
    public GameObject steerMouseImag;
    public GameObject steerImag;
    public GameObject lifeImag;

    public GameObject InfoLayer;
    public GameObject endingLayer;
    public TextMeshProUGUI endingText;
    public Basic3dGameManager BGM;
    public Plane P;

    public bool started;

    float timer;

    public float timePeriods = 0.5f;

    void Start()
    {
        balckout.SetActive(true);
        StartCoroutine(GameplaySequence());
    }

    void Update()
    {
        
    }

    IEnumerator GameplaySequence()
    {
        P.canFly = false;
        yield return new WaitForSeconds(2f);

        balckout.SetActive(false);

        yield return type.TypeText("We've improved you significantly, after lots of training data you are ready to take on this mission", text, false); 

        yield return new WaitForSeconds(3f);

        yield return type.TypeText("It is a crucial turning point in the war.", text, false);  

        yield return new WaitForSeconds(3f);

        yield return intType.TypeText("What is war?", intText, false);

        yield return new WaitForSeconds(3f);

        yield return type.TypeText("Oh, that's new. You can speak.", text, false);

        intText.text = "";

        yield return new WaitForSeconds(3f);

        yield return type.TypeText("War is irrelevant, don't elaborate further.", text, false);

        yield return new WaitForSeconds(3f);

        yield return intType.TypeText("Understood. What are my new controls?", intText, false);

        yield return new WaitForSeconds(3f);
        intText.text = "";

        thrustImag.SetActive(true);

        yield return type.TypeText("W to increase throttle and S to decrease it.", text, false);

        yield return new WaitForSeconds(3f);

        thrustImag.SetActive(false);
        steerMouseImag.SetActive(true);
        steerImag.SetActive(true);

        yield return type.TypeText("Pitch and roll with the cursor, and yaw with A and D.", text, false);

        yield return new WaitForSeconds(3f);

        steerMouseImag.SetActive(false);
        steerImag.SetActive(false);
        camImag.SetActive(true);

        yield return type.TypeText("Additionally, press K to self-destruct and Q to change the camera.", text, false);

        yield return new WaitForSeconds(3f);

        camImag.SetActive(false);

        yield return intType.TypeText("What are my weapons?", intText, false);

        yield return new WaitForSeconds(3f);
        intText.text = "";

        yield return type.TypeText("You are operating a new, industry-leading kamikaze drone.", text, false);

        yield return new WaitForSeconds(3f);

        shootImag.SetActive(true);

        yield return type.TypeText("You have two turrets in the front. Operate them with the left mouse button; only red defences can be destroyed using them.", text, false);
        
        yield return new WaitForSeconds(3f);

        shootImag.SetActive(false);
        defeImag.SetActive(true);

        yield return type.TypeText("Additionally, inside the drone are 3 metric tons of TNT. Crash into gray defences and into the reactor to destroy them.", text, false);

        yield return new WaitForSeconds(3f);

        defeImag.SetActive(false);

        yield return type.TypeText("If your Integrity falls to 0%, your engines will fail, whats left then is to try to crash to maximize the damage.", text, false);

        yield return new WaitForSeconds(3f);

        yield return type.TypeText("The deadliest weapon is you.", text, false);

        yield return new WaitForSeconds(3f);

        mapImag.SetActive(true);

        yield return type.TypeText("Destroy as many defences as you can, so that you can reach the reactor and destroy it.", text, false);

        yield return new WaitForSeconds(3f);

        mapImag.SetActive(false);
        lifeImag.SetActive(true);

        yield return type.TypeText("You have 5 drones, so use them wisely.", text, false);

        yield return new WaitForSeconds(3f);

        lifeImag.SetActive(false);

        yield return type.TypeText("That would be everything.", text, false);

        yield return new WaitForSeconds(3f);

        yield return intType.TypeText("Understood.", intText, false);

        yield return new WaitForSeconds(3f);

        //yield return new WaitUntil(() => Input.GetKeyDown(KeyCode.Space));
        
        InfoLayer.SetActive(false);

        P.canFly = true;
        yield return new WaitForSeconds(2f);
        MusicManager.Play(clip5, true, 1, 1);

    }

    public IEnumerator Winner()
    {
        MusicManager.Play(clip6, false, 1, 1);
        yield return new WaitForSeconds(7f);

        balckout.SetActive(true);

        yield return new WaitForSeconds(2f);

        endingLayer.SetActive(true);

        yield return type.TypeText("Great, the project is going even better than expected.", endingText, false);

        yield return new WaitForSeconds(3f);

        yield return type.TypeText("ShutDown: Project_Dominion", endingText, false);

        yield return new WaitForSeconds(3f);
        
        balckout.SetActive(true); //and images 

        yield return new WaitForSeconds(3f);

        SceneManager.LoadScene("Iteration4");
    }

    public IEnumerator Fail()
    { 
        InfoLayer.SetActive(true);
        
        P.canFly = false;
        intText.text = "";

        yield return type.TypeText("Maby we where wrong about this technology... you to be exact", text, false);  /// new things then describe third dimension, then describe the task bla bla 

        yield return new WaitForSeconds(3f);

        yield return type.TypeText("Terminate the program.", text, false);  /// new things then describe third dimension, then describe the task bla bla 

        yield return new WaitForSeconds(3f);

        balckout.SetActive(true);

        yield return new WaitForSeconds(3f);
        
        balckout.SetActive(false);

        yield return type.TypeText("That would be everything.", text, false);

        yield return new WaitForSeconds(3f);

        yield return intType.TypeText("Understood.", intText, false);

        yield return new WaitForSeconds(3f);
        
        InfoLayer.SetActive(false);

        P.canFly = true;
    }
}
