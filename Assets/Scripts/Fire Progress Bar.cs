using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FireProgressBar : MonoBehaviour
{
    [SerializeField] private Slider slider;
    [SerializeField] private TMP_Text percentageText;
    [SerializeField] private GameObject fireImage;
    [SerializeField] private GameObject successText;

    private Fire[] allFires;
    private Vector3 originalScale;
    private bool hasShownSuccess = false;

    public TextMeshProUGUI taskTexts;

    void Awake()
    {
        if (slider == null)
            slider = GetComponent<Slider>();

        allFires = FindObjectsOfType<Fire>();

        slider.minValue = 0;
        slider.maxValue = 1;

        if (fireImage != null)
            originalScale = fireImage.transform.localScale; // Save original size

        if (successText != null)
            successText.SetActive(false);
    }

    void Update()
    {
        allFires = FindObjectsOfType<Fire>(); // refresh if fires spawn/destroy
        float totalIntensity = 0f;

        foreach (var fire in allFires)
        {
            if (fire.isActiveAndEnabled)
                totalIntensity += fire.GetIntensity();
        }

        float normalized = (allFires.Length > 0) ? totalIntensity / allFires.Length : 0f;

        // Update slider
        slider.value = normalized;

        // Update percentage text
        if (percentageText != null)
            percentageText.text = Mathf.RoundToInt(normalized * 100f) + "%";

        // 🔥 Update fire image scale (relative to original size)
        if (fireImage != null)
        {
            Vector3 targetScale = originalScale * normalized;
            fireImage.transform.localScale = targetScale;
        }

        //  Show congratulations text ONCE when all fires are extinguished
        if (normalized <= 0f && !hasShownSuccess)
        {
            hasShownSuccess = true;
            if (successText != null)
            {
                successText.SetActive(true);
                taskTexts.color = Color.green;
            }

        }
    }
}
