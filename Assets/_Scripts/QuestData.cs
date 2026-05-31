using System;
using UnityEngine;

[CreateAssetMenu(fileName = "NewQuest", menuName = "Quests/QuestData")]
public class QuestData : ScriptableObject
{
    [SerializeField] private string questId;

    public string questName = "New Quest";
    [TextArea(2, 6)] public string description;

    public QuestGoal[] goals = new QuestGoal[0];

    [Header("Rewards")]
    public ItemData[] rewardItems = new ItemData[0];
    public int[] rewardAmounts = new int[0];
    [Min(0)] public int rewardExp;

    public string QuestId => string.IsNullOrWhiteSpace(questId) ? name : questId;
    public string DisplayName => string.IsNullOrWhiteSpace(questName) ? name : questName;

    private void OnValidate()
    {
        if (string.IsNullOrWhiteSpace(questName))
        {
            questName = name;
        }

        if (goals != null)
        {
            foreach (QuestGoal goal in goals)
            {
                if (goal != null && goal.requiredAmount < 1)
                {
                    goal.requiredAmount = 1;
                }
            }
        }

        if (rewardItems == null)
        {
            rewardItems = new ItemData[0];
        }

        if (rewardAmounts == null || rewardAmounts.Length != rewardItems.Length)
        {
            Array.Resize(ref rewardAmounts, rewardItems.Length);
        }

        for (int i = 0; i < rewardAmounts.Length; i++)
        {
            if (rewardAmounts[i] < 1)
            {
                rewardAmounts[i] = 1;
            }
        }

        if (rewardExp < 0)
        {
            rewardExp = 0;
        }
    }
}
