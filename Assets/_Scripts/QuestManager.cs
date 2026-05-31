using System;
using System.Collections.Generic;
using UnityEngine;

public class QuestManager : MonoBehaviour
{
    public static QuestManager Instance { get; private set; }

    [Header("Quest Catalog")]
    [SerializeField] private List<QuestData> availableQuests = new List<QuestData>();

    [Header("Runtime Options")]
    [SerializeField] private bool dontDestroyOnLoad = true;
    [SerializeField] private bool grantItemRewards = true;
    [SerializeField] private Inventory rewardInventory;

    private readonly List<QuestData> activeQuests = new List<QuestData>();
    private readonly List<QuestData> completedQuests = new List<QuestData>();
    private readonly Dictionary<QuestData, int[]> goalProgress = new Dictionary<QuestData, int[]>();

    public IReadOnlyList<QuestData> AvailableQuests => availableQuests;
    public IReadOnlyList<QuestData> ActiveQuests => activeQuests;
    public IReadOnlyList<QuestData> CompletedQuests => completedQuests;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetSingleton()
    {
        Instance = null;
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        if (dontDestroyOnLoad)
        {
            DontDestroyOnLoad(gameObject);
        }
    }

    private void OnEnable()
    {
        if (Instance != this)
        {
            return;
        }

        GameEvents.ItemCollected += HandleItemCollected;
        GameEvents.EnemyKilled += HandleEnemyKilled;
        GameEvents.NpcTalkedTo += HandleNpcTalkedTo;
    }

    private void OnDisable()
    {
        GameEvents.ItemCollected -= HandleItemCollected;
        GameEvents.EnemyKilled -= HandleEnemyKilled;
        GameEvents.NpcTalkedTo -= HandleNpcTalkedTo;
    }

    public bool StartQuest(QuestData quest)
    {
        if (quest == null)
        {
            Debug.LogWarning("QuestManager.StartQuest was called with null quest.", this);
            return false;
        }

        if (activeQuests.Contains(quest) || completedQuests.Contains(quest))
        {
            return false;
        }

        if (quest.goals == null || quest.goals.Length == 0)
        {
            Debug.LogWarning($"Quest '{quest.DisplayName}' has no goals and cannot be started.", this);
            return false;
        }

        activeQuests.Add(quest);
        goalProgress[quest] = new int[quest.goals.Length];

        Debug.Log($"Quest started: {quest.DisplayName}", this);
        GameEvents.RaiseQuestStarted(quest);
        return true;
    }

    public bool IsQuestActive(QuestData quest)
    {
        return quest != null && activeQuests.Contains(quest);
    }

    public bool IsQuestCompleted(QuestData quest)
    {
        return quest != null && completedQuests.Contains(quest);
    }

    public int GetGoalProgress(QuestData quest, int goalIndex)
    {
        if (quest == null || goalIndex < 0)
        {
            return 0;
        }

        if (!goalProgress.TryGetValue(quest, out int[] progress) || goalIndex >= progress.Length)
        {
            return 0;
        }

        return progress[goalIndex];
    }

    public string GetGoalProgressText(QuestData quest, int goalIndex)
    {
        if (quest == null || quest.goals == null || goalIndex < 0 || goalIndex >= quest.goals.Length)
        {
            return string.Empty;
        }

        QuestGoal goal = quest.goals[goalIndex];
        if (goal == null)
        {
            return string.Empty;
        }

        int current = GetGoalProgress(quest, goalIndex);
        int required = Mathf.Max(1, goal.requiredAmount);
        return $"{goal.GetDisplayName()}: {current}/{required}";
    }

    public void OnItemCollected(ItemData item, int amount)
    {
        HandleItemCollected(item, amount);
    }

    public void OnEnemyKilled(string enemyTag)
    {
        HandleEnemyKilled(enemyTag);
    }

    public void OnTalkToNPC(string npcId)
    {
        HandleNpcTalkedTo(npcId);
    }

