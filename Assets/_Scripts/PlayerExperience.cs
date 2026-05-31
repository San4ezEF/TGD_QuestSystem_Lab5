using UnityEngine;

public class PlayerExperience : MonoBehaviour
{
    public static PlayerExperience Instance { get; private set; }

    [SerializeField, Min(0)] private int experience;

    public int Experience => experience;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetSingleton()
    {
        Instance = null;
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }

        Instance = this;
    }

    private void OnEnable()
    {
        GameEvents.QuestCompleted += HandleQuestCompleted;
    }

    private void OnDisable()
    {
        GameEvents.QuestCompleted -= HandleQuestCompleted;
    }

    public void AddExperience(int amount)
    {
        if (amount <= 0)
        {
            return;
        }

        experience += amount;
        GameEvents.RaiseExperienceChanged(experience);
    }

    public void ResetExperience()
    {
        experience = 0;
        GameEvents.RaiseExperienceChanged(experience);
    }

    private void Start()
    {
        GameEvents.RaiseExperienceChanged(experience);
    }

    private void HandleQuestCompleted(QuestData quest)
    {
        if (quest == null)
        {
            return;
        }

        AddExperience(quest.rewardExp);
    }
}
