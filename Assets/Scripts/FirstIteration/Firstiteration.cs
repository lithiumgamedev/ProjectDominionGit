
using System.Collections;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class Firstiteration : MonoBehaviour
{
    public TextMeshProUGUI text;
    public TextType type;

    public GameObject InfoLayer;
    public RadarGameManager RGM;

    public AudioClip clip1;

    public bool radar1;
    public bool started;

    bool isFloorOn;
    float timer;

    public float timePeriods = 0.5f;

    void Start()
    {
        StartCoroutine(RadarSequence());
    }

    void Update()
    {
        if (!started)BlinkText();
    }

    IEnumerator RadarSequence()
    {
        MusicManager.Play(clip1, true, 1);
        yield return new WaitUntil(() => Input.GetKeyDown(KeyCode.Return));
        
        InfoLayer.SetActive(false);

        yield return new WaitForSeconds(2f);
        started = true;

        yield return type.TypeText(" /Initialized, loading...", text, false);

        yield return new WaitForSeconds(3f);

        yield return type.TypeText("/Calibration ongoing, press: \"D\"", text, true, true);

        yield return new WaitUntil(() => Input.GetKeyDown(KeyCode.D));

        yield return type.TypeText("/Correct, \"D\" corresponds to: steer right.", text, true, true);

        yield return new WaitForSeconds(1f);

        yield return type.TypeText("/Calibration ongoing, press: \"A\"", text, true, true);

        yield return new WaitUntil(() => Input.GetKeyDown(KeyCode.A));

        yield return type.TypeText("/Correct, \"A\" corresponds to: steer left.", text, true, true);

        yield return new WaitForSeconds(1f);

        yield return type.TypeText("/Calibration ongoing, press: \"Space\"", text, true, true);

        yield return new WaitUntil(() => Input.GetKeyDown(KeyCode.Space));

        yield return type.TypeText("/Correct, \"Space\" corresponds to: launch, detonate.", text, true, true);

        yield return new WaitForSeconds(1f);

        yield return type.TypeText("/Calibration complete.", text, true, true);

        yield return new WaitForSeconds(1f);

        yield return type.TypeText("/Task: Eliminate the target under the fuel limit.", text, true, true);

        yield return new WaitForSeconds(3f);

        RGM.timer.gameObject.SetActive(true);
        RGM.time = RGM.timeLimit;
        RGM.screen.SetActive(false);
        RGM.pr.canstart = true;

        yield return new WaitUntil(() => RGM.metaCompletionCount == 1);

        RGM.timer.gameObject.SetActive(false);
        RGM.time = RGM.timeLimit;
        RGM.screen.SetActive(true);
        RGM.pr.canstart = false;

        yield return new WaitForSeconds(1f);
        
        yield return type.TypeText("/Task: Eliminate the target under the fuel limit, avoid enemy interceptors.", text, true, true);

        yield return new WaitForSeconds(3f);

        RGM.timer.gameObject.SetActive(true);
        RGM.time = RGM.timeLimit;
        RGM.screen.SetActive(false);
        RGM.pr.canstart = true;

        yield return new WaitUntil(() => RGM.metaCompletionCount == 2);

        RGM.timer.gameObject.SetActive(false);
        RGM.time = RGM.timeLimit;
        RGM.screen.SetActive(true);
        RGM.pr.canstart = false;
        yield return new WaitForSeconds(2f);

        yield return type.TypeText("/taskkill project_dominion", text, true, true);

        yield return new WaitForSeconds(4f);

        text.text = "";

        yield return new WaitForSeconds(4f);
        //images
        yield return new WaitForSeconds(4f);

        text.text = " /Updating.";
        yield return new WaitForSeconds(1f);
        text.text = " /Updating..";
        yield return new WaitForSeconds(1f);
        text.text = " /Updating...";
        yield return new WaitForSeconds(1f);
        text.text = " /Updating.";
        yield return new WaitForSeconds(1f);
        text.text = " /Updating..";
        yield return new WaitForSeconds(1f);
        text.text = " /Updating...";
        yield return new WaitForSeconds(1f);
        text.text = " /Updating.";
        yield return new WaitForSeconds(1f);
        text.text = " /Updating..";
        yield return new WaitForSeconds(1f);
        text.text = " /Updating...";
        yield return new WaitForSeconds(1f);
        text.text = " /Updating.";
        yield return new WaitForSeconds(1f);
        text.text = "";
        SceneManager.LoadScene("Iteration2");
    }

    void BlinkText()
    {
        timer += Time.deltaTime;

        if (timer >= timePeriods)
        {
            text.text = isFloorOn ? " /" : " /_";
            isFloorOn = !isFloorOn;
            timer = 0;
        }
    }
    // thank you organisators of this jam, thats a great improvement that i made to my code, i actually checked how to write this kind
    // of code, above is written with what i've learned and below is what i initally wrote (:
    /*    public TextMeshProUGUI text;
    public float timer;
    public float timePeriods;
    public bool isFloorOn;
    public float otherTimer;
    public bool isGameStarted;
    public GameObject InfoLayer;
    public RadarGameManager RGM;
    public TextType type;
    bool started;
    bool started2;
    bool started3;
    bool started4;
    bool started5;
    bool started6;
    bool started7;
    bool started8;
    bool started9;
    public bool started10;
    bool Dpressed;
    bool Apressed;
    bool SpacePressed;
    public bool radar1;

    public void Start()
    {
        timer = 0;
        otherTimer = 0;
        if (radar1)
        {
            StartCoroutine(type.TypeText("                                                                                /Task: Reach the target under the time limit.", text, true));
        }
    }
    public void Update()
    {
        if(radar1)
        {
            Radar1();
            return;
        }
        if (isGameStarted)
        {
            Sequence();
            return;
        }
        timer += Time.deltaTime;
        if (timer > timePeriods)
        {
            if (isFloorOn == true)
            {
                text.text = new string("/");
                isFloorOn = false;
                timer = 0;
            }
            else
            {
                text.text = new string("/_");
                isFloorOn = true;
                timer = 0;
            }
        }

        if (Input.GetKeyDown(KeyCode.Return))
        {
            isGameStarted = true; 
            InfoLayer.SetActive(false); //maby animation would be git and make the text vector end then import as graphics
        }
    }
    private void Sequence()
    {
        if (otherTimer > 4)
        {
            // wite the shi
            if(started == false)
            {
                StartCoroutine(type.TypeText("/Initialized, loading...", text, false));
                started = true;
            }
            Sequence1();
            return;
        }
        timer += Time.deltaTime;
        if (timer > timePeriods)
        {
            if (isFloorOn == true)
            {
                text.text = new string("/");
                isFloorOn = false;
                timer = 0;
                otherTimer += 1;
            }
            else
            {
                text.text = new string("/_");
                isFloorOn = true;
                timer = 0;
                otherTimer += 1;
            }
        }
    }

    private void Sequence1()
    {
        if (otherTimer > 16)
        {
            if(started2 == false)
            {
                StartCoroutine(type.TypeText("                                                                                  /Callibration ongoing, press: \"D\" ", text, true));
                started2 = true;
            }
            Sequence2();
            return;
        }
        timer += Time.deltaTime;
        if (timer > timePeriods)
        {
            if (isFloorOn == true)
            {
                if(otherTimer > 8)
                {
                    text.text = new string("/Initialized, loading.. ");
                }
                isFloorOn = false;
                timer = 0;
                otherTimer += 1;
            }
            else
            {
                if(otherTimer > 8)
                {
                    text.text = new string("/Initialized, loading...");
                }
                isFloorOn = true;
                timer = 0;
                otherTimer += 1;
            }
        }
    }
    void Sequence2()
    {
        if (otherTimer > 20)
        {
            if(started4 == false)
            {
                StartCoroutine(type.TypeText("                                                                                        /Callibration ongoing, press: \"A\" ", text, true));
                started4 = true;
            }
            Sequence3();
            return;
        }
        if(Input.GetKeyDown(KeyCode.D))
        {
            Dpressed = true;
        }
        if (Dpressed)
        {
            if(started3 == false)
            {
                StartCoroutine(type.TypeText("                                                                                          /Correct, \"D\" corresponds to: steer right.", text, true));
                started3 = true;            
            }
            timer += Time.deltaTime;
        if (timer > timePeriods)
        {
            if (isFloorOn == true)
            {
                isFloorOn = false;
                timer = 0;
                otherTimer += 1;
            }
            else
            {
                isFloorOn = true;
                timer = 0;
                otherTimer += 1;
            }
        }
        }
            
    }
    void Sequence3()
    {
        if (otherTimer > 24)
        {
            if(started6 == false)
            {
                StartCoroutine(type.TypeText("                                                                                  /Callibration ongoing, press: \"Space\" ", text, true));
                started6 = true;
            }
            Sequence4();
            return;
        }
        if(Input.GetKeyDown(KeyCode.A))
        {
            Apressed = true;
        }
        if (Apressed)
        {
            if(started5 == false)
            {
                StartCoroutine(type.TypeText("                                                                                        /Correct, \"A\" corresponds to: steer left.", text, true));
                started5 = true;            
            }
            timer += Time.deltaTime;
        if (timer > timePeriods)
        {
            if (isFloorOn == true)
            {
                isFloorOn = false;
                timer = 0;
                otherTimer += 1;
            }
            else
            {
                isFloorOn = true;
                timer = 0;
                otherTimer += 1;
            }
        }
        }
            
    }
    void Sequence4()
    {
        if (otherTimer > 28)
        {
            if(started8 == false)
            {
                StartCoroutine(type.TypeText("                                                                                /Callibration compleate.", text, true));
                started8 = true;
            }
            Sequence5();
            return;
        }
        if(Input.GetKeyDown(KeyCode.Space))
        {
            SpacePressed = true;
        }
        if (SpacePressed)
        {
            if(started7 == false)
            {
                StartCoroutine(type.TypeText("                                                                                        /Correct, \"Space\" corresponds to: launch, detonate.", text, true));
                started7 = true;            
            }
            timer += Time.deltaTime;
        if (timer > timePeriods)
        {
            if (isFloorOn == true)
            {
                isFloorOn = false;
                timer = 0;
                otherTimer += 1;
            }
            else
            {
                isFloorOn = true;
                timer = 0;
                otherTimer += 1;
            }
        }
        }
            
    }

    void Sequence5()
    {
        if (otherTimer > 36)
        {
            if(started9 == false)
            {
                StartGame();
                started9 = true;
            }
            return;
        }
        timer += Time.deltaTime;
        if (timer > timePeriods)
        {
            if (isFloorOn == true)
            {
                isFloorOn = false;
                timer = 0;
                otherTimer += 1;
            }
            else
            {
                isFloorOn = true;
                timer = 0;
                otherTimer += 1;
            }
        }
            
    }

    void StartGame()
    {
        SceneManager.LoadScene("Radar1");
    }

    public void Radar1()
    {
        if (otherTimer > 8)
        {
            if(started10 == false)
            {
                RGM.StartRadar1();  //anim
                started10 = true;
            }
            return;
        }
        timer += Time.deltaTime;
        if (timer > timePeriods)
        {
            if (isFloorOn == true)
            {
                isFloorOn = false;
                timer = 0;
                otherTimer += 1;
            }
            else
            {
                isFloorOn = true;
                timer = 0;
                otherTimer += 1;
            }
        }
    }*/ // yeah im cryin
}