    [ContextMenu("Start All Available Quests")]
    private void StartAllAvailableQuests()
    {
        foreach (QuestData quest in availableQuests)
        {
            StartQuest(quest);
        }
    }

    [ContextMenu("Reset Runtime Quest State")]
    private void ResetRuntimeQuestState()
    {
        activeQuests.Clear();
        completedQuests.Clear();
        goalProgress.Clear();
        GameEvents.RaiseQuestLogChanged();
    }

    private void HandleItemCollected(ItemData item, int amount)
    {
        if (item == null || amount <= 0)
        {
            return;
        }

        UpdateProgress(goal => goal.MatchesItem(item), amount);
    }

    private void HandleEnemyKilled(string enemyTag)
    {
        if (string.IsNullOrWhiteSpace(enemyTag))
        {
            return;
        }

        UpdateProgress(goal => goal.MatchesEnemy(enemyTag), 1);
    }

    private void HandleNpcTalkedTo(string npcId)
    {
        if (string.IsNullOrWhiteSpace(npcId))
        {
            return;
        }

        UpdateProgress(goal => goal.MatchesNpc(npcId), 1);
    }

    private void UpdateProgress(Func<QuestGoal, bool> condition, int increment)
    {
        for (int questIndex = activeQuests.Count - 1; questIndex >= 0; questIndex--)
        {
            QuestData quest = activeQuests[questIndex];
            if (quest == null || quest.goals == null)
            {
                continue;
            }

            if (!goalProgress.TryGetValue(quest, out int[] progress))
            {
                continue;
            }

            bool updated = false;

            for (int goalIndex = 0; goalIndex < quest.goals.Length; goalIndex++)
            {
                QuestGoal goal = quest.goals[goalIndex];
                if (goal == null || !condition(goal))
                {
                    continue;
                }

                int requiredAmount = Mathf.Max(1, goal.requiredAmount);
                int newValue = Mathf.Min(progress[goalIndex] + increment, requiredAmount);
                if (newValue == progress[goalIndex])
                {
                    continue;
                }

                progress[goalIndex] = newValue;
                updated = true;
                GameEvents.RaiseQuestGoalProgressChanged(quest, goalIndex, newValue);
            }

            if (updated)
            {
                TryCompleteQuest(quest);
            }
        }
    }

    private void TryCompleteQuest(QuestData quest)
    {
        if (quest == null || !goalProgress.TryGetValue(quest, out int[] progress))
        {
            return;
        }

        for (int i = 0; i < quest.goals.Length; i++)
        {
            QuestGoal goal = quest.goals[i];
            if (goal == null || progress[i] < Mathf.Max(1, goal.requiredAmount))
            {
                return;
            }
        }

        CompleteQuest(quest);
    }

    private void CompleteQuest(QuestData quest)
    {
        activeQuests.Remove(quest);
        goalProgress.Remove(quest);

        if (!completedQuests.Contains(quest))
        {
            completedQuests.Add(quest);
        }

        if (grantItemRewards)
        {
            GrantItemRewards(quest);
        }

        if (quest.rewardExp > 0)
        {
            Debug.Log($"Quest reward EXP: {quest.rewardExp}", this);
        }

        Debug.Log($"Quest completed: {quest.DisplayName}", this);
        GameEvents.RaiseQuestCompleted(quest);
    }

    private void GrantItemRewards(QuestData quest)
    {
        if (quest.rewardItems == null || quest.rewardItems.Length == 0)
        {
            return;
        }

        if (rewardInventory == null)
        {
            rewardInventory = FindObjectOfType<Inventory>();
        }

        if (rewardInventory == null)
        {
            Debug.LogWarning($"Quest '{quest.DisplayName}' has item rewards, but no Inventory was found.", this);
            return;
        }

        int rewardCount = Mathf.Min(quest.rewardItems.Length, quest.rewardAmounts.Length);
        for (int i = 0; i < rewardCount; i++)
        {
            ItemData item = quest.rewardItems[i];
            int amount = Mathf.Max(1, quest.rewardAmounts[i]);
            rewardInventory.AddItem(item, amount, false);
        }
    }
}
