using System.Text;
using TMPro;
using UnityEngine;

public class QuestEntryUI : MonoBehaviour
{
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private TMP_Text progressText;

    private void Awake()
    {
        AutoBindTexts();
    }

    public void SetQuest(QuestData quest, QuestManager questManager)
    {
        AutoBindTexts();

        if (titleText != null)
        {
            titleText.text = quest != null ? quest.DisplayName : string.Empty;
        }

        if (progressText != null)
        {
            progressText.text = BuildProgressText(quest, questManager);
        }
    }

    private string BuildProgressText(QuestData quest, QuestManager questManager)
    {
        if (quest == null || questManager == null || quest.goals == null)
        {
            return string.Empty;
        }

        StringBuilder builder = new StringBuilder();
        for (int i = 0; i < quest.goals.Length; i++)
        {
            string line = questManager.GetGoalProgressText(quest, i);
            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            if (builder.Length > 0)
            {
                builder.AppendLine();
            }

            builder.Append(line);
        }

        return builder.ToString();
    }

    private void AutoBindTexts()
    {
        if (titleText == null)
        {
            Transform title = transform.Find("Title");
            if (title != null)
            {
                titleText = title.GetComponent<TMP_Text>();
            }
        }

        if (progressText == null)
        {
            Transform progress = transform.Find("Progress");
            if (progress != null)
            {
                progressText = progress.GetComponent<TMP_Text>();
            }
        }
    }
}
