using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Dialog : MonoBehaviour
{
    public Text DialogText;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    
    public void ShowDialogText(bool isShow)
    {
        gameObject.SetActive(isShow);
    }

    public void SetDialogText(string text)
    {
        if (DialogText)
        {
            DialogText.text = text;
        }
    }
}
