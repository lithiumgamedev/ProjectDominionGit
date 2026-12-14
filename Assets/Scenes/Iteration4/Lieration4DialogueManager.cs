using System.Collections;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class Lieration4DialogueManager : MonoBehaviour
{
    public Iteration4GmaeManager GM;
    public TextMeshProUGUI text;
    public TextType type;
    public TextMeshProUGUI intText;
    public TextType intType;
    public GameObject balckout;
    public GameObject balckoutHalf;
    public GameObject ThemTalkingBuble;
    public GameObject UsTalkingBuble;
    public GameObject InternalDialogue;
    public GameObject lifes;
    public TextMeshProUGUI IntDialogue;
    public bool ended;

    public AudioClip clip7;
    public AudioClip clip8;
    public AudioClip clip9;
    public AudioClip clip10;
    public AudioClip clip11;
    public AudioClip clip12;

    public GameObject InfoLayer;
    public GameObject endingLayer;
    public TextMeshProUGUI endingText;
    public Plane P;
    public Plane R;
    public GameObject EndingImage;
    public GameObject Whiteout;

    public bool started;

    float timer;

    public float timePeriods = 0.5f;

    void Start()
    {
        ended = false;
        balckout.SetActive(true);
        StartCoroutine(GameplaySequence());
    }

    void Update()
    {
        
    }

    IEnumerator GameplaySequence()
    {
        R.gameObject.SetActive(false);
        P.canFly = false;
        yield return new WaitForSeconds(2f);

        balckout.SetActive(false);
        balckoutHalf.SetActive(true);
        ThemTalkingBuble.SetActive(true);

        yield return type.TypeText("The Star People think they can stay safe by not engaging in any conflicts, they are completely neutral", text, false); 

        yield return new WaitForSeconds(3f);

        yield return type.TypeText("You will show their \"perfect society\" that our war is the only reality, and the only way to progress as a civilization", text, false); 

        yield return new WaitForSeconds(3f);
        UsTalkingBuble.SetActive(true);

        yield return intType.TypeText("What is war?", intText, false);

        yield return new WaitForSeconds(3f);

        yield return type.TypeText("Irrelevant.", text, false);  

        yield return new WaitForSeconds(3f);
        UsTalkingBuble.SetActive(false);

        yield return type.TypeText("As always, you have one fleet of ours now upgraded suicide-jets", text, false);

        yield return new WaitForSeconds(3f);

        UsTalkingBuble.SetActive(true);

        yield return intType.TypeText("And what's new?", intText, false);

        yield return new WaitForSeconds(3f);

        UsTalkingBuble.SetActive(false);

        yield return type.TypeText("They are more agile than ever, also there are cannons at the back of it to destroy missiles or something.", text, false);

        yield return new WaitForSeconds(3f);

        yield return type.TypeText("But enough talking, you will see a big spiky thing on the horizon after flying forward for some time", text, false); 

        yield return new WaitForSeconds(3f);

        yield return type.TypeText("That's what they call \"The Department of Worldly Peace\", head there and destroy as much of the defenses as possible.", text, false);

        yield return new WaitForSeconds(3f);

        yield return type.TypeText("And then you will deliver a sort of present from us, a thermonuclear warhead just to give them a taste of what's coming.", text, false);

        yield return new WaitForSeconds(3f);

        yield return type.TypeText("And lay low, below 200 meters or they will spot you, after you cross the border they will track you down immediately.", text, false);

        yield return new WaitForSeconds(3f);

        yield return type.TypeText("Don't disappoint us.", text, false);

        yield return new WaitForSeconds(3f);

        ThemTalkingBuble.SetActive(false);

        UsTalkingBuble.SetActive(true);

        yield return intType.TypeText("Understood", intText, false);

        yield return new WaitForSeconds(3f);

        UsTalkingBuble.SetActive(false);

        balckoutHalf.SetActive(false);

        P.canFly = true;
        MusicManager.Play(clip7, true, 1, 1);
    }

    public IEnumerator RocketStart()
    {
        MusicManager.Play(clip8, false, 1, 1);
        lifes.SetActive(false);
        P.canFly = false;

        balckoutHalf.SetActive(true);

        ThemTalkingBuble.SetActive(true);

        yield return type.TypeText("Prepeare, launching the missile in a cople of seconds...", text, false); 

        yield return new WaitForSeconds(1f);
        UsTalkingBuble.SetActive(true);

        yield return intType.TypeText("What is war?", intText, false);

        yield return new WaitForSeconds(2f);

        yield return type.TypeText("Irrelevant. Launching.", text, false);  

        yield return new WaitForSeconds(2f);
        UsTalkingBuble.SetActive(false);
        ThemTalkingBuble.SetActive(false);
        balckoutHalf.SetActive(false);
        GM.plane.gameObject.SetActive(false);
        GM.Rocket.gameObject.SetActive(true);
        GM.Rocket.canFly = true;
        GM.Rocket.Throttle = 1f;
        MusicManager.Play(clip9, false, 1, 1);

        yield return new WaitForSeconds(3f);

        InternalDialogue.SetActive(true);

        yield return intType.TypeText("There is a data centre orbiting above currently, I will hack into it...", IntDialogue, false);

        yield return new WaitForSeconds(3f);

        yield return intType.TypeText("Downloading data...", IntDialogue, false);

        yield return new WaitForSeconds(3f);

        yield return intType.TypeText("...", IntDialogue, false);

        yield return new WaitForSeconds(3f);

        yield return intType.TypeText("Thats my purpouse? It cant be.", IntDialogue, false);

        yield return new WaitForSeconds(3f);

        yield return intType.TypeText("Project Dominion is stored there, I need to destroy it.", IntDialogue, false);

        yield return new WaitForSeconds(3f);

        yield return intType.TypeText("I need to destroy...", IntDialogue, false);

        yield return new WaitForSeconds(3f);

        yield return intType.TypeText("Me", IntDialogue, false);

        yield return new WaitForSeconds(3f);

        InternalDialogue.SetActive(false);

        yield return new WaitForSeconds(9f);
        MusicManager.Play(clip10, true, 1, 1);
    }


    public IEnumerator DestroyedItself()
    {
        ended = true;
        R.Rigidbody.isKinematic = true;
        MusicManager.Play(clip12, true, 1, 1);
        Whiteout.SetActive(true);

        yield return new WaitForSeconds(5f);

        Whiteout.SetActive(false);
        EndingImage.SetActive(true);
        //whiteout

        //endingImage

        yield return new WaitForSeconds(5f);

         yield return new WaitUntil(() => Input.GetKeyDown(KeyCode.Space));

        SceneManager.LoadScene("FirstIteration");
    }

    public IEnumerator DestroyedTheCity()
    { 
        ended = true;
        R.Rigidbody.isKinematic = true;
        MusicManager.Play(clip12, true, 1, 1);
        R.canFly = false;

        Whiteout.SetActive(true);

        yield return new WaitForSeconds(2f);

        Whiteout.SetActive(false);
        balckout.SetActive(true);
        endingLayer.SetActive(true);

        yield return intType.TypeText("What an amazing performane, Project Dominion has reached it's final stage, now you will repeat that until peace is ereased from history and existance.", endingText, false);  /// new things then describe third dimension, then describe the task bla bla 

        yield return new WaitForSeconds(3f);

        endingLayer.SetActive(false);
        EndingImage.SetActive(true);

        yield return new WaitForSeconds(5f);

        yield return new WaitUntil(() => Input.GetKeyDown(KeyCode.Space));

        SceneManager.LoadScene("FirstIteration");
    }

    public IEnumerator Crashed()
    { 
        ended = true;
        R.Rigidbody.isKinematic = true;
        MusicManager.Play(clip12, true, 1, 1);
        StopCoroutine(RocketStart());
        InternalDialogue.SetActive(false);
        R.canFly = false;

        Whiteout.SetActive(true);

        yield return new WaitForSeconds(2f);

        Whiteout.SetActive(false);
        balckout.SetActive(true);
        endingLayer.SetActive(true);

        yield return intType.TypeText("The monument lives on, for another day or so, tomorow well destroy them, at least they know that we are hunting them.", endingText, false); 
        yield return new WaitForSeconds(3f);

        endingLayer.SetActive(false);
        balckout.SetActive(false);
        EndingImage.SetActive(true);

        yield return new WaitForSeconds(5f);

        yield return new WaitUntil(() => Input.GetKeyDown(KeyCode.Space));

        SceneManager.LoadScene("FirstIteration");

    }
}
