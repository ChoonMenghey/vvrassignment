using UnityEngine;
using UnityEngine.XR;

public class TaskListUI : MonoBehaviour
{
    public GameObject taskListPanel;
    private bool isVisible = false;

    private void Update()
    {
        InputDevice rightHand = InputDevices.GetDeviceAtXRNode(XRNode.RightHand);

        bool aButtonPressed = false;
        if(rightHand.TryGetFeatureValue(CommonUsages.primaryButton, out aButtonPressed) && aButtonPressed)
        {
            if (!isVisible)
            {
                ShowUI();
            }
            else
            {
                HideUI();
            }
            isVisible = !isVisible;
        }
    }

    void ShowUI()
    {
        taskListPanel.SetActive(true);
    }

    void HideUI()
    {
        taskListPanel.SetActive(false);
    }
}
