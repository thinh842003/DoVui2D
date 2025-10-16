using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameController : MonoBehaviour
{
    private int temp_rightCount;

    public float TimeQuestion;
    float temp_TimeQuestion;

    private void Awake()
    {
        temp_TimeQuestion = TimeQuestion;
    }

    // Start is called before the first frame update
    void Start()
    {
        UIManager.Instance.SetTimeText("01 : 00");

        CraeteQuestion();
        StartCoroutine(TimeCountingDown());
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void CraeteQuestion()
    {
        QuestionData questionData = QuestionManager.Instance.GetRandomQuestion();

        if (questionData != null)
        {
            UIManager.Instance.SetQuestionTest(questionData.Question);

            string[] WrongAnswers = new string[] { questionData.WrongAnswer1, questionData.WrongAnswer2, questionData.WrongAnswer3 };

            UIManager.Instance.ShuffleAnswer();

            var temp = UIManager.Instance.temp_Answer;

            if (temp != null && temp.Length > 0)
            {
                int WrongAnswerCount = 0;

                for (int i = 0; i < temp.Length; i++)
                {
                    int answerid = i;

                    if (string.Compare(temp[i].tag, "RightAnswer") == 0)
                    {
                        temp[i].SetAnswerText(questionData.RightAnswer);
                    }
                    else
                    {
                        temp[i].SetAnswerText(WrongAnswers[WrongAnswerCount]);
                        WrongAnswerCount++;
                    }

                    temp[answerid].btn.onClick.RemoveAllListeners();
                    temp[answerid].btn.onClick.AddListener(() => checkRightAnswer(temp[answerid]));
                }
            }
        }
    }

    void checkRightAnswer(AnswerButton answerbutton)
    {
        if (answerbutton.CompareTag("RightAnswer"))
        {
            temp_TimeQuestion = TimeQuestion;
            UIManager.Instance.SetTimeText("00 : " + temp_TimeQuestion);
            
            temp_rightCount++;
            
            if (temp_rightCount == QuestionManager.Instance.Questions.Length)
            {
                UIManager.Instance.temp_Dialog.SetDialogText("Chiến Thắng");
                UIManager.Instance.temp_Dialog.ShowDialogText(true);
                StopAllCoroutines();
                AudioController.Instance.PlaywinSound();
            }else
            {
                CraeteQuestion();
                AudioController.Instance.PlayRightSound();
                Debug.Log("Ban da tra loi dung");
            } 
        }else
        {
            UIManager.Instance.temp_Dialog.SetDialogText("Bạn đã trả lời sai! Thua Cuộc");
            UIManager.Instance.temp_Dialog.ShowDialogText(true);
            StopAllCoroutines();
            AudioController.Instance.PlayloseSound();
            Debug.Log("Ban da tra loi sai");
        }
    }

    IEnumerator TimeCountingDown()
    {
        yield return new WaitForSeconds(1);
        if(temp_TimeQuestion > 0)
        {   
            temp_TimeQuestion--;
            StartCoroutine(TimeCountingDown());
            UIManager.Instance.SetTimeText("00 : " + temp_TimeQuestion);    
        }else
        {
            UIManager.Instance.temp_Dialog.SetDialogText("Hết thời gian trả lời! Thua Cuộc");
            UIManager.Instance.temp_Dialog.ShowDialogText(true);
            StopAllCoroutines();
            AudioController.Instance.PlayloseSound();
        }
    }

    public void Reset()
    {
        AudioController.Instance.StopMusic();
        SceneManager.LoadScene("Gameplay");
    }

    public void ExitGame()
    {
        Application.Quit();
    }
}
