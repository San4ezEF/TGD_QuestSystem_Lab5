using UnityEngine;

public class QuestLogUI : MonoBehaviour
{
    [SerializeField] private GameObject questPanel;
    [SerializeField] private Transform questListContainer;
    [SerializeField] private QuestEntryUI questEntryPrefab;
    [SerializeField] private KeyCode toggleKey = KeyCode.J;
    [SerializeField] private bool startClosed = true;

    private bool isOpen;

    private GameObject PanelObject => questPanel != null ? questPanel : gameObject;

    private void OnEnable()
    {
        GameEvents.QuestLogChanged += HandleQuestLogChanged;
    }

    private void OnDisable()
    {
        GameEvents.QuestLogChanged -= HandleQuestLogChanged;
    }

    private void Start()
    {
        isOpen = !startClosed;
        PanelObject.SetActive(isOpen);

        if (isOpen)
        {
            RefreshUI();
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(toggleKey))
        {
            ToggleQuestLog();
        }
    }

    public void ToggleQuestLog()
    {
        SetQuestLogOpen(!isOpen);
    }

    public void SetQuestLogOpen(bool open)
    {
        isOpen = open;
        PanelObject.SetActive(isOpen);

        if (isOpen)
        {
            RefreshUI();
        }
    }

    public void RefreshUI()
    {
        if (questListContainer == null || questEntryPrefab == null)
        {
            Debug.LogWarning("QuestLogUI is missing Quest List Container or Quest Entry Prefab.", this);
            return;
        }

        ClearList();

        QuestManager manager = QuestManager.Instance;
        if (manager == null)
        {
            return;
        }

        foreach (QuestData quest in manager.ActiveQuests)
        {
            QuestEntryUI entry = Instantiate(questEntryPrefab, questListContainer);
            entry.SetQuest(quest, manager);
        }
    }

    private void HandleQuestLogChanged()
    {
        if (isOpen)
        {
            RefreshUI();
        }
    }

    private void ClearList()
    {
        for (int i = questListContainer.childCount - 1; i >= 0; i--)
        {
            Destroy(questListContainer.GetChild(i).gameObject);
        }
    }
}
