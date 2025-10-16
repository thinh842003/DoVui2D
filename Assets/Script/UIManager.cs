using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    public Text timeText;

    public Text questionText;

    public Dialog temp_Dialog;

    public AnswerButton[] temp_Answer;

    private void Awake()
    {
        MakeSingleton();
    }

    public void SetTimeText(string text)
    {
        if (timeText)
        {
            timeText.text = text;
        }
    }

    public void SetQuestionTest(string text)
    {
        if (questionText)
        {
            questionText.text = text;
        }
    }

    public void ShuffleAnswer()
    {
        if (temp_Answer != null && temp_Answer.Length > 0)
        {
            for (int i = 0; i < temp_Answer.Length; i++)
            {
                if (temp_Answer[i])
                {
                    temp_Answer[i].tag = "Untagged";
                }
            }
            int randIndex = Random.Range(0, temp_Answer.Length);

            if (temp_Answer[randIndex])
            {
                temp_Answer[randIndex].tag = "RightAnswer";
            }

        }
    }

    public void MakeSingleton()
    {
        if(Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
}
