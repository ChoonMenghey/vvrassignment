using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class CheckTaskList : MonoBehaviour
{
    public TextMeshProUGUI[] taskTexts;

    public void CompleteTask(int index)
    {
        if(index>= 0 && index < taskTexts.Length)
        {
            taskTexts[index].color = Color.green;
        }
    }
}