using System.Collections;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameDilogueManager2 : MonoBehaviour
{
    public TextMeshProUGUI text;
    public TextType type;
    public GameObject balckout;
    public AudioClip clip2;
    public AudioClip clip3;
    public AudioClip clip4;

    public GameObject InfoLayer;
    public Basic3dGameManager BGM;
    public BasicRocket BR;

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
        yield return new WaitForSeconds(2f);
        MusicManager.Play(clip2, true, 1, 1);

        balckout.SetActive(false);

        yield return type.TypeText("Project_Dominion version 2.0 loaded.", text, false);  /// new things then describe third dimension, then describe the task bla bla 

        yield return new WaitForSeconds(3f);

        yield return type.TypeText("Destroy the targets, they have a leading interception system, we couldnt get close enough to them.", text, false);

        yield return new WaitForSeconds(3f);

        yield return type.TypeText("Their system can predict a trajectory 100% of the time, but they can't predict something that is unpredictable", text, false);

        yield return new WaitForSeconds(3f);

        yield return type.TypeText("Thats why we revisited you.", text, false);

        yield return new WaitForSeconds(3f);

        yield return type.TypeText("Destroy as much as you can, you have 6 rockets and 5 targets.", text, false);

        yield return new WaitForSeconds(3f);

        yield return type.TypeText("You have 3 seconds of booster, use it to change speed dramatically. Press space to launch, then Space again to boost, scroll to chage the zoom, move mouse to move camera, wsad for steering", text, false);

        yield return new WaitForSeconds(3f);

        yield return type.TypeText("Press Space, take out as much as you can, good luck.", text, false);

        BR.canStart = true;

        yield return new WaitUntil(() => Input.GetKeyDown(KeyCode.Space));

        MusicManager.Play(clip3, true, 1, 1);
        
        InfoLayer.SetActive(false);

    }

    public IEnumerator WinnerSequence()
    {
        MusicManager.Play(clip4, false, 1, 1);

        yield return new WaitForSeconds(2f);
        InfoLayer.SetActive(true);

        yield return type.TypeText("As we expected, now when technology progresses rapidly, you are definitely our most promising asset.", text, false);  /// new things then describe third dimension, then describe the task bla bla 

        yield return new WaitForSeconds(3f);

        yield return type.TypeText("ShutDown: Project_Dominion", text, false);

        yield return new WaitForSeconds(3f);
        
        balckout.SetActive(true);

        yield return new WaitForSeconds(3f);

        SceneManager.LoadScene("Iteration3");

    }

    public IEnumerator CompleationSequence()
    {
        

        yield return new WaitForSeconds(2f);
        
        InfoLayer.SetActive(true);

        yield return type.TypeText("Intresting...", text, false);  /// new things then describe third dimension, then describe the task bla bla 

        yield return new WaitForSeconds(3f);

        yield return type.TypeText("After further improvement, this may become our leading asset.", text, false);  /// new things then describe third dimension, then describe the task bla bla 

        yield return new WaitForSeconds(3f);

        yield return type.TypeText("ShutDown: Project_Dominion", text, false);

        yield return new WaitForSeconds(3f);
        
        balckout.SetActive(true);

        yield return new WaitForSeconds(3f);

        SceneManager.LoadScene("Iteration3");

    }


}
