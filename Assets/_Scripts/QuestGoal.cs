using System;
using UnityEngine;

[Serializable]
public class QuestGoal
{
    public enum GoalType
    {
        CollectItem,
        KillEnemy,
        TalkToNPC
    }

    public GoalType type = GoalType.CollectItem;

    [Min(1)] public int requiredAmount = 1;

    [Header("Collect Item")]
    public ItemData requiredItem;

    [Header("Kill Enemy")]
    [Tooltip("Must match Enemy.enemyType or the enemy tag string sent through GameEvents.")]
    public string enemyTag;

    [Header("Talk To NPC")]
    [Tooltip("Must match QuestGiver.npcId or the NPC id sent through GameEvents.")]
    public string npcId;

    public bool MatchesItem(ItemData item)
    {
        return type == GoalType.CollectItem && requiredItem != null && requiredItem == item;
    }

    public bool MatchesEnemy(string tag)
    {
        return type == GoalType.KillEnemy && !string.IsNullOrWhiteSpace(enemyTag) && enemyTag == tag;
    }

    public bool MatchesNpc(string id)
    {
        return type == GoalType.TalkToNPC && !string.IsNullOrWhiteSpace(npcId) && npcId == id;
    }

    public string GetDisplayName()
    {
        switch (type)
        {
            case GoalType.CollectItem:
                return requiredItem != null ? requiredItem.DisplayName : "Unassigned item";
            case GoalType.KillEnemy:
                return string.IsNullOrWhiteSpace(enemyTag) ? "Unassigned enemy" : enemyTag;
            case GoalType.TalkToNPC:
                return string.IsNullOrWhiteSpace(npcId) ? "Unassigned NPC" : npcId;
            default:
                return "Unknown goal";
        }
    }
}
