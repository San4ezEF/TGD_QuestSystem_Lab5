using System;
using UnityEngine;

public static class GameEvents
{
    public static event Action<ItemData, int> ItemCollected;
    public static event Action<string> EnemyKilled;
    public static event Action<string> NpcTalkedTo;

    public static event Action<QuestData> QuestStarted;
    public static event Action<QuestData> QuestCompleted;
    public static event Action<QuestData, int, int> QuestGoalProgressChanged;
    public static event Action QuestLogChanged;
    public static event Action<int> ExperienceChanged;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStaticEvents()
    {
        ItemCollected = null;
        EnemyKilled = null;
        NpcTalkedTo = null;
        QuestStarted = null;
        QuestCompleted = null;
        QuestGoalProgressChanged = null;
        QuestLogChanged = null;
        ExperienceChanged = null;
    }

    public static void RaiseItemCollected(ItemData item, int amount)
    {
        if (item == null || amount <= 0)
        {
            return;
        }

        ItemCollected?.Invoke(item, amount);
    }

    public static void RaiseEnemyKilled(string enemyTag)
    {
        if (string.IsNullOrWhiteSpace(enemyTag))
        {
            return;
        }

        EnemyKilled?.Invoke(enemyTag);
    }

    public static void RaiseNpcTalkedTo(string npcId)
    {
        if (string.IsNullOrWhiteSpace(npcId))
        {
            return;
        }

        NpcTalkedTo?.Invoke(npcId);
    }

    public static void RaiseQuestStarted(QuestData quest)
    {
        if (quest == null)
        {
            return;
        }

        QuestStarted?.Invoke(quest);
        QuestLogChanged?.Invoke();
    }

    public static void RaiseQuestCompleted(QuestData quest)
    {
        if (quest == null)
        {
            return;
        }

        QuestCompleted?.Invoke(quest);
        QuestLogChanged?.Invoke();
    }

    public static void RaiseQuestGoalProgressChanged(QuestData quest, int goalIndex, int currentAmount)
    {
        if (quest == null)
        {
            return;
        }

        QuestGoalProgressChanged?.Invoke(quest, goalIndex, currentAmount);
        QuestLogChanged?.Invoke();
    }

    public static void RaiseQuestLogChanged()
    {
        QuestLogChanged?.Invoke();
    }

    public static void RaiseExperienceChanged(int experience)
    {
        ExperienceChanged?.Invoke(Mathf.Max(0, experience));
    }
}
