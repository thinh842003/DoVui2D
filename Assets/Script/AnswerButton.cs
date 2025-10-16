using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class AnswerButton : MonoBehaviour
{
    public Text AnswerText;

    public Button btn;

    public void SetAnswerText(string text)
    {
        if (AnswerText)
        {
            AnswerText.text = text;
        }
    }
}
