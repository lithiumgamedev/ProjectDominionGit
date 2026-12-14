using System.Collections;
using TMPro;
using UnityEngine;

public class TextType : MonoBehaviour
{
    public TextAsset textFile;
    public float typingSpeed = 0.05f;
    public float linePause = 0.7f;
    public Vector2 PitchRange = new Vector2(0.4f, 1.2f);
    public int soundEveryAmountOfLetters = 2;
    public bool readLinePerLine = false;
    //public bool ceo = false;

    private Coroutine typingCoroutine;
    public AudioSource AS;
    public AudioClip AC;
    private string text;
    /*public GameManager GM;
    public void GetValues(GameManager manager)
    {
        textDisplay = manager.endingText;
        GM = manager;
        GM.black.SetActive(false);
        GM.elevatorCanavas.SetActive(true);
        textDisplay.gameObject.SetActive(true);
    }*/
    public IEnumerator TypeText(string txt, TextMeshProUGUI textDisplay, bool isAdditive, bool startNewLine = false)
    {
        text = txt;

        if (!isAdditive)
        {
            textDisplay.text = "";
        }

        if (startNewLine)
        {
            textDisplay.text += "\n";
        }

        if (isAdditive)
        {
            textDisplay.text += " ";
        }

        string[] lines = text.Split('\n');

        for (int i = 0; i < lines.Length; i++)
        {
            if (readLinePerLine && !isAdditive)
            {
                textDisplay.text = "";
            }

            int charCount = 0;

            foreach (char c in lines[i])
            {
                textDisplay.text += c;

                if (c != ' ')
                {
                    charCount++;

                    if (charCount % soundEveryAmountOfLetters == 0)
                    {
                        AS.pitch = Random.Range(PitchRange.x, PitchRange.y);
                        AS.PlayOneShot(AC);
                    }

                    yield return new WaitForSeconds(typingSpeed);
                }
            }

            if (i < lines.Length - 1)
            {
                if (!readLinePerLine)
                {
                    textDisplay.text += "\n";
                }

                yield return new WaitForSeconds(linePause);
            }
        }
    }

    public void DisableText(TextMeshProUGUI textDisplay)
    {
        textDisplay.text = "";
        text = "";
    }
}
