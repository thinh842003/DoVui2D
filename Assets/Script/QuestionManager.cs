using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System.Linq;

public class QuestionManager : MonoBehaviour
{
    public static QuestionManager Instance;

    public QuestionData[] Questions;

    List<QuestionData> temp_Questions;

    QuestionData current_Question;

    public QuestionData Current_Question { get => current_Question; set => current_Question = value; }

    private void Awake()
    {
        temp_Questions = Questions.ToList();

        MakeSingleton();
    }

    public QuestionData GetRandomQuestion()
    {
        if(temp_Questions != null && temp_Questions.Count > 0)
        {
            int randIndex = Random.Range(0, temp_Questions.Count);

            current_Question = temp_Questions[randIndex];

            temp_Questions.RemoveAt(randIndex);    
        }

        return current_Question;
    }

    public void MakeSingleton()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
}
