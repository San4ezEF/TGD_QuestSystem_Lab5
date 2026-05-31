using TMPro;
using UnityEngine;

public class ExperienceCounterUI : MonoBehaviour
{
    [SerializeField] private TMP_Text experienceText;
    [SerializeField] private string label = "EXP";

    private void Awake()
    {
        if (experienceText == null)
        {
            experienceText = GetComponent<TMP_Text>();
        }
    }

    private void OnEnable()
    {
        GameEvents.ExperienceChanged += UpdateExperienceText;

        int currentExperience = PlayerExperience.Instance != null
            ? PlayerExperience.Instance.Experience
            : 0;

        UpdateExperienceText(currentExperience);
    }

    private void OnDisable()
    {
        GameEvents.ExperienceChanged -= UpdateExperienceText;
    }

    private void UpdateExperienceText(int experience)
    {
        if (experienceText == null)
        {
            return;
        }

        experienceText.text = $"{label}: {experience}";
    }
}
