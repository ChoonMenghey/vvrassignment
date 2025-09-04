using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TaskListControl : MonoBehaviour
{
    [SerializeField] private GameObject TaskList;

    [SerializeField] private Button ShowBtn, HideBtn;

    // Start is called before the first frame update

    private void Start()
    {
        // Ensure initial state
        TaskList.SetActive(true);
        ShowBtn.gameObject.SetActive(false);
        HideBtn.gameObject.SetActive(false);

        // Add listeners
        ShowBtn.onClick.AddListener(ShowTaskList);
        HideBtn.onClick.AddListener(HideTaskList);
    }

    public void ShowTaskList()
    {
        TaskList.SetActive(true);
        ShowBtn.gameObject.SetActive(false);
        HideBtn.gameObject.SetActive(true);
    }

    public void HideTaskList()
    {
        TaskList.SetActive(false);
        ShowBtn.gameObject.SetActive(true);
        HideBtn.gameObject.SetActive(false);
    }
}
