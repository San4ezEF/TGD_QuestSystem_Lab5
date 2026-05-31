using UnityEngine;

public class QuestGiver : MonoBehaviour, IInteractable
{
    [SerializeField] private string npcId;
    [SerializeField] private QuestData questToStart;
    [SerializeField] private bool reportTalkEventOnInteract = true;
    [SerializeField] private bool startQuestOnInteract = true;
    [SerializeField] private string interactionPrompt = "Talk";

    private string NpcId => string.IsNullOrWhiteSpace(npcId) ? gameObject.name : npcId;
    public string InteractionPrompt => interactionPrompt;

    public void Interact()
    {
        if (reportTalkEventOnInteract)
        {
            GameEvents.RaiseNpcTalkedTo(NpcId);
        }

        if (startQuestOnInteract)
        {
            StartQuest();
        }
    }

    public void Interact(GameObject interactor)
    {
        Interact();
    }

    public void StartQuest()
    {
        if (questToStart == null)
        {
            return;
        }

        QuestManager.Instance?.StartQuest(questToStart);
    }

    public void ReportTalkedTo()
    {
        GameEvents.RaiseNpcTalkedTo(NpcId);
    }
}
